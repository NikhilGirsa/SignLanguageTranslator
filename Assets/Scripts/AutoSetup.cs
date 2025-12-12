using UnityEngine;

/// <summary>
/// Helper script to automatically setup the sign language system for testing
/// Attach this to an empty GameObject and it will create the basic structure
/// </summary>
public class AutoSetup : MonoBehaviour
{
    [ContextMenu("Setup Sign Language System")]
    public void SetupSystem()
    {
        // Find or create SignLanguageSystem
        GameObject systemObj = GameObject.Find("SignLanguageSystem");
        if (systemObj == null)
        {
            systemObj = new GameObject("SignLanguageSystem");
            Debug.Log("✓ Created SignLanguageSystem GameObject");
        }

        // Add components if they don't exist
        if (systemObj.GetComponent<SpeechToTextConnector>() == null)
        {
            systemObj.AddComponent<SpeechToTextConnector>();
            Debug.Log("✓ Added SpeechToTextConnector");
        }

        if (systemObj.GetComponent<SignLanguageMapper>() == null)
        {
            systemObj.AddComponent<SignLanguageMapper>();
            Debug.Log("✓ Added SignLanguageMapper");
        }

        if (systemObj.GetComponent<SignLanguageManager>() == null)
        {
            systemObj.AddComponent<SignLanguageManager>();
            Debug.Log("✓ Added SignLanguageManager");
        }

        // Try to auto-connect components
        var manager = systemObj.GetComponent<SignLanguageManager>();
        manager.speechConnector = systemObj.GetComponent<SpeechToTextConnector>();
        manager.signMapper = systemObj.GetComponent<SignLanguageMapper>();

        // Try to find avatar in scene
        var animControllers = FindObjectsOfType<AvatarAnimationController>();
        if (animControllers.Length > 0)
        {
            manager.avatarController = animControllers[0];
            var mapper = systemObj.GetComponent<SignLanguageMapper>();
            mapper.avatarController = animControllers[0];
            Debug.Log($"✓ Connected to avatar: {animControllers[0].gameObject.name}");
        }
        else
        {
            Debug.LogWarning("⚠ No avatar with AvatarAnimationController found. Please add avatar manually.");
        }

        Debug.Log("========================================");
        Debug.Log("✓ Setup Complete!");
        Debug.Log("Next steps:");
        Debug.Log("1. Import a 3D avatar (FBX) into Assets/Models");
        Debug.Log("2. Set its rig to Humanoid");
        Debug.Log("3. Add it to the scene");
        Debug.Log("4. Add AvatarAnimationController component to it");
        Debug.Log("5. Run this setup again to auto-connect");
        Debug.Log("========================================");
    }

    [ContextMenu("Test System")]
    public void TestSystem()
    {
        var manager = FindObjectOfType<SignLanguageManager>();
        var mapper = FindObjectOfType<SignLanguageMapper>();
        var avatarController = FindObjectOfType<AvatarAnimationController>();
        
        if (avatarController == null)
        {
            Debug.LogError("✗ Cannot test - No avatar found!");
            Debug.LogError("Please add a 3D avatar first:");
            Debug.LogError("1. Download FBX from Mixamo");
            Debug.LogError("2. Drag into Assets/Models");
            Debug.LogError("3. Set Rig to Humanoid");
            Debug.LogError("4. Drag into scene");
            Debug.LogError("5. Add AvatarAnimationController component");
            Debug.LogError("6. Run 'Setup Sign Language System' again");
            return;
        }
        
        // Ensure connections are made before testing
        if (manager != null && mapper != null)
        {
            manager.avatarController = avatarController;
            mapper.avatarController = avatarController;
            
            // Force initialize the mapper if not in play mode
            if (!Application.isPlaying && mapper.avatarController == null)
            {
                mapper.avatarController = avatarController;
            }
            
            Debug.Log("✓ Reconnected avatar controller for testing");
            Debug.Log($"✓ Manager has avatar: {manager.avatarController != null}");
            Debug.Log($"✓ Mapper has avatar: {mapper.avatarController != null}");
        }
        
        if (manager != null)
        {
            Debug.Log("✓ Sending test text: 'hello good morning bye'");
            manager.ProcessCustomText("hello good morning bye");
        }
        else
        {
            Debug.LogError("✗ SignLanguageManager not found!");
        }
    }

    [ContextMenu("Test: Hello")]
    public void TestHello()
    {
        var manager = FindObjectOfType<SignLanguageManager>();
        if (manager != null)
        {
            Debug.Log("Testing: hello");
            manager.ProcessCustomText("hello");
        }
    }

    [ContextMenu("Test: Good Morning")]
    public void TestGoodMorning()
    {
        var manager = FindObjectOfType<SignLanguageManager>();
        if (manager != null)
        {
            Debug.Log("Testing: good morning");
            manager.ProcessCustomText("good morning");
        }
    }

    [ContextMenu("Test: Goodbye")]
    public void TestGoodbye()
    {
        var manager = FindObjectOfType<SignLanguageManager>();
        if (manager != null)
        {
            Debug.Log("Testing: bye");
            manager.ProcessCustomText("bye");
        }
    }

    [ContextMenu("Test: All Three")]
    public void TestAllThree()
    {
        var manager = FindObjectOfType<SignLanguageManager>();
        if (manager != null)
        {
            Debug.Log("Testing: hello good morning bye");
            manager.ProcessCustomText("hello good morning bye");
        }
    }

    [ContextMenu("Check Status")]
    public void CheckStatus()
    {
        Debug.Log("========== SYSTEM STATUS ==========");
        
        var connector = FindObjectOfType<SpeechToTextConnector>();
        var mapper = FindObjectOfType<SignLanguageMapper>();
        var manager = FindObjectOfType<SignLanguageManager>();
        var avatarController = FindObjectOfType<AvatarAnimationController>();

        Debug.Log($"SpeechToTextConnector: {(connector != null ? "✓ Found" : "✗ Missing")}");
        Debug.Log($"SignLanguageMapper: {(mapper != null ? "✓ Found" : "✗ Missing")}");
        Debug.Log($"SignLanguageManager: {(manager != null ? "✓ Found" : "✗ Missing")}");
        Debug.Log($"AvatarAnimationController: {(avatarController != null ? "✓ Found on " + avatarController.gameObject.name : "✗ Missing - Add avatar first")}");
        
        if (manager != null)
        {
            Debug.Log($"Manager → Connector: {(manager.speechConnector != null ? "✓ Connected" : "✗ Not connected")}");
            Debug.Log($"Manager → Mapper: {(manager.signMapper != null ? "✓ Connected" : "✗ Not connected")}");
            Debug.Log($"Manager → Avatar: {(manager.avatarController != null ? "✓ Connected" : "✗ Not connected")}");
        }

        Debug.Log("====================================");
    }
}
