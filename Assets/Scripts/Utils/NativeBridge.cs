using UnityEngine;
using System.Runtime.InteropServices;

public class NativeBridge : MonoBehaviour
{
    [DllImport("__Internal")]
    private static extern void CallJS(string jsCode);
    
    // 점수 공유
    public static void ShareScore(int score, string message = "")
    {
        #if UNITY_WEBGL && !UNITY_EDITOR
            string msg = string.IsNullOrEmpty(message) ? "" : $", '{message}'";
            CallJS($"shareScore({score}{msg})");
        #else
            Debug.Log($"점수 공유: {score}점 - {message}");
        #endif
    }
    
    // 진동
    public static void Vibrate(int duration = 100)
    {
        #if UNITY_WEBGL && !UNITY_EDITOR
            CallJS($"vibrate({duration})");
        #else
            Debug.Log($"진동: {duration}ms");
        #endif
    }
}