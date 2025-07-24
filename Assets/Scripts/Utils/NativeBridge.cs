using UnityEngine;
using System.Runtime.InteropServices;

public class NativeBridge : MonoBehaviour
{
    [DllImport("__Internal")]
    private static extern void CallJS(string jsCode);
    
    // Unity → JavaScript (기존)
    public static void ShareScore(int score)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
            CallJS($"shareScore({score})");
#else
        Debug.Log($"점수 공유: {score}점");
#endif
    }
    
    public static void Vibrate(int duration = 100)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
            CallJS($"vibrate({duration})");
#else
        Debug.Log($"진동: {duration}ms");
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
    
    public static void ShowRewardedAd()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
            CallJS("showAd()");
#else
        Debug.Log("광고 보여주기 호출됨");
#endif
    }
    
    // JavaScript → Unity (새로 추가)
    public void OnAppBackground(string state) 
    {
        Debug.Log("앱이 백그라운드로 전환됨: " + state);
        // 게임 일시정지, 사운드 음소거 등
        SoundManager.Instance.StopBgm();
        Time.timeScale = 0f;
    }
    
    public void OnAppForeground(string state) 
    {
        Debug.Log("앱이 포그라운드로 전환됨: " + state);
        // 게임 재개
        SoundManager.Instance.ResumeBgm();
        Time.timeScale = 1f;
    }
    
    public void OnAppInactive(string state) 
    {
        Debug.Log("앱이 비활성 상태: " + state);
        // 필요시 처리
    }

    // 광고 재생
    public void OnShowRewardedAd()
    {
        SoundManager.Instance.StopBgm();
        Time.timeScale = 0f;
    }

    // 광고 
    public void OnEndRewardedAd()
    {
        Time.timeScale = 1f;
        SoundManager.Instance.ResumeBgm();
        AdsManager.Instance.EndRewardedAd();
    }
}