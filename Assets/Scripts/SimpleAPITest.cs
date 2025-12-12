// Example of how to connect Unity to web app using simple HTTP requests
// This is a minimal example for testing purposes

using UnityEngine;
using UnityEngine.Networking;
using System.Collections;

public class SimpleAPITest : MonoBehaviour
{
    // Test this by calling from Unity Inspector or a button
    public void TestAPIConnection()
    {
        StartCoroutine(TestConnection());
    }

    IEnumerator TestConnection()
    {
        string url = "https://speech-to-text-taupe.vercel.app/api/getText";
        
        Debug.Log("Testing API connection...");
        
        UnityWebRequest request = UnityWebRequest.Get(url);
        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            Debug.Log("✓ API Connection Successful!");
            Debug.Log("Response: " + request.downloadHandler.text);
        }
        else
        {
            Debug.LogError("✗ API Connection Failed!");
            Debug.LogError("Error: " + request.error);
        }
    }
}
