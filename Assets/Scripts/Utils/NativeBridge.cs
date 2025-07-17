using UnityEngine;
using System.Runtime.InteropServices;

public class NativeBridge : MonoBehaviour
{
    [DllImport("__Internal")]
    private static extern void CallJS(string jsCode);
    
    // 점수 공유
    public static void ShareScore(int score)
    {
        #if UNITY_WEBGL && !UNITY_EDITOR
            CallJS($"shareScore({score})");
        #else
            Debug.Log($"점수 공유: {score}점");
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
    
    public static void ShowRewardedAd()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
            CallJS("showAd()");
#else
        Debug.Log("광고 보여주기 호출됨");
#endif
    }

    // ✅ 광고 로드 함수
    public static void LoadRewardedAd()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
            CallJS("loadAd()");
#else
        Debug.Log("광고 로드 호출됨");
#endif
    }
}