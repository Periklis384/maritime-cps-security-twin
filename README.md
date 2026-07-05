# Maritime Cyber-Physical Systems (CPS) Security & Telemetry Framework

This repository implements a real-time **Cyber-Physical Simulation and Intrusion Detection System (IDS)** for maritime operational technology (OT), focusing on a **Caterpillar C32** marine engine. 

The framework demonstrates how industrial IoT data streams can be monitored, attacked via False Data Injection (FDI), protected using rule-based anomaly detection, and visualized through a custom Web SCADA interface.

##  Architecture & Component Overview

- **`cat_c32_simulator.py`**: A telemetry generator that models the physical behavior of a CAT C32 engine (RPM, coolant temperature, oil pressure), mapping and normalizing open-source NASA telemetry datasets to naval engineering specs.
- **`hacker_injection.py`**: Simulates an adversarial network intrusion executing a **False Data Injection Attack (FDIA)** via linear temperature drift (tampering data to 115°C) without altering engine RPM.
- **`vessel_ids.py`**: An Operational Technology Intrusion Detection System (IDS) that applies physics-based boundary rules to identify cyber-induced anomalies and logs the system's security status.
- **`dashboard.py`**: A web-based SCADA Dashboard built with **Streamlit** that provides live metrics and switches to a critical alert state upon attack detection.

##  How to Run the Ecosystem

### 1. Prerequisites
Ensure you have an MQTT Broker (like Eclipse Mosquitto) running on `localhost:1883` and install the required dependencies:
```bash
pip install paho-mqtt streamlit
2. Execution Order
Open 4 separate terminal windows and run the components in the following order:

Start the Engine Simulator:

Bash
python cat_c32_simulator.py
Launch the Web SCADA UI:

Bash
streamlit run dashboard.py
Deploy the OT IDS Shield:

Bash
python vessel_ids.py
Trigger the Cyber Attack (Optional):

Bash
python hacker_injection.py
 Future Roadmap (Work In Progress)
[ ] AI-Driven IDS: Replace the static rules with a Machine Learning model (LSTM/Isolation Forest) to detect complex, stealthy data tampering.

[ ] Android Integration: Develop a mobile application in Android Studio to receive real-time push alerts via Firebase when the IDS flags an ongoing attack.