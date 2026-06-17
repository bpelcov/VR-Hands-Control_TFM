import time
import os
import numpy as np
from scipy.signal import lfilter
from mindrove.board_shim import BoardShim, MindRoveInputParams, BoardIds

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
GESTURE_ID = 0 # 0 1 2 3
GESTURE_NAME = "REST" # REST CYLINDRICAL PULP INDEX
DURATION_SECONDS = 10 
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

# MINDROVE INITIALIZATION ---------------
params = MindRoveInputParams()
board_id = BoardIds.MINDROVE_WIFI_BOARD.value # Connect to MindRove armband
board = BoardShim(board_id, params)

# START STREAMING
board.prepare_session()
board.start_stream()

print(f"READY: Gesture recording {GESTURE_ID} ({GESTURE_NAME}) in 3 seconds...")
time.sleep(3)
print("RECORDING!")

dataset_mlp_features = []
dataset_windows = []
emg_channels = BoardShim.get_emg_channels(board_id)
buffer_acumulado = np.empty((8, 0)) # Buffer initialization
ending = time.time() + DURATION_SECONDS

# Capture data while recording has not finished
while time.time() < ending:
    data_new = board.get_board_data()
    if data_new.size > 0:
        emg_new = data_new[emg_channels, :] # Get EMG signal
        emg_filtered = apply_continuous_filters(emg_new) # Filter EMG signal
        buffer_acumulado = np.hstack((buffer_acumulado, emg_filtered))
        
        # If there are enough samples for a window
        while buffer_acumulado.shape[1] >= window_length:
            emg_window = buffer_acumulado[:, :window_length] # Create window
            dataset_windows.append(emg_window.copy()) # Save EMG signal windows
            
            # Move buffer
            buffer_acumulado = buffer_acumulado[:, overlap_step:]
            
    time.sleep(0.01)

# STOP STREAMING
board.stop_stream()
board.release_session()

# SAVE DATA ------------
timestamp = time.strftime("%Y%m%d_%H%M%S")
os.makedirs("data_windowed", exist_ok=True)

# Save gesture windows by number, name and timestamp
archivo_windows = f"data_windowed/X_features_gesto_{GESTURE_ID}_{GESTURE_NAME}_{timestamp}.npy"
np.save(archivo_windows, np.array(dataset_windows))

print(f"\nDone! Dataset saved in: '{archivo_windows}'")