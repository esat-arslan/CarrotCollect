using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GoogleMobileAds.Api;
using System;


public class AdMobManager : MonoBehaviour
{
    public static AdMobManager Instance;
    private InterstitialAd interstitialAd;
#if UNITY_ANDROID
    private const string AD_UNIT_ID = "ca-app-pub-9589561145005270/9538053362";
#elif UNITY_IPHONE
            private const string AD_UNIT_ID = "ca-app-pub-3940256099942544/4411468910";
#else
            private const string AD_UNIT_ID = "unused";
#endif

    private Action onAdClosedCallback;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }
    private void Start()
    {
        // Initialize Google Mobile Ads SDK.
        MobileAds.Initialize(initStatus =>
        {
            Debug.Log("AdMob initialized");
            LoadAd();
        });
    }


    public void LoadAd()
    {
        Debug.Log("Loading interstitial ad...");

        var adRequest = new AdRequest();
        InterstitialAd.Load(AD_UNIT_ID, adRequest, (InterstitialAd ad, LoadAdError error) =>
        {
            if (error != null || ad == null)
            {
                Debug.LogError("Interstitial failed to load: " + error);
                return;
            }

            Debug.Log("Interstitial loaded successfully");
            interstitialAd = ad;

            // Setup events
            interstitialAd.OnAdFullScreenContentClosed += () =>
            {
                Debug.Log("Interstitial closed. Reloading...");
                LoadAd(); // preload next ad
            };
        });
    }

    public bool HasLoadedAd()
    {
        return interstitialAd != null && interstitialAd.CanShowAd();
    }


    public void ShowAd()
    {
        if (interstitialAd != null && interstitialAd.CanShowAd())
        {
            interstitialAd.Show();
        }
        else
        {
            Debug.Log("Interstitial not ready, loading...");
            LoadAd();
        }
    }

    public void ShowAdWithCallBack(Action onClosed)
    {
        if (interstitialAd != null && interstitialAd.CanShowAd())
        {
            onAdClosedCallback = onClosed;
            interstitialAd.OnAdFullScreenContentClosed += HandleAdClosed;
            interstitialAd.Show();
        }
        else
        {
            Debug.Log("Interstitial not ready, loading");
            LoadAd();
            onClosed?.Invoke();
        }
    }

    private void HandleAdClosed()
    {
        interstitialAd.OnAdFullScreenContentClosed -= HandleAdClosed;
        Debug.Log("Interstitial closed by user.");
        LoadAd();
        onAdClosedCallback?.Invoke();
        onAdClosedCallback = null;
    }

}
