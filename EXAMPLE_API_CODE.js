// Example API endpoint for Next.js to work with Unity
// Place this in your web app: pages/api/getText.js (or app/api/getText/route.js for App Router)

// FOR PAGES ROUTER (pages/api/getText.js):
// ==========================================

let currentTranscribedText = "";

export default function handler(req, res) {
  // Enable CORS so Unity can access this endpoint
  res.setHeader("Access-Control-Allow-Origin", "*");
  res.setHeader("Access-Control-Allow-Methods", "GET, POST, OPTIONS");
  res.setHeader("Access-Control-Allow-Headers", "Content-Type");

  // Handle preflight request
  if (req.method === "OPTIONS") {
    res.status(200).end();
    return;
  }

  // GET request - Unity polls this to get current text
  if (req.method === "GET") {
    res.status(200).json({
      text: currentTranscribedText,
      timestamp: Date.now(),
    });
  }

  // POST request - Your speech recognition sends updates here
  else if (req.method === "POST") {
    const { text } = req.body;

    if (text !== undefined) {
      currentTranscribedText = text;
      console.log("Updated text:", text);
    }

    res.status(200).json({
      success: true,
      message: "Text updated",
    });
  } else {
    res.status(405).json({ error: "Method not allowed" });
  }
}

// FOR APP ROUTER (app/api/getText/route.js):
// ==========================================

/*
import { NextResponse } from 'next/server';

let currentTranscribedText = "";

// GET request - Unity polls this
export async function GET(request) {
  return NextResponse.json({
    text: currentTranscribedText,
    timestamp: Date.now()
  });
}

// POST request - Speech recognition updates this
export async function POST(request) {
  const body = await request.json();
  const { text } = body;
  
  if (text !== undefined) {
    currentTranscribedText = text;
    console.log('Updated text:', text);
  }
  
  return NextResponse.json({ 
    success: true,
    message: 'Text updated'
  });
}
*/

// HOW TO USE IN YOUR SPEECH RECOGNITION COMPONENT:
// ================================================

/*
import { useEffect, useState } from 'react';

export default function SpeechToText() {
  const [transcript, setTranscript] = useState('');
  
  useEffect(() => {
    // Setup speech recognition
    const SpeechRecognition = window.SpeechRecognition || window.webkitSpeechRecognition;
    const recognition = new SpeechRecognition();
    
    recognition.continuous = true;
    recognition.interimResults = true;
    
    recognition.onresult = async (event) => {
      const result = event.results[event.results.length - 1];
      const transcriptText = result[0].transcript;
      
      // Update local state
      setTranscript(transcriptText);
      
      // Send to Unity via API
      if (result.isFinal) {
        await fetch('/api/getText', {
          method: 'POST',
          headers: { 'Content-Type': 'application/json' },
          body: JSON.stringify({ text: transcriptText })
        });
      }
    };
    
    return () => recognition.stop();
  }, []);
  
  return (
    <div>
      <p>{transcript}</p>
    </div>
  );
}
*/

// TESTING:
// ========

// 1. Start your web app: npm run dev

// 2. Test GET endpoint in browser:
//    http://localhost:3000/api/getText
//    Should return: {"text":"","timestamp":1234567890}

// 3. Test POST with curl:
//    curl -X POST http://localhost:3000/api/getText \
//      -H "Content-Type: application/json" \
//      -d '{"text":"Hello world"}'

// 4. Test GET again - should show "Hello world"

// 5. Connect Unity and test!

// DEPLOYMENT TO VERCEL:
// ======================

// 1. Push to GitHub
// 2. Import to Vercel
// 3. Deploy
// 4. Your API will be at: https://your-app.vercel.app/api/getText
// 5. Update Unity's SpeechToTextConnector with this URL

// TROUBLESHOOTING:
// ================

// If Unity can't connect:
// - Check CORS headers are set
// - Verify API URL in Unity is correct
// - Test API in browser first
// - Check Vercel logs for errors

// If text doesn't update:
// - Check POST request is being sent
// - Verify JSON format matches
// - Check browser console for errors
// - Check Unity console for errors
