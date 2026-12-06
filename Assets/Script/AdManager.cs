using System;
using GoogleMobileAds.Api;
using UnityEngine;

public class AdManager : MonoBehaviour
{
    public static AdManager Instance { get; private set; }

    private const string InterstitialAdUnitId = "ca-app-pub-3940256099942544/1033173712"; 
    private const string RewardedAdUnitId = "ca-app-pub-3940256099942544/5224354917"; 
    private const string BannerAdUnitId = "ca-app-pub-3940256099942544/6300978111"; 

 

    private InterstitialAd interstitialAd;
    private RewardedAd rewardedAd;
    private BannerView bannerView;

    private float lastInterstitialShownTime = -999f;
    private const float InterstitialCooldownSeconds = 180f; 

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        MobileAds.Initialize(initStatus =>
        {
            Debug.Log("[AdManager] Mobile Ads SDK initialized.");
            LoadInterstitial();
            LoadRewarded();
        });
    }


    public void LoadInterstitial()
    {
        if (interstitialAd != null)
        {
            interstitialAd.Destroy();
            interstitialAd = null;
        }

        var adRequest = new AdRequest();
        InterstitialAd.Load(InterstitialAdUnitId, adRequest, (ad, error) =>
        {
            if (error != null || ad == null)
            {
                Debug.LogWarning("[AdManager] Interstitial failed to load: " + error);
                return;
            }
            interstitialAd = ad;
            interstitialAd.OnAdFullScreenContentClosed += () =>
            {
                LoadInterstitial();
            };
        });
    }

    public void ShowInterstitialBetweenLevels()
    {
        bool cooldownPassed = Time.realtimeSinceStartup - lastInterstitialShownTime >= InterstitialCooldownSeconds;

        if (cooldownPassed && interstitialAd != null && interstitialAd.CanShowAd())
        {
            interstitialAd.Show();
            lastInterstitialShownTime = Time.realtimeSinceStartup;
        }
        else
        {
            Debug.Log("[AdManager] Interstitial skipped (cooldown or not ready).");
        }
    }


    public void LoadRewarded()
    {
        if (rewardedAd != null)
        {
            rewardedAd.Destroy();
            rewardedAd = null;
        }

        var adRequest = new AdRequest();
        RewardedAd.Load(RewardedAdUnitId, adRequest, (ad, error) =>
        {
            if (error != null || ad == null)
            {
                Debug.LogWarning("[AdManager] Rewarded failed to load: " + error);
                return;
            }
            rewardedAd = ad;
            rewardedAd.OnAdFullScreenContentClosed += () =>
            {
                LoadRewarded();
            };
        });
    }

    public bool IsRewardedReady()
    {
        return rewardedAd != null && rewardedAd.CanShowAd();
    }

    public void ShowRewarded(Action onReward)
    {
        if (rewardedAd != null && rewardedAd.CanShowAd())
        {
            rewardedAd.Show((Reward reward) =>
            {
                Debug.Log("[AdManager] User earned reward: " + reward.Amount + " " + reward.Type);
                onReward?.Invoke();
            });
        }
        else
        {
            Debug.Log("[AdManager] Rewarded ad not ready.");
        }
    }


    public void ShowBanner()
    {
        if (bannerView == null)
        {
            bannerView = new BannerView(BannerAdUnitId, AdSize.Banner, AdPosition.Bottom);
        }
        var adRequest = new AdRequest();
        bannerView.LoadAd(adRequest);
        bannerView.Show();
    }

    public void HideBanner()
    {
        bannerView?.Hide();
    }
}