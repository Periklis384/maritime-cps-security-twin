using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class OptionsManager : MonoBehaviour
{
    [Header("Audio")]
    public Slider masterVolumeSlider;
    public Toggle muteToggle;

    [Header("Graphics")]
    public TMP_Dropdown qualityDropdown;
    public Toggle fullscreenToggle;

    [Header("Controls")]
    public Slider sensitivitySlider;
    public Toggle invertYToggle;

    [Header("Key Bindings")]
    public Button forwardKeyButton;
    public TMP_Text forwardKeyText;

    private KeyCode forwardKey;

    private bool waitingForKey = false;
    private string currentKeyBind = "";

    void Start()
    {
        LoadPreferences();
    }

    void Update()
    {
        if (waitingForKey && Input.anyKeyDown)
        {
            foreach (KeyCode kc in System.Enum.GetValues(typeof(KeyCode)))
            {
                if (Input.GetKeyDown(kc))
                {
                    forwardKey = kc;
                    forwardKeyText.text = kc.ToString();
                    PlayerPrefs.SetString("ForwardKey", kc.ToString());
                    waitingForKey = false;
                    currentKeyBind = "";
                    break;
                }
            }
        }
    }

    public void SetVolume(float value)
    {
        AudioListener.volume = muteToggle.isOn ? 0 : value;
    }

    public void SetMute(bool isMuted)
    {
        AudioListener.volume = isMuted ? 0 : masterVolumeSlider.value;
    }

    public void SetQuality(int index)
    {
        QualitySettings.SetQualityLevel(index);
    }

    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
    }

    public void SetSensitivity(float value)
    {
        PlayerPrefs.SetFloat("Sensitivity", value);
    }

    public void SetInvertY(bool isInverted)
    {
        PlayerPrefs.SetInt("InvertY", isInverted ? 1 : 0);
    }

    public void RebindForwardKey()
    {
        waitingForKey = true;
        currentKeyBind = "ForwardKey";
        forwardKeyText.text = "Press any key...";
    }
    public void OnVolumeChanged(float volume)
    {
        AudioListener.volume = muteToggle.isOn ? 0 : volume;
    }

    public void SavePreferences()
    {
        PlayerPrefs.SetFloat("MasterVolume", masterVolumeSlider.value);
        PlayerPrefs.SetInt("Muted", muteToggle.isOn ? 1 : 0);
        PlayerPrefs.SetInt("Quality", qualityDropdown.value);
        PlayerPrefs.SetInt("Fullscreen", fullscreenToggle.isOn ? 1 : 0);
        PlayerPrefs.SetFloat("Sensitivity", sensitivitySlider.value);
        PlayerPrefs.SetInt("InvertY", invertYToggle.isOn ? 1 : 0);
        PlayerPrefs.SetString("ForwardKey", forwardKey.ToString());

        PlayerPrefs.Save();
    }

    public void LoadPreferences()
    {
        masterVolumeSlider.value = PlayerPrefs.GetFloat("MasterVolume", 1f);
        muteToggle.isOn = PlayerPrefs.GetInt("Muted", 0) == 1;
        qualityDropdown.value = PlayerPrefs.GetInt("Quality", 2);
        fullscreenToggle.isOn = PlayerPrefs.GetInt("Fullscreen", 1) == 1;
        sensitivitySlider.value = PlayerPrefs.GetFloat("Sensitivity", 1f);
        invertYToggle.isOn = PlayerPrefs.GetInt("InvertY", 0) == 1;

        forwardKey = (KeyCode)System.Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("ForwardKey", "W"));
        forwardKeyText.text = forwardKey.ToString();

        SetVolume(masterVolumeSlider.value);
    }

    public void ReturnToPreviousScene()
    {
        SceneManager.LoadScene(SceneTracker.PreviousScene);
    }
}