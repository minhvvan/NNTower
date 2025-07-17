using System;
using UnityEngine;
using GoogleMobileAds;
using GoogleMobileAds.Api;


public class AdsManager : Singleton<AdsManager>
{
    #if UNITY_ANDROID
    private string _adUnitId = "ca-app-pub-3940256099942544/5224354917";
    #elif UNITY_IPHONE
    private string _adUnitId = "ca-app-pub-3940256099942544/1712485313";
    #else
    private string _adUnitId = "unused";
    #endif

    private RewardedAd _rewardedAd;
    
    void Start()
    {
        NativeBridge.LoadRewardedAd();
    }
    
    
    public void ShowRewardedAd(Action action)
    {
        NativeBridge.ShowRewardedAd();
    }
}
