import paho.mqtt.client as mqtt
import json

# --- ΡΥΘΜΙΣΕΙΣ MQTT ---
MQTT_BROKER = "localhost"
MQTT_PORT = 1883
MQTT_TOPIC = "marine/vessel1/engine/cat_c32/telemetry"

# --- ΣΥΝΑΡΤΗΣΗ ΑΝΙΧΝΕΥΣΗΣ ΑΝΩΜΑΛΙΩΝ (IDS LOGIC) ---
def inspect_telemetry(data):
    rpm = data.get("rpm", 0)
    temp = data.get("coolant_temp_C", 0)
    oil = data.get("oil_pressure_bar", 0)
    timestamp = data.get("timestamp", "")
    
    status = "OK"
    alert_msg = ""

    if rpm < 1400 and temp > 98.0:
        status = "ATTACK"
        alert_msg = "False Data Injection Detected!"
        print(f"🚨 [CYBER ATTACK DETECTED] Temp: {temp}°C")
    else:
        print(f"✅ [DATA CLEAN] RPM: {rpm} | Temp: {temp}°C")

    # ΑΠΟΘΗΚΕΥΣΗ ΓΙΑ ΤΟ DASHBOARD
    dashboard_data = {
        "timestamp": timestamp,
        "rpm": rpm,
        "temp": temp,
        "oil": oil,
        "status": status,
        "alert_msg": alert_msg
    }
    with open("live_status.json", "w") as f:
        json.dump(dashboard_data, f)
        
def on_message(client, userdata, message):
    try:
        payload = message.payload.decode("utf-8")
        # Μετατρέπουμε το string JSON σε λεξικό της Python (dict)
        data = json.loads(payload)
        
        # Στέλνουμε τα δεδομένα για έλεγχο στο IDS
        inspect_telemetry(data)
        
    except Exception as e:
        print(f"[-] Σφάλμα κατά την επεξεργασία του πακέτου: {e}")

def main():
    client = mqtt.Client(callback_api_version=mqtt.CallbackAPIVersion.VERSION2)
    client.on_message = on_message
    
    print(f"[*] Εκκίνηση Marine OT Intrusion Detection System (IDS)...")
    try:
        client.connect(MQTT_BROKER, MQTT_PORT, 60)
        client.subscribe(MQTT_TOPIC)
        print(f"[+] Το IDS προστατεύει το topic: {MQTT_TOPIC}\n")
        client.loop_forever()
    except KeyboardInterrupt:
        print("\n[*] Τερματισμός IDS...")

if __name__ == "__main__":
    main()