using UnityEngine;
using System.Runtime.InteropServices;

public class NativeBridge : MonoBehaviour
{
    private static string GenerateShareMessage(int score) {
        if (score >= 1000) {
            return $"🏆 냥냥타워에서 {score}점! 고양이 마스터가 되었다냥! 🐱✨";
        } 
        if (score >= 500) {
            return $"🎉 냥냥타워에서 {score}점 달성! 대단한 실력이다냥! 🐱";
        } 
        if (score >= 100) {
            return $"😺 냥냥타워에서 {score}점! 꽤 잘하는데냥? 🐱";
        }
        return $"🐾 냥냥타워에서 {score}점! 연습이 더 필요하다냥~ 🐱";
    }
    
    [DllImport("__Internal")]
    private static extern void CallJS(string jsCode);
    
    // Unity → JavaScript (기존)
    public static void ShareScore(int score)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
            CallJS($"shareScore({score})");
#elif UNITY_ANDROID
        AndroidJavaClass intentClass = new AndroidJavaClass("android.content.Intent");
        AndroidJavaObject intentObject = new AndroidJavaObject("android.content.Intent");

        // 공유 타입 설정
        intentObject.Call<AndroidJavaObject>("setAction", intentClass.GetStatic<string>("ACTION_SEND"));
        intentObject.Call<AndroidJavaObject>("setType", "text/plain");

        // 공유할 텍스트 설정
        intentObject.Call<AndroidJavaObject>("putExtra", intentClass.GetStatic<string>("EXTRA_TEXT"), GenerateShareMessage(score));

        // 현재 액티비티 가져오기
        AndroidJavaClass unity = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        AndroidJavaObject currentActivity = unity.GetStatic<AndroidJavaObject>("currentActivity");

        // 공유 인텐트 시작
        AndroidJavaObject chooser = intentClass.CallStatic<AndroidJavaObject>(
            "createChooser", intentObject, "Share via");

        currentActivity.Call("startActivity", chooser);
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
}