import threading
import json
import time
from flask import Flask, jsonify, render_template_string
import paho.mqtt.client as mqtt

# --- Flask Setup ---
app = Flask(__name__)

# --- Παγκόσμιες Μεταβλητές για την κατάσταση της μηχανής ---
current_telemetry = {
    "timestamp": "-",
    "engine_status": "OFFLINE",
    "rpm": 0,
    "coolant_temp_C": 0,
    "oil_pressure_bar": 0
}
attack_detected = False
alert_msg = ""

# --- MQTT & IDS Logic ---
MQTT_BROKER = "localhost"
MQTT_PORT = 1883
MQTT_TOPIC = "marine/vessel1/engine/cat_c32/telemetry"

def on_message(client, userdata, message):
    global current_telemetry, attack_detected, alert_msg
    try:
        payload = message.payload.decode("utf-8")
        data = json.loads(payload)
        current_telemetry = data
        
        # Ενσωμάτωση του IDS κανόνα μας
        rpm = data.get("rpm", 0)
        temp = data.get("coolant_temp_C", 0)
        
        if rpm < 1400 and temp > 98.0:
            attack_detected = True
            alert_msg = f"False Data Injection Detected! High Temp ({temp}°C) at Low RPM ({rpm})."
        else:
            attack_detected = False
            alert_msg = ""
            
    except Exception as e:
        print(f"Error parsing MQTT: {e}")

def start_mqtt():
    client = mqtt.Client(callback_api_version=mqtt.CallbackAPIVersion.VERSION2)
    client.on_message = on_message
    client.connect(MQTT_BROKER, MQTT_PORT, 60)
    client.subscribe(MQTT_TOPIC)
    client.loop_forever()

# --- Flask Routes ---
@app.route('/api/data')
def get_data():
    """API Endpoint που καλεί το frontend κάθε δευτερόλεπτο για να πάρει τα live δεδομένα"""
    return jsonify({
        "telemetry": current_telemetry,
        "attack_detected": attack_detected,
        "alert_msg": alert_msg
    })

@app.route('/')
def index():
    """Η κεντρική σελίδα του SCADA Dashboard"""
    html_template = """
    <!DOCTYPE html>
    <html lang="el">
    <head>
        <meta charset="UTF-8">
        <meta name="viewport" content="width=device-width, initial-scale=1.0">
        <title>Marine Web SCADA - CAT C32</title>
        <script src="https://cdn.jsdelivr.net/npm/@tailwindcss/browser@4"></script>
    </head>
    <body class="bg-slate-900 text-white font-sans min-h-screen">

        <header class="bg-slate-800 p-5 border-b border-slate-700 shadow-lg">
            <div class="container mx-auto flex justify-between items-center">
                <h1 class="text-2xl font-bold text-cyan-400">🚢 Marine Digital Twin & SCADA</h1>
                <div class="text-sm text-slate-400">Engine: <span class="text-white font-semibold">Caterpillar C32 V12</span></div>
            </div>
        </header>

        <main class="container mx-auto p-6">
            <div id="cyber-alert" class="hidden mb-6 p-4 bg-red-600 text-white rounded-lg border border-red-500 shadow-2xl animate-pulse">
                <div class="flex items-center">
                    <span class="text-2xl mr-3">🚨</span>
                    <div>
                        <h3 class="font-bold text-lg">CYBER ATTACK DETECTED</h3>
                        <p id="alert-text" class="text-sm text-red-100"></p>
                    </div>
                </div>
            </div>

            <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
                <div class="bg-slate-800 p-6 rounded-xl border border-slate-700 shadow-md">
                    <div class="text-slate-400 text-sm font-semibold uppercase">Στροφές Μηχανής</div>
                    <div class="flex items-baseline mt-4">
                        <span id="txt-rpm" class="text