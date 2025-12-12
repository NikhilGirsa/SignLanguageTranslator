using UnityEngine;

/// <summary>
/// UI Controller for the sign language translation system
/// NOTE: This script requires Unity UI (Legacy) package to be enabled
/// For now, it's disabled. The system works without UI.
/// </summary>
public class SignLanguageUI : MonoBehaviour
{
    public SignLanguageManager manager;

    // UI components commented out until Unity UI package is enabled
    /*
    public Button startButton;
    public Button stopButton;
    public Button clearQueueButton;
    public InputField testInputField;
    public Button testButton;
    public Slider speedSlider;
    public Text speedValueText;

    public GameObject settingsPanel;
    public Toggle autoProcessToggle;
    */

    void Start()
    {
        // UI setup disabled - enable Unity UI package first
        /*
        // Setup button listeners
        if (startButton != null)
            startButton.onClick.AddListener(OnStartClicked);

        if (stopButton != null)
            stopButton.onClick.AddListener(OnStopClicked);

        if (clearQueueButton != null)
            clearQueueButton.onClick.AddListener(OnClearQueueClicked);

        if (testButton != null)
            testButton.onClick.AddListener(OnTestClicked);

        // Setup slider
        if (speedSlider != null)
        {
            speedSlider.onValueChanged.AddListener(OnSpeedChanged);
            speedSlider.value = 1.0f;
        }

        // Setup toggle
        if (autoProcessToggle != null)
        {
            autoProcessToggle.onValueChanged.AddListener(OnAutoProcessToggled);
        }
        */
    }

    private void OnStartClicked()
    {
        if (manager != null)
        {
            manager.StartSystem();
        }
    }

    private void OnStopClicked()
    {
        if (manager != null)
        {
            manager.StopSystem();
        }
    }

    private void OnClearQueueClicked()
    {
        if (manager != null)
        {
            manager.ClearQueue();
        }
    }

    private void OnTestClicked()
    {
        // UI disabled
        /*
        if (manager != null && testInputField != null)
        {
            string text = testInputField.text;
            if (!string.IsNullOrEmpty(text))
            {
                manager.ProcessCustomText(text);
                testInputField.text = "";
            }
        }
        */
    }

    private void OnSpeedChanged(float value)
    {
        // UI disabled
        /*
        if (manager != null && manager.signMapper != null)
        {
            manager.signMapper.animationSpeed = value;
            
            if (speedValueText != null)
            {
                speedValueText.text = $"{value:F1}x";
            }
        }
        */
    }

    private void OnAutoProcessToggled(bool isOn)
    {
        // UI disabled
        /*
        if (manager != null)
        {
            manager.processEntireSentence = !isOn;
        }
        */
    }

    public void ToggleSettingsPanel()
    {
        // UI disabled
        /*
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(!settingsPanel.activeSelf);
        }
        */
    }
}
