import os
import glob
import numpy as np
from sklearn.model_selection import train_test_split
from sklearn.preprocessing import StandardScaler
from sklearn.neural_network import MLPClassifier
from sklearn.pipeline import Pipeline
from sklearn.metrics import classification_report, accuracy_score
import joblib
from sklearn.metrics import confusion_matrix
import pandas as pd

import extract_features # Import script for feature extraction


# LOAD DATASETS -----------
DATA_DIR = "data_windowed"
files = glob.glob(os.path.join(DATA_DIR, "X_features_gesto_*.npy"))

if len(files) < 2:
    print(f"Error: Need at least 2 files in '{DATA_DIR}' to train. Record data first!")
    exit()

# Gestures
X_list = [] # Caracteristics
y_list = [] # Label

print("=== LOADING DATASETS FOR THE PIPELINE ===")
for ruta in files:
    file_name = os.path.basename(ruta)
    parts = file_name.split("_")
    
    # Extract ID of gesture (number and name)
    gesture_id = int(parts[3])
    gesture_name = parts[4]

    # Load files of windowwed EMG signals
    emg_window_filtered = np.load(ruta)

    features_file = []
    # Extract features
    for window in emg_window_filtered:
        features_file.append(
            extract_features.feature_extraction(window)
        )
    
    data = np.array(features_file)
    X_list.append(data)

    # Create labels by repeating ID for each window (data.shape[0])
    y_list.append(np.full(data.shape[0], gesture_id))
    
    print(f" -> Detected: {gesture_name} (ID: {gesture_id}) | {data.shape[0]} windows.")

# Concatenate in matrices
X = np.vstack(X_list)
y = np.concatenate(y_list)

print(f"\nMatrix of characteristics total: {X.shape}")
print(f"Array of labels total: {y.shape}")

# DATA DIVISION
X_train, X_test, y_train, y_test = train_test_split(
    X, y, test_size=0.2, random_state=42, stratify=y
)

# PIPELINE
# Scaler and Classifier
pipeline_gestos = Pipeline([
    ('scaler', StandardScaler()), 
    ('mlp', MLPClassifier(
        hidden_layer_sizes=(64, 32), 
        activation='relu', 
        solver='adam', 
        max_iter=500, 
        random_state=42,
        early_stopping=True # Stops training if validation error do not improve
    ))
])

# Training
print("\nTraining...")
pipeline_gestos.fit(X_train, y_train)

# EVALUATION ---------------------
# Prediction
y_pred = pipeline_gestos.predict(X_test)
# Show results
print("\n=== REPORT ===")
print(f"Global Accuracy: {accuracy_score(y_test, y_pred) * 100:.2f}%")
print("\nClass details:")
print(classification_report(y_test, y_pred))
# Confusion matrix
cm = confusion_matrix(y_test, y_pred)
df_cm = pd.DataFrame(
    cm,
    index=["REST", "CYLINDRICAL", "PULP", "INDEX"],
    columns=["REST", "CYLINDRICAL", "PULP", "INDEX"]
)
print(df_cm)

# SAVE MODEL --------------------
os.makedirs("models", exist_ok=True)
ruta_guardado = "models/pipeline_gestos_09.pkl"
joblib.dump(pipeline_gestos, ruta_guardado)

print(f"\nPipeline saved in: '{ruta_guardado}'")
