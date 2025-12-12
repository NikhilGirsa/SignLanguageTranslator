# Sign Language Avatar System - Unity Project

## 🎯 Project Overview

This Unity project creates a real-time 3D sign language avatar that translates speech to sign language for deaf students. It integrates with your speech-to-text web application at https://speech-to-text-taupe.vercel.app/

### Features

- ✅ Real-time speech-to-text integration
- ✅ Text-to-sign language mapping
- ✅ 3D avatar animation system
- ✅ Word-by-word or sentence processing
- ✅ ASL fingerspelling for unknown words
- ✅ Customizable animation speed
- ✅ Queue management for smooth animations

---

## 📁 Project Structure

```
SignLanguageAvatar/
├── Assets/
│   ├── Scripts/
│   │   ├── SpeechToTextConnector.cs      # API integration
│   │   ├── SignLanguageMapper.cs          # Text-to-sign mapping
│   │   ├── AvatarAnimationController.cs   # Animation control
│   │   ├── SignLanguageManager.cs         # Main manager
│   │   └── SignLanguageUI.cs              # UI controller
│   ├── Animations/                         # Animation files
│   ├── Models/                             # 3D avatar models
│   ├── Scenes/                             # Unity scenes
│   ├── Prefabs/                            # Reusable objects
│   └── Resources/                          # Assets loaded at runtime
```

---

## 🚀 Getting Started

### Prerequisites

- Unity 2021.3 LTS or later
- TextMeshPro (included in Unity)
- A 3D humanoid avatar model with animations

### Step 1: Open the Project

1. Open Unity Hub
2. Click "Add" and select the `SignLanguageAvatar` folder
3. Open the project

### Step 2: Import a 3D Avatar

You have several options for getting a sign language avatar:

#### Option A: Free Resources

1. **Mixamo** (Recommended for beginners)

   - Go to https://www.mixamo.com
   - Download a humanoid character
   - Import to Unity (Assets > Import Package > Custom Package)

2. **Unity Asset Store**
   - Search for "humanoid character"
   - Import free character models

#### Option B: Custom Avatar

- Use Blender, Maya, or other 3D software
- Ensure the model has a humanoid rig
- Export as FBX format

### Step 3: Configure the Avatar

1. Drag your avatar model into the Scene
2. Select the avatar in the Hierarchy
3. Add the `AvatarAnimationController` component
4. Configure the Animator:
   - Create an Animator Controller (Assets > Create > Animator Controller)
   - Assign it to the avatar's Animator component

---

## 🎬 Creating Sign Language Animations

### For Real Implementation:

You'll need actual ASL animation data. Here are your options:

#### Option 1: Motion Capture (Professional)

- Use motion capture suits to record real ASL interpreters
- Clean and process the data
- Import as animation clips

#### Option 2: Use Existing ASL Animation Libraries

- **SigningAvatar** - Open-source ASL animations
- **JASigning** - Java-based signing avatars
- **eSIGN** - European sign language animations

#### Option 3: Procedural Animation (For Testing)

- Use Unity's Animation window to create basic gestures
- Create simple hand movements for testing
- Replace with real ASL animations later

### Animation Naming Convention:

The system expects animations named as:

- Words: `Sign_Hello`, `Sign_Goodbye`, `Sign_Thanks`
- Letters: `Sign_Letter_A`, `Sign_Letter_B`, etc.
- Custom: Add your own in `SignLanguageMapper.cs`

---

## 🔧 Configuration

### 1. Setup the Manager

1. Create an empty GameObject in your scene (Right-click > Create Empty)
2. Name it "SignLanguageSystem"
3. Add the `SignLanguageManager` component
4. Assign references:
   - Speech Connector
   - Sign Mapper
   - Avatar Controller

### 2. Configure API Connection

Edit the `SpeechToTextConnector.cs` settings:

```csharp
public string apiUrl = "https://speech-to-text-taupe.vercel.app/api/getText";
public float pollingInterval = 0.5f; // Adjust as needed
```

### 3. Create API Endpoint (Backend)

Your web app needs to provide a REST endpoint:

```javascript
// Example: Add this to your Next.js/Vercel app
// pages/api/getText.js

export default function handler(req, res) {
  // Return the current transcribed text
  res.status(200).json({
    text: currentTranscribedText,
    timestamp: Date.now(),
  });
}
```

Or use WebSocket for real-time updates (more efficient):

```javascript
// Use Socket.IO or WebSocket
// Send text updates as they happen
```

### 4. Setup UI (Optional)

1. Create a Canvas (Right-click > UI > Canvas)
2. Add UI elements:
   - Text displays for current text
   - Buttons for Start/Stop
   - Input field for testing
3. Add the `SignLanguageUI` component
4. Connect UI elements in the Inspector

---

## 📝 How It Works

### Data Flow:

```
Speech-to-Text Web App
         ↓
   [API Endpoint]
         ↓
SpeechToTextConnector (polls/listens)
         ↓
SignLanguageManager (receives text)
         ↓
SignLanguageMapper (converts to signs)
         ↓
AvatarAnimationController (plays animations)
         ↓
   3D Avatar performs signs
```

### Processing Modes:

1. **Word-by-Word Mode** (Real-time)

   - Processes each word as it's detected
   - More responsive but may queue many gestures

