using System;
using UnityEngine;
using GoogleMobileAds.Api;

public class GoogleMobileAdsHandler : IDefaultInAppPurchaseProcessor
{
    private readonly string[] validSkus = { "com.ecode.TrainSurfers" };

    public void ProcessCompletedInAppPurchase(IInAppPurchaseResult result)
    {
        result.FinishPurchase();
        GoogleMobileAdsDemoScript.OutputMessage = "Purchase Succeeded! Credit user here.";
    }

    public bool IsValidPurchase(string sku)
    {
        foreach (string validSku in validSkus)
        {
            if (sku == validSku) return true;
        }
        return false;
    }

    public string AndroidPublicKey
    {
        get { return null; }
    }
}

/// <summary>
/// Offline no-op stub for GoogleMobileAdsScript (ads disabled).
/// </summary>
public class GoogleMobileAdsScript : MonoBehaviour
{
    public static GoogleMobileAdsScript Instance;
    public static BannerView bannerView;
    public static InterstitialAd interstitial, rewardBasedVideo;
    private static string outputMessage = "";

    public string baner_Adr = "";
    public string fullbaner_Adr = "";
    public string video_Adr = "";
    public string baner_IOS = "";
    public string fullbaner_IOS = "";
    public string video_IOS = "";

    public static string OutputMessage
    {
        set { outputMessage = value; }
    }

    void Awake()
    {
        Instance = this;
    }

    public void showbanermain() { }
    public void showbaner() { }
    public void hidebaner() { }
    public void showfullbaner() { }
    public void showvideo() { }
    public void Getadsvideo() { }
    public bool ADS_Video_GetIsloaded() { return false; }
}
