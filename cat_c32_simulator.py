import time
import random
import json
import paho.mqtt.client as mqtt

# --- ΡΥΘΜΙΣΕΙΣ MQTT ---
MQTT_BROKER = "localhost"  # Αν χρησιμοποιείς τοπικό Mosquitto
# MQTT_BROKER = "broker.hivemq.com" # Ξεσχολίασέ το αν θες public broker
MQTT_PORT = 1883
MQTT_TOPIC = "marine/vessel1/engine/cat_c32/telemetry"

# --- ΑΡΧΙΚΟΠΟΙΗΣΗ ΜΗΧΑΝΗΣ ---
engine_on = True
base_rpm = 1200.0
base_temp = 82.0  # °C
base_oil_press = 4.2  # bar

def create_telemetry_data():
    """Παράγει ρεαλιστικές τιμές με μικρές τυχαίες διακυμάνσεις"""
    global base_rpm, base_temp, base_oil_press
    
    # Μικρή αυξομείωση στις στροφές για ρεαλισμό
    rpm = base_rpm + random.uniform(-15, 15)
    rpm = max(600, min(rpm, 1800)) # Κρατάμε τις στροφές στα όρια της C32
    
    # Η θερμοκρασία εξαρτάται ελαφρώς από τις στροφές
    temp_factor = (rpm / 1800.0) * 5
    coolant_temp = base_temp + temp_factor + random.uniform(-0.5, 0.5)
    
    # Η πίεση λαδιού
    oil_pressure = base_oil_press + random.uniform(-0.1, 0.1)
    
    # Δημιουργία του Payload σε μορφή λεξικού (JSON)
    payload = {
        "timestamp": time.strftime("%Y-%m-%d %H:%M:%S"),
        "engine_status": "RUNNING" if engine_on else "STOPPED",
        "rpm": round(rpm, 2),
        "coolant_temp_C": round(coolant_temp, 2),
        "oil_pressure_bar": round(oil_pressure, 2)
    }
    return payload

def main():
    # Σύνδεση στον MQTT Broker
    client = mqtt.Client(callback_api_version=mqtt.CallbackAPIVersion.VERSION2)
    
    print(f"[*] Προσπάθεια σύνδεσης στον Broker: {MQTT_BROKER}...")
    try:
        client.connect(MQTT_BROKER, MQTT_PORT, 60)
        print("[+] Επιτυχής σύνδεση!")
    except Exception as e:
        print(f"[-] Αποτυχία σύνδεσης: {e}")
        return

    client.loop_start()

    print(f"[*] Εκκίνηση Simulator για την CAT C32. Αποστολή στο topic: {MQTT_TOPIC}")
    print("Πίεσε Ctrl+C για έξοδο.\n")

    try:
        while True:
            data = create_telemetry_data()
            json_payload = json.dumps(data) # Μετατροπή σε string μορφής JSON
            
            # Αποστολή (Publish)
            client.publish(MQTT_TOPIC, json_payload)
            print(f"[SENT] {json_payload}")
            
            time.sleep(1) # Αποστολή κάθε δευτερόλεπτο
            
    except KeyboardInterrupt:
        print("\n[*] Τερματισμός simulator...")
        client.loop_stop()
        client.disconnect()

if __name__ == "__main__":
    main()