using System;
using UnityEngine;
using GoogleMobileAds;
using GoogleMobileAds.Api;


public class AdsManager : Singleton<AdsManager>
{
    private Action _onRewardedAdShow;
    
    void Start()
    {
        NativeBridge.LoadRewardedAd();
    }
    
    
    public void ShowRewardedAd(Action action)
    {
        NativeBridge.ShowRewardedAd();
        _onRewardedAdShow = action;
    }

    public void EndRewardedAd()
    {
        _onRewardedAdShow?.Invoke();
        _onRewardedAdShow = null;
        NativeBridge.LoadRewardedAd();
    }
}
