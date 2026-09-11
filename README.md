# VR Hand Control (TFM)

Three Unity scenes for VR hand control: mirroring, button-based control and sEMG-based control.

This project also includes Python scripts for sEMG acquisition using a MindRove armband, signal processing, and machine learning-based gesture classification.

---

## Scenes

### Mirroring (HandsControl_Mirror.cs)
The absent hand copies the gestures of the reference hand, while movement remains independent.  
The reference hand is selected via an interactable menu in the VR scene.

### Buttons (HandsControl_Buttons.cs)
Gestures are selected using UI buttons. Both hands can be individually controlled.  
Supports 12 different gestures.

### Sensor (HandsControl_Sensor.cs)
Gesture prediction using a MindRove armband.  
Predictions are sent from Python to Unity via UDP.  
The absent hand (right hand) is visualized according to the received gesture.  
Supports 4 gestures.

---

# For more information
Pellicer Coves, B. (2026). Control alternatiu de mans virtuals en XR per a la familiarització en pròtesis de membre superior. https://riunet.upv.es/handle/10251/240460
