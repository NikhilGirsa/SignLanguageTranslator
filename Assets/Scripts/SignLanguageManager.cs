using UnityEngine;

/// <summary>
/// Main manager that integrates all components: API connector, sign mapper, and avatar controller
/// </summary>
public class SignLanguageManager : MonoBehaviour
{
    public SpeechToTextConnector speechConnector;
    public SignLanguageMapper signMapper;
    public AvatarAnimationController avatarController;

    // UI Text components - optional, system works without UI
    // Enable Unity UI package to use these
    // public Text currentTextDisplay;
    // public Text statusDisplay;
    // public Text queueSizeDisplay;

    public bool autoStartOnPlay = true;
    public bool processEntireSentence = false; // If false, processes word by word

    private string currentSentence = "";

    void Start()
    {
        // Validate references
        if (speechConnector == null)
        {
            Debug.LogError("SpeechToTextConnector not assigned!");
            return;
        }

        if (signMapper == null)
        {
            Debug.LogError("SignLanguageMapper not assigned!");
            return;
        }

        if (avatarController == null)
        {
            Debug.LogError("AvatarAnimationController not assigned!");
            return;
        }

        // Subscribe to events
        speechConnector.OnTextReceived += OnTextReceived;
        speechConnector.OnNewWordDetected += OnNewWordDetected;

        // Auto-start if enabled and everything is connected
        if (autoStartOnPlay && avatarController != null)
        {
            StartSystem();
        }
        else if (autoStartOnPlay && avatarController == null)
        {
            Debug.LogWarning("⚠ Auto-start disabled - Avatar controller not assigned. Add an avatar first!");
        }

        UpdateStatus("System Ready");
    }

    /// <summary>
    /// Starts the sign language translation system
    /// </summary>
    public void StartSystem()
    {
        speechConnector.StartListening();
        UpdateStatus("System Running - Listening for speech...");
        Debug.Log("Sign Language Translation System Started");
    }

    /// <summary>
    /// Stops the sign language translation system
    /// </summary>
    public void StopSystem()
    {
        speechConnector.StopListening();
        signMapper.ClearQueue();
        UpdateStatus("System Stopped");
        Debug.Log("Sign Language Translation System Stopped");
    }

    /// <summary>
    /// Called when new text is received from the API
    /// </summary>
    private void OnTextReceived(string text)
    {
        currentSentence = text;
        
        // UI disabled
        // if (currentTextDisplay != null)
        // {
        //     currentTextDisplay.text = text;
        // }

        if (processEntireSentence)
        {
            // Process the entire sentence at once
            signMapper.ProcessSentence(text);
        }

        Debug.Log($"Received text: {text}");
    }

    /// <summary>
    /// Called when a new word is detected
    /// </summary>
    private void OnNewWordDetected(string word)
    {
        if (!processEntireSentence)
        {
            // Process word by word in real-time
            signMapper.ProcessWord(word);
        }

        Debug.Log($"New word detected: {word}");
    }

    /// <summary>
    /// Manually process custom text (useful for testing)
    /// </summary>
    public void ProcessCustomText(string text)
    {
        if (string.IsNullOrEmpty(text))
            return;

        OnTextReceived(text);
        signMapper.ProcessSentence(text);
    }

    /// <summary>
    /// Clears the current gesture queue
    /// </summary>
    public void ClearQueue()
    {
        signMapper.ClearQueue();
        UpdateStatus("Queue Cleared");
    }

    /// <summary>
    /// Updates the status display
    /// </summary>
    private void UpdateStatus(string status)
    {
        // UI disabled
        // if (statusDisplay != null)
        // {
        //     statusDisplay.text = $"Status: {status}";
        // }
        Debug.Log($"Status: {status}");
    }

    void Update()
    {
        // Update queue size display - disabled until UI package enabled
        // if (queueSizeDisplay != null)
        // {
        //     int queueSize = signMapper.GetQueueSize();
        //     queueSizeDisplay.text = $"Queue: {queueSize} gesture(s)";
        // }
    }

    void OnDestroy()
    {
        // Unsubscribe from events
        if (speechConnector != null)
        {
            speechConnector.OnTextReceived -= OnTextReceived;
            speechConnector.OnNewWordDetected -= OnNewWordDetected;
        }
    }

    /// <summary>
    /// Debug method to test with sample text
    /// </summary>
    [ContextMenu("Test with Sample Text")]
    public void TestWithSampleText()
    {
        ProcessCustomText("Hello, how are you today?");
    }
}
