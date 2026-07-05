import streamlit as st
import json
import time
import os

# Ρύθμιση σελίδας
st.set_page_config(page_title="CAT C32 Digital Twin SCADA", layout="wide")

st.title(" Vessel Vessel1 - CAT C32 Marine Engine SCADA")
st.subheader("Real-time Cyber-Physical Systems Monitoring")
st.write("---")

# Δημιουργία placeholders για real-time ανανέωση
alert_placeholder = st.empty()
col1, col2, col3 = st.columns(3)

rpm_metric = col1.empty()
temp_metric = col2.empty()
oil_metric = col3.empty()

# Live Loop
while True:
    if os.path.exists("live_status.json"):
        try:
            with open("live_status.json", "r") as f:
                data = json.load(f)
            
            # 1. Έλεγχος Κατάστασης Ασφαλείας (Alarms)
            if data["status"] == "ATTACK":
                alert_placeholder.error(f" CYBER ATTACK DETECTED! {data['alert_msg']} (Time: {data['timestamp']})")
            else:
                alert_placeholder.success(" System Security Status: SECURE - Data Integrity Verified")

            # 2. Ενημέρωση Οργάνων (Metrics)
            rpm_metric.metric(
                label="Engine Speed (RPM)", 
                value=f"{data['rpm']} rpm",
                delta=f"{round(data['rpm'] - 1200, 2)} vs normal"
            )
            
            # Αν έχει επίθεση, κοκκίνισε το metric της θερμοκρασίας
            if data["status"] == "ATTACK":
                temp_metric.metric(
                    label="Coolant Temperature", 
                    value=f"{data['temp']} °C", 
                    delta="CRITICAL OVERHEAT", 
                    delta_color="inverse"
                )
            else:
                temp_metric.metric(
                    label="🌡️ Coolant Temperature", 
                    value=f"{data['temp']} °C", 
                    delta="Normal"
                )
                
            oil_metric.metric(
                label="🛢️ Oil Pressure", 
                value=f"{data['oil']} bar"
            )

        except Exception as e:
            pass # Αποφυγή crash αν το αρχείο διαβάζεται και γράφεται ταυτόχρονα
            
    time.sleep(1) # Ανανέωση κάθε 1 δευτερόλεπτο