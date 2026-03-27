using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class SettingsManager : MonoBehaviour
{
    // Dropdown: 0 = Human vs Human, 1 = Human vs AI
    public TMPro.TMP_Dropdown gameModeDropdown;
    public static int gameMode = 0;

    // Slider: 0 = Easy, 1 = Medium, 2 = Hard
    public UnityEngine.UI.Slider aiSlider;
    public TMPro.TMP_Text difficultyLabel;
    public static int aiDifficulty = 1;

    // Toggle: sound on/off
    public UnityEngine.UI.Toggle soundToggle;
    public static bool soundOn = true;

    // Brightness: 0.1 = dark, 1.0 = full bright
    public UnityEngine.UI.Slider brightnessSlider;
    public TMPro.TMP_Text brightnessLabel;
    public UnityEngine.UI.Image brightnessOverlay; // black Image sitting above background, below text
    public static float brightness = 1f;

    public static SettingsManager Instance { get; private set; }

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Reset overlay reference so it finds the one in the new scene
        brightnessOverlay = null;
        brightnessLabel = null;
        ApplyBrightnessOverlay();
    }

    void Start()
    {
        // Wire dropdown via code — avoids Inspector Dynamic int issues
        if (gameModeDropdown != null)
        {
            gameModeDropdown.value = gameMode;
            gameModeDropdown.onValueChanged.RemoveAllListeners();
            gameModeDropdown.onValueChanged.AddListener(SetGameMode);
        }
        if (aiSlider != null)
        {
            aiSlider.value = aiDifficulty;
            aiSlider.onValueChanged.RemoveAllListeners();
            aiSlider.onValueChanged.AddListener(SetAIDifficulty);
        }
        if (soundToggle != null)
        {
            soundToggle.isOn = soundOn;
            soundToggle.onValueChanged.RemoveAllListeners();
            soundToggle.onValueChanged.AddListener(SetSound);
        }
        if (brightnessSlider != null)
        {
            brightnessSlider.minValue = 0.1f;
            brightnessSlider.maxValue = 1f;
            brightnessSlider.value = brightness;
            brightnessSlider.onValueChanged.RemoveAllListeners();
            brightnessSlider.onValueChanged.AddListener(SetBrightness);
        }
        if (brightnessLabel != null)
            brightnessLabel.text = "Brightness: " + Mathf.RoundToInt(brightness * 100) + "%";
        if (brightnessOverlay != null)
        {
            Color c = brightnessOverlay.color;
            c.a = 1f - brightness;
            brightnessOverlay.color = c;
        }
#if UNITY_ANDROID || UNITY_IOS
        Screen.brightness = brightness;
#endif
        if (difficultyLabel != null)
            difficultyLabel.text = aiDifficulty == 0 ? "Easy" : aiDifficulty == 1 ? "Medium" : "Hard";
    }

    public void SetGameMode(int value)
    {
        gameMode = value;
        Debug.Log("Game Mode: " + (gameMode == 0 ? "Human vs Human" : "Human vs AI"));
    }

    public void SetAIDifficulty(float value)
    {
        aiDifficulty = Mathf.RoundToInt(value);
        if (difficultyLabel != null)
            difficultyLabel.text = aiDifficulty == 0 ? "Easy" : aiDifficulty == 1 ? "Medium" : "Hard";
        Debug.Log("AI Difficulty: " + aiDifficulty);
    }

    public void SetSound(bool value)
    {
        soundOn = value;
        Debug.Log("Sound: " + soundOn);
    }

    public void SetBrightness(float value)
    {
        brightness = value;

#if UNITY_ANDROID || UNITY_IOS
        Screen.brightness = brightness;
#endif
        ApplyBrightnessOverlay();

        if (brightnessLabel != null)
            brightnessLabel.text = "Brightness: " + Mathf.RoundToInt(brightness * 100) + "%";
        Debug.Log("Brightness: " + brightness);
    }

    void ApplyBrightnessOverlay()
    {
        // Find overlay in current scene by name in case scene changed
        if (brightnessOverlay == null)
        {
            var go = GameObject.Find("BrightnessOverlay");
            if (go != null) brightnessOverlay = go.GetComponent<UnityEngine.UI.Image>();
        }
        if (brightnessOverlay != null)
        {
            Color c = brightnessOverlay.color;
            c.a = 1f - brightness;
            brightnessOverlay.color = c;
        }
    }
}