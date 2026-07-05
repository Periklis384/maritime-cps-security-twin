import paho.mqtt.client as mqtt

# --- ΡΥΘΜΙΣΕΙΣ MQTT ---
MQTT_BROKER = "localhost"
MQTT_PORT = 1883
MQTT_TOPIC = "marine/vessel1/engine/cat_c32/telemetry"

# --- ΣΥΝΑΡΤΗΣΗ ΠΟΥ ΤΡΕΧΕΙ ΟΤΑΝ ΦΤΑΝΕΙ ΜΗΝΥΜΑ ---
def on_message(client, userdata, message):
    # Αποκωδικοποίηση του μηνύματος από bytes σε string
    payload = message.payload.decode("utf-8")
    print(f"[RECEIVED] {payload}")

def main():
    # Δημιουργία Client (Προσοχή στο APIVersion κεφαλαία!)
    client = mqtt.Client(callback_api_version=mqtt.CallbackAPIVersion.VERSION2)
    
    # Ορίζουμε ποια συνάρτηση θα καλείται όταν λαμβάνουμε μήνυμα
    client.on_message = on_message
    
    print(f"[*] Σύνδεση στον Broker: {MQTT_BROKER}...")
    try:
        client.connect(MQTT_BROKER, MQTT_PORT, 60)
        # Κάνουμε εγγραφή (Subscribe) στο κανάλι της CAT C32
        client.subscribe(MQTT_TOPIC)
        print(f"[+] Επιτυχής εγγραφή! Αναμονή για δεδομένα στο: {MQTT_TOPIC}...\n")
    except Exception as e:
        print(f"[-] Αποτυχία σύνδεσης: {e}")
        return

    # loop_forever σημαίνει ότι το script μένει ανοιχτό και ακούει συνέχεια
    try:
        client.loop_forever()
    except KeyboardInterrupt:
        print("\n[*] Τερματισμός Listener...")

if __name__ == "__main__":
    main()