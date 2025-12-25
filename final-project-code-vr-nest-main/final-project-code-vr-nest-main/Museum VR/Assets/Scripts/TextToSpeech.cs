using UnityEngine;

public class TextToSpeech : MonoBehaviour
{
    private AndroidJavaObject tts;

    void Start()
    {
        using (var up = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
        {
            var context = up.GetStatic<AndroidJavaObject>("currentActivity");
            tts = new AndroidJavaObject(
                "android.speech.tts.TextToSpeech",
                context,
                new TTSInitListener()
            );
        }
    }

    public void Speak(string text)
    {
        if (tts != null)
        {
            tts.Call<int>("speak", text, 0, null, null);
        }
    }

    private class TTSInitListener : AndroidJavaProxy
    {
        public TTSInitListener() : base(
            "android.speech.tts.TextToSpeech$OnInitListener")
        { }

        void onInit(int status)
        {
            Debug.Log("TTS initialized with status: " + status);
        }
    }
}
