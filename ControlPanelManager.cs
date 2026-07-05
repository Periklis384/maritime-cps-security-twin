using UnityEngine;
using TMPro;
using System.Collections;

public class ControlPanelManager : MonoBehaviour
{
    #region VARIABLES
    [Header("List of Conveyors")]
    public ConveyorBelt[] conveyors;
    [Header("LCD Screen")]
    public TextMeshPro lcdDisplay;
    [Header("Conveyor Speed Step Size")]
    public float speedStep = 0.5f;
    [Header("Conveyor Speed Limits")]
    public float minSpeed = 0f;
    public float maxSpeed = 10f;

    [Header("Signal Tower Controller")]
    public GameObject signalTower; 

    [Header("Audio Sources")]
    public AudioSource conveyorAudioSource;
    public AudioSource emergencySirenSource;

    // --- ΝΕΕΣ ΜΕΤΑΒΛΗΤΕΣ ΓΙΑ ΤΟ BONUS (1.5 ΜΟΝΑΔΕΣ) ---
    [Header("Bonus Features Settings")]
    private int itemCount = 0; // Λειτουργία 1: Μετρητής
    public float overheatThreshold = 8.5f; // Λειτουργία 2: Όριο υπερθέρμανσης
    // ------------------------------------------------

    // State flags
    private bool isRunning = true;     // Whether the conveyors are running
    private bool emergency = false;    // Whether the system is in an emergency stop state
    #endregion

    // Initialization
    private void Start()
    {
        Debug.Log("START: Initializing conveyors...");
        conveyorAudioSource.loop = true;
        foreach (var conveyor in conveyors)
        {
            conveyor.Toggle(isRunning);
        }

        UpdateLCD();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                string obj = hit.transform.name;
                Debug.Log("Clicked: " + obj);

                if (obj == "OnOffSwitch")
                {
                    if (emergency)
                    {
                        emergency = false;
                        isRunning = true;
                        foreach (var conveyor in conveyors)
                            conveyor.Toggle(true);
                        emergencySirenSource.Stop();
                    }
                    else
                    {
                        isRunning = !isRunning;
                        foreach (var conveyor in conveyors)
                            conveyor.Toggle(isRunning);
                    }

                    UpdateSignalTowerVisuals();

                    if (isRunning)
                    {
                        if (!conveyorAudioSource.isPlaying)
                            conveyorAudioSource.Play();
                    }
                    else
                    {
                        conveyorAudioSource.Stop();
                    }
                    UpdateLCD();
                }

                else if (obj == "SpeedUpButton" && !emergency)
                {
                    foreach (var conveyor in conveyors)
                    {
                        float newSpeed = Mathf.Clamp(conveyor.GetSpeed() + speedStep, minSpeed, maxSpeed);
                        conveyor.SetSpeed(newSpeed);
                    }
                    UpdateLCD();
                }

                else if (obj == "SpeedDownButton" && !emergency)
                {
                    foreach (var conveyor in conveyors)
                    {
                        float newSpeed = Mathf.Clamp(conveyor.GetSpeed() - speedStep, minSpeed, maxSpeed);
                        conveyor.SetSpeed(newSpeed);
                    }
                    UpdateLCD();
                }

                else if (obj == "EmergencySwitch")
                {
                    TriggerEmergency();
                }
            }
        }
    }

    // --- ΛΕΙΤΟΥΡΓΙΑ 1: ΜΕΘΟΔΟΣ ΓΙΑ ΤΟΝ ΜΕΤΡΗΤΗ ---
    public void AddItemCount()
    {
        itemCount++;
        UpdateLCD();
    }

    private void UpdateSignalTowerVisuals()
    {
        if (signalTower != null)
        {
            SignalTowerController stc = signalTower.GetComponent<SignalTowerController>();
            if (stc != null)
            {
                if (emergency) stc.SetEmergency();
                else if (isRunning) 
                {
                    // ΛΕΙΤΟΥΡΓΙΑ 2: Αν έχουμε μεγάλη ταχύτητα, βάλε κίτρινο φως προειδοποίησης
                    float currentSpeed = conveyors.Length > 0 ? conveyors[0].GetSpeed() : 0f;
                    if(currentSpeed >= overheatThreshold) stc.SetPaused(); // Χρήση κίτρινου ως Warning
                    else stc.SetNormal(); 
                }
                else stc.SetPaused();
            }
        }
    }

    public void TriggerOnOffSwitch()
    {
        if (emergency)
        {
            emergency = false;
            isRunning = true;
            foreach (var conveyor in conveyors) conveyor.Toggle(true);
            emergencySirenSource.Stop();
            if (!conveyorAudioSource.isPlaying)
                conveyorAudioSource.Play();
        }
        else
        {
            isRunning = !isRunning;
            foreach (var conveyor in conveyors) conveyor.Toggle(isRunning);

            if (isRunning)
                conveyorAudioSource.Play();
            else
                conveyorAudioSource.Stop();
        }
        UpdateSignalTowerVisuals();
        UpdateLCD();
    }

    public void TriggerSpeedUp()
    {
        if (emergency) return;
        foreach (var conveyor in conveyors)
        {
            float newSpeed = Mathf.Clamp(conveyor.GetSpeed() + speedStep, minSpeed, maxSpeed);
            conveyor.SetSpeed(newSpeed);
        }
        UpdateLCD();
    }

    public void TriggerSpeedDown()
    {
        if (emergency) return;
        foreach (var conveyor in conveyors)
        {
            float newSpeed = Mathf.Clamp(conveyor.GetSpeed() - speedStep, minSpeed, maxSpeed);
            conveyor.SetSpeed(newSpeed);
        }
        UpdateLCD();
    }

    public void TriggerEmergency()
    {
        emergency = true;
        isRunning = false;
        foreach (var conveyor in conveyors) conveyor.Toggle(false);
        conveyorAudioSource.Stop();
        if (!emergencySirenSource.isPlaying)
            emergencySirenSource.Play();
        
        UpdateSignalTowerVisuals();
        UpdateLCD();
    }

    void UpdateLCD()
    {
        if (lcdDisplay == null) return;

        float speed = conveyors.Length > 0 ? conveyors[0].GetSpeed() : 0f;

        if (emergency)
        {
            lcdDisplay.text = "<color=red>EMERGENCY STOP</color>";
        }
        else if (isRunning)
        {
            // Εμφάνιση ταχύτητας ΚΑΙ αριθμού αντικειμένων (Λειτουργία 1)
            string speedText = speed >= overheatThreshold ? "<color=orange>HIGH SPEED</color>" : $"SPEED: {speed:0.0}";
            lcdDisplay.text = $"<color=green>{speedText}\nITEMS: {itemCount}</color>";
        }
        else
        {
            lcdDisplay.text = "<color=yellow>PAUSED</color>";
        }
        
        UpdateSignalTowerVisuals();
    }
}