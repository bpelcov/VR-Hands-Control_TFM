import time
import os
import socket
import numpy as np
import joblib
from scipy.signal import lfilter
from collections import Counter
from mindrove.board_shim import BoardShim, MindRoveInputParams, BoardIds

# UDP CONFIGURATION FOR RETRANSMISSION
IP_QUEST = "192.168.1.155"  # IP of Meta QUest 3
PORT_UDP = 5005
sock = socket.socket(socket.AF_INET, socket.SOCK_DGRAM) # INET=IPv4, SOCK_DGRAM=UDP


# FILTERS ---------------------------------
# Filter types
class FilterTypes:
    bq_type_lowpass = 0     # Noise
    bq_type_highpass = 1    # DC offset
    bq_type_notch = 2       # Mains noise (50 Hz or 60 Hz)

# IIR Filter 2orden (biquad) for multiple channels simultaneously
class BiquadMultiChan:
    def __init__(self, num_channels, type, Fc, Q, peakGainDB):

        self.num_channels = num_channels
        
        # Constructor
        # Initialization of arrays of 3 coefficients
        self.b = np.zeros(3)
        self.a = np.ones(3) # First element a0 is 1.0
        
        V = 10.0 ** (peakGainDB / 20.0) # Gain (DB to linear)
        K = np.tan(np.pi * Fc) # Normalized frequency (FC = Fcut/FS)
        
        # LOW PASS
        if type == FilterTypes.bq_type_lowpass:
            # Coefficients (normalized)
            norm = 1.0 / (1.0 + K / Q + K * K)
            # Input
            self.b[0] = K * K * norm
            self.b[1] = 2.0 * self.b[0]
            self.b[2] = self.b[0]
            # Feedback
            self.a[1] = 2.0 * (K * K - 1.0) * norm
            self.a[2] = (1.0 - K / Q + K * K) * norm

        # HIGH PASS
        elif type == FilterTypes.bq_type_highpass:
            # Coefficients (normalized)
            norm = 1.0 / (1.0 + K / Q + K * K)
            # Input
            self.b[0] = 1.0 * norm
            self.b[1] = -2.0 * self.b[0]
            self.b[2] = self.b[0]
            # Feedback
            self.a[1] = 2.0 * (K * K - 1.0) * norm
            self.a[2] = (1.0 - K / Q + K * K) * norm
            
        # NOTCH
        elif type == FilterTypes.bq_type_notch:
            # Coefficients (normalized)
            norm = 1.0 / (1.0 + K / Q + K * K)
            # Input
            self.b[0] = (1.0 + K * K) * norm
            self.b[1] = 2.0 * (K * K - 1.0) * norm
            self.b[2] = self.b[0]
            # Feedback
            self.a[1] = self.b[1]
            self.a[2] = (1.0 - K / Q + K * K) * norm

        # Ensure that 'lfilter' receives a0 = 1
        self.a[0] = 1.0

        # Biquad has memory, order = 2. Hence, 2 values per channel
        self.zi = np.zeros((num_channels, 2))

    # Filter function
    def process(self, data):
        # Continuous multi-channel filtering in time (axis=1)
        data_filtered, next_zi = lfilter(self.b, self.a, data, axis=1, zi=self.zi)
        self.zi = next_zi # Save memory for the next incoming block
        return data_filtered

# CONFIGURATION ----------------------  
FS = 500           
window_length = 100          
overlap_step = 20       

# Cascading filters configuration
filters_naviflame = [
    BiquadMultiChan(8, FilterTypes.bq_type_highpass, 4.5 / FS, 0.5, 0.0), 
    BiquadMultiChan(8, FilterTypes.bq_type_notch, 50.0 / FS, 4.0, 0.0),    # 50 Hz (mains noise)
    BiquadMultiChan(8, FilterTypes.bq_type_lowpass, 100.0 / FS, 0.5, 0.0), 
]

