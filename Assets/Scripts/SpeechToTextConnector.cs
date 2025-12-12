using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>
/// Connects to the speech-to-text web application and retrieves real-time transcribed text
/// </summary>
public class SpeechToTextConnector : MonoBehaviour
{
    [Tooltip("URL of your speech-to-text application")]
    public string apiUrl = "https://speech-to-text-taupe.vercel.app/api/getText";
    
    [Tooltip("Polling interval in seconds")]
    public float pollingInterval = 0.5f;

    public event Action<string> OnTextReceived;
    public event Action<string> OnNewWordDetected;

    private string lastReceivedText = "";
    private bool isRunning = false;

    void Start()
    {
        StartListening();
    }

    /// <summary>
    /// Starts listening for text updates from the web application
    /// </summary>
    public void StartListening()
    {
        if (!isRunning)
        {
            isRunning = true;
            StartCoroutine(PollForText());
            Debug.Log("Started listening to speech-to-text service");
        }
    }

    /// <summary>
    /// Stops listening for text updates
    /// </summary>
    public void StopListening()
    {
        isRunning = false;
        Debug.Log("Stopped listening to speech-to-text service");
    }

    /// <summary>
    /// Continuously polls the web API for new text
    /// </summary>
    private IEnumerator PollForText()
    {
        while (isRunning)
        {
            yield return StartCoroutine(FetchTextFromAPI());
            yield return new WaitForSeconds(pollingInterval);
        }
    }

    /// <summary>
    /// Fetches text from the speech-to-text API
    /// </summary>
    private IEnumerator FetchTextFromAPI()
    {
        using (UnityWebRequest request = UnityWebRequest.Get(apiUrl))
        {
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                try
                {
                    // Parse the JSON response
                    TextResponse response = JsonUtility.FromJson<TextResponse>(request.downloadHandler.text);
                    
                    if (response != null && !string.IsNullOrEmpty(response.text))
                    {
                        ProcessReceivedText(response.text);
                    }
                }
                catch (Exception e)
                {
                    Debug.LogError($"Error parsing API response: {e.Message}");
                }
            }
            else
            {
                Debug.LogWarning($"API request failed: {request.error}");
            }
        }
    }

    /// <summary>
    /// Processes received text and triggers appropriate events
    /// </summary>
    private void ProcessReceivedText(string newText)
    {
        if (newText != lastReceivedText)
        {
            // Detect new words by comparing with last text
            string[] newWords = newText.Split(' ');
            string[] oldWords = lastReceivedText.Split(' ');

            if (newWords.Length > oldWords.Length)
            {
                // New word(s) detected
                for (int i = oldWords.Length; i < newWords.Length; i++)
                {
                    string word = newWords[i].Trim();
                    if (!string.IsNullOrEmpty(word))
                    {
                        OnNewWordDetected?.Invoke(word);
                    }
                }
            }

            lastReceivedText = newText;
            OnTextReceived?.Invoke(newText);
        }
    }

    /// <summary>
    /// Manual method to fetch text (can be called from UI button)
    /// </summary>
    public void FetchTextManually()
    {
        StartCoroutine(FetchTextFromAPI());
    }

    void OnDestroy()
    {
        StopListening();
    }
}

/// <summary>
/// Data structure for API response
/// </summary>
[Serializable]
public class TextResponse
{
    public string text;
    public long timestamp;
}