2. **Sentence Mode** (Batch)
   - Waits for complete sentences
   - Better for longer text

---

## 🎮 Testing

### In-Editor Testing:

1. Click on the `SignLanguageManager` in the hierarchy
2. In the Inspector, find "Test With Sample Text" at the bottom
3. Right-click the component header > "Test with Sample Text"
4. Or use the test input field in the UI

### Runtime Testing:

1. Press Play in Unity
2. Open your web app: https://speech-to-text-taupe.vercel.app/
3. Speak into the microphone
4. Watch the avatar perform signs in Unity

---

## 🎨 Customization

### Adding New Signs:

Edit `SignLanguageMapper.cs`:

```csharp
private void InitializeSignLanguageDictionary()
{
    wordToSignMap = new Dictionary<string, string>()
    {
        {"hello", "Sign_Hello"},
        {"yourword", "Sign_YourWord"},  // Add your word
        // ... more words
    };
}
```

### Adjusting Animation Speed:

```csharp
manager.signMapper.animationSpeed = 1.5f; // 1.5x speed
```

### Changing Queue Delays:

```csharp
manager.signMapper.delayBetweenSigns = 0.3f; // 300ms delay
```

---

## 🌐 Integration with Your Web App

### Option 1: REST API (Current Implementation)

**Pros:** Simple, works immediately
**Cons:** Polling creates delay

### Option 2: WebSocket (Recommended)

**Pros:** Real-time, efficient
**Cons:** Requires more setup

To implement WebSocket:

1. Install a Unity WebSocket package (e.g., WebSocket-Sharp)
2. Modify `SpeechToTextConnector.cs` to use WebSocket instead of polling
3. Update your web app to broadcast text via WebSocket

Example:

```csharp
using WebSocketSharp;

WebSocket ws = new WebSocket("wss://speech-to-text-taupe.vercel.app/socket");
ws.OnMessage += (sender, e) => {
    TextResponse data = JsonUtility.FromJson<TextResponse>(e.Data);
    ProcessReceivedText(data.text);
};
ws.Connect();
```

---

## 🎓 For Educational Use

### Accessibility Features to Add:

1. **Subtitles** - Display text alongside signs
2. **Speed Control** - Let users adjust signing speed
3. **Replay** - Allow rewatching of previous signs
4. **Dictionary Mode** - Browse available signs
5. **Practice Mode** - Learn individual signs

### Example Enhancement:

```csharp
public class SubtitleSystem : MonoBehaviour
{
    public TextMeshProUGUI subtitleText;

    void Start()
    {
        manager.speechConnector.OnTextReceived += (text) => {
            subtitleText.text = text;
        };
    }
}
```

---

## 📚 Resources for ASL Animations

### Free Resources:

1. **ASL-LEX** - ASL lexicon database
2. **Signing Savvy** - ASL dictionary (for reference)
3. **HandSpeak** - ASL resources

### Professional Options:

1. **Motion Capture Studios** - Record real interpreters
2. **Animation Studios** - Commission custom animations
3. **ASL Consultants** - Ensure accuracy

---

## 🐛 Troubleshooting

### Avatar Not Animating:

1. Check if Animator Controller is assigned
2. Verify animation clips are added to the controller
3. Check animation names match the dictionary

### No Text Received:

1. Verify API URL is correct
2. Check your web app is running
3. Look for errors in Unity Console
4. Test API in browser first

### Slow Performance:

1. Reduce polling interval
2. Optimize animation clips
3. Use LOD (Level of Detail) for avatar
4. Consider WebSocket instead of polling

---

## 🚀 Deployment

### Building the Application:

1. File > Build Settings
2. Select your platform (Windows, Mac, WebGL)
3. Click "Build"

### For WebGL (Web Browser):

1. Select WebGL platform
2. Build the project
3. Host the build files on a web server
4. Users can access via browser

### For Desktop:

1. Select Windows/Mac/Linux
2. Build as standalone application
3. Distribute the executable

---

## 📄 License & Credits

This is an educational project for accessibility.

### Recommended Credits:

- Your development team
- ASL community consultants
- Animation source credits
- Open-source libraries used

---

## 🔮 Future Enhancements

1. **Multi-Language Support** - Add other sign languages (BSL, ASL, ISL)
2. **AI-Powered Animation** - Use ML to generate animations
3. **Facial Expressions** - Add emotional context
4. **Two-Way Translation** - Sign language to text
5. **Mobile Support** - iOS/Android apps
6. **VR/AR Support** - Immersive experience

---

## 🆘 Support

For issues or questions:

1. Check Unity Console for errors
2. Review this documentation
3. Test API endpoint separately
4. Verify avatar setup

---

## 🎉 Quick Start Checklist

- [ ] Open project in Unity
- [ ] Import 3D humanoid avatar
- [ ] Add Animator Controller
- [ ] Create at least 5 test animations
- [ ] Update API URL in SpeechToTextConnector
- [ ] Setup SignLanguageManager in scene
- [ ] Test with sample text
- [ ] Connect to web app
- [ ] Test with live speech
- [ ] Add UI for user control

---

**Good luck with your accessibility project! This will make a real difference for deaf students.** 🎓✨