# Apply filters
def apply_continuous_filters(emg_block):
    signal_filtered = emg_block.copy() # Copy data so original is not modified
    for f in filters_naviflame:
        signal_filtered = f.process(signal_filtered)
    return signal_filtered

# Feature extraction
def feature_extraction(emg_window_filtered):
    features = []
    for ch in range(8):
        sig_filtered = emg_window_filtered[ch]
        # FEATURES CALCULATIONS
        # MAV: Mean Absolute Value
        mav = np.mean(np.abs(sig_filtered))
        # SD: Standard Deviation
        sd = np.std(sig_filtered)
        # VAR: Variance
        var = np.var(sig_filtered)
        # WL: Waveform Length
        wl = np.sum(np.abs(np.diff(sig_filtered)))
        # RMS: Root Mean Square
        rms = np.sqrt(np.mean(sig_filtered**2)) if len(sig_filtered) > 0 else 0.0
        # FEATURES ARRAY
        features.extend([mav, sd, var, wl, rms])
    return np.array(features)

# LOAD PIPELINE
ruta_modelo = "models/pipeline_gestos_04.pkl"

print(f"Loading Pipline from '{ruta_modelo}'...")
pipeline = joblib.load(ruta_modelo)


gesture_names = {0: "REST", 1: "CYLINDRICAL", 2: "PULP", 3: "INDEX"}
prediction_history = []

# MINDROVE INITIALIZATION ---------------
params = MindRoveInputParams()
board_id = BoardIds.MINDROVE_WIFI_BOARD.value # Connect to MindRove armband
board = BoardShim(board_id, params)

# START STREAMING
board.prepare_session()
board.start_stream()

emg_channels = BoardShim.get_emg_channels(board_id)
buffer_acumulado = np.empty((8, 0)) # Buffer initialization

print(f"\n>>> UDP EMISSOR en route to {IP_QUEST}:{PORT_UDP}")


try:
    while True:
        data_new = board.get_board_data()
        
        if data_new.size > 0:
            emg_new = data_new[emg_channels, :] # Get EMG signal
            emg_filtered = apply_continuous_filters(emg_new) # Filter EMG signal
            buffer_acumulado = np.hstack((buffer_acumulado, emg_filtered))
            
            # If there are enough samples for a window
            while buffer_acumulado.shape[1] >= window_length:
                emg_window = buffer_acumulado[:, :window_length] # Create window
                features_array = feature_extraction(emg_window) # Features extraction
                features_2d = features_array.reshape(1, -1) # Reshape (n_samples, n_features)
                
                # PREDICTION
                direct_prediction = int(pipeline.predict(features_2d)[0])
                probabilities = pipeline.predict_proba(features_2d)[0]
                max_probability = np.max(probabilities) * 100
                
                # THRESHOLD -------
                threshold = 65.0

                # If not sure, set prediction to 0 (REST)
                if max_probability < threshold and direct_prediction != 0:
                    final_prediction = 0 
                else:
                    final_prediction = direct_prediction
                
                # FILTER GESTURES --------
                # Save last predictions
                prediction_history.append(final_prediction)
                if len(prediction_history) > 5:
                    prediction_history.pop(0)
                # Majority vote
                gesture_stable = Counter(prediction_history).most_common(1)[0][0]
                gesture_text = gesture_names.get(gesture_stable, f"Unknown ({gesture_stable})")

                # Send with UDP just NUMBER
                message = str(gesture_stable).encode('utf-8')
                sock.sendto(message, (IP_QUEST, PORT_UDP))

                # Show gesture sent
                print(f"Gesture sent: {gesture_text:<15} ({gesture_stable}) | Certainty: {max_probability:.1f}%      ", end="\r", flush=True)

                # Move buffer
                buffer_acumulado = buffer_acumulado[:, overlap_step:]
                
        time.sleep(0.01)  

# STOP STREAMING
except KeyboardInterrupt:
    print("\n\nClosing MindRove session...")
finally:
    board.stop_stream()
    board.release_session()
    print("Closed!")