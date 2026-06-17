import numpy as np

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