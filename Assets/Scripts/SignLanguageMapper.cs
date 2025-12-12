using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Maps text input to sign language gestures and manages the animation queue
/// </summary>
public class SignLanguageMapper : MonoBehaviour
{
    [Tooltip("Speed multiplier for sign animations")]
    public float animationSpeed = 1.0f;
    
    [Tooltip("Delay between consecutive signs (in seconds)")]
    public float delayBetweenSigns = 0.2f;

    public AvatarAnimationController avatarController;

    private Queue<SignGesture> gestureQueue = new Queue<SignGesture>();
    private bool isProcessingQueue = false;
    private Dictionary<string, string> wordToSignMap;

    void Awake()
    {
        InitializeSignLanguageDictionary();
    }

    void Start()
    {
        // Auto-find avatar controller if not assigned
        if (avatarController == null)
        {
            avatarController = FindObjectOfType<AvatarAnimationController>();
            if (avatarController != null)
            {
                Debug.Log($"✓ SignLanguageMapper auto-connected to avatar: {avatarController.gameObject.name}");
            }
            else
            {
                Debug.LogWarning("⚠ SignLanguageMapper: No avatar with AvatarAnimationController found in scene!");
            }
        }
    }

    /// <summary>
    /// Initializes the mapping between words and sign language animations
    /// This is a basic implementation - expand with a complete ASL dictionary
    /// </summary>
    private void InitializeSignLanguageDictionary()
    {
        wordToSignMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            // Common words - Using downloaded Mixamo animations
            {"hello", "Waving"},
            {"hi", "Waving"},
            {"wave", "Waving"},
            {"goodbye", "Dismissing Gesture"},
            {"bye", "Dismissing Gesture"},
            {"stop", "Dismissing Gesture"},
            {"good", "Standing Greet"},
            {"morning", "Standing Greet"},
            {"greetings", "Standing Greet"},
            {"thanks", "Sign_Thanks"},
            {"thank", "Sign_Thanks"},
            {"please", "Sign_Please"},
            {"yes", "Sign_Yes"},
            {"no", "Sign_No"},
            {"help", "Sign_Help"},
            {"sorry", "Sign_Sorry"},
            
            // Question words
            {"what", "Sign_What"},
            {"where", "Sign_Where"},
            {"when", "Sign_When"},
            {"who", "Sign_Who"},
            {"why", "Sign_Why"},
            {"how", "Sign_How"},
            
            // Common verbs
            {"go", "Sign_Go"},
            {"come", "Sign_Come"},
            {"eat", "Sign_Eat"},
            {"drink", "Sign_Drink"},
            {"sleep", "Sign_Sleep"},
            {"learn", "Sign_Learn"},
            {"teach", "Sign_Teach"},
            {"read", "Sign_Read"},
            {"write", "Sign_Write"},
            
            // Educational terms
            {"student", "Sign_Student"},
            {"teacher", "Sign_Teacher"},
            {"class", "Sign_Class"},
            {"school", "Sign_School"},
            {"book", "Sign_Book"},
            {"test", "Sign_Test"},
            {"homework", "Sign_Homework"},
        };

        Debug.Log($"Initialized sign language dictionary with {wordToSignMap.Count} entries");
    }

    /// <summary>
    /// Converts a word to sign language and adds it to the gesture queue
    /// </summary>
    public void ProcessWord(string word)
    {
        if (string.IsNullOrEmpty(word))
            return;

        // Initialize dictionary if not already done (for Edit mode testing)
        if (wordToSignMap == null)
        {
            InitializeSignLanguageDictionary();
        }

        if (avatarController == null)
        {
            Debug.LogError("⚠ Cannot process word - Avatar controller not assigned! Please add an avatar to the scene first.");
            return;
        }

        word = word.ToLower().Trim();

        // Remove punctuation
        word = System.Text.RegularExpressions.Regex.Replace(word, @"[^\w\s]", "");

        if (wordToSignMap.ContainsKey(word))
        {
            string animationName = wordToSignMap[word];
            gestureQueue.Enqueue(new SignGesture(word, animationName, SignType.Word));
            Debug.Log($"Queued sign for word: {word} -> {animationName}");
        }
        else
        {
            // If word not found, fingerspell it
            FingerspellWord(word);
        }

        // Start processing queue if not already running
        if (!isProcessingQueue)
        {
            StartCoroutine(ProcessGestureQueue());
        }
    }

    /// <summary>
    /// Processes a complete sentence
    /// </summary>
    public void ProcessSentence(string sentence)
    {
        if (string.IsNullOrEmpty(sentence))
            return;

        string[] words = sentence.Split(new char[] { ' ', '\t', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        
        foreach (string word in words)
        {
            ProcessWord(word);
        }
    }

    /// <summary>
    /// Fingerspells a word letter by letter (for words not in dictionary)
    /// </summary>
    private void FingerspellWord(string word)
    {
        foreach (char letter in word)
        {
            if (char.IsLetter(letter))
            {
                string animationName = $"Sign_Letter_{char.ToUpper(letter)}";
                gestureQueue.Enqueue(new SignGesture(letter.ToString(), animationName, SignType.Letter));
            }
        }
        Debug.Log($"Fingerspelling word: {word}");
    }

    /// <summary>
    /// Processes the gesture queue sequentially
    /// </summary>
    private IEnumerator ProcessGestureQueue()
    {
        isProcessingQueue = true;

        while (gestureQueue.Count > 0)
        {
            SignGesture gesture = gestureQueue.Dequeue();
            
            if (avatarController != null)
            {
                Debug.Log($"▶ Playing animation: {gesture.animationName}");
                avatarController.PlaySignAnimation(gesture.animationName, animationSpeed);
                
                // Wait for animation to complete
                float animationDuration = avatarController.GetAnimationDuration(gesture.animationName);
                Debug.Log($"⏱ Animation duration: {animationDuration} seconds");
                yield return new WaitForSeconds(animationDuration / animationSpeed);
                
                // Small delay between signs
                yield return new WaitForSeconds(delayBetweenSigns);
                Debug.Log($"✓ Completed animation: {gesture.animationName}");
            }
            else
            {
                Debug.LogWarning("⚠ Avatar controller is not assigned! Add an avatar with AvatarAnimationController component.");
                Debug.LogWarning($"⚠ Skipped gesture: {gesture.text}");
                gestureQueue.Clear();
                isProcessingQueue = false;
                yield break;
            }
        }

        isProcessingQueue = false;
    }

    /// <summary>
    /// Clears the gesture queue
    /// </summary>
    public void ClearQueue()
    {
        gestureQueue.Clear();
        StopAllCoroutines();
        isProcessingQueue = false;
        Debug.Log("Gesture queue cleared");
    }

    /// <summary>
    /// Adds a custom word-to-sign mapping
    /// </summary>
    public void AddCustomMapping(string word, string animationName)
    {
        wordToSignMap[word.ToLower()] = animationName;
        Debug.Log($"Added custom mapping: {word} -> {animationName}");
    }

    /// <summary>
    /// Gets the current queue size
    /// </summary>
    public int GetQueueSize()
    {
        return gestureQueue.Count;
    }
}

/// <summary>
/// Represents a single sign language gesture
/// </summary>
[Serializable]
public class SignGesture
{
    public string text;
    public string animationName;
    public SignType type;

    public SignGesture(string text, string animationName, SignType type)
    {
        this.text = text;
        this.animationName = animationName;
        this.type = type;
    }
}

/// <summary>
/// Type of sign gesture
/// </summary>
public enum SignType
{
    Letter,     // Individual letter (fingerspelling)
    Word,       // Complete word sign
    Phrase      // Multi-word phrase
}
