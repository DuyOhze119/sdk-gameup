#if ADMOB_DEPENDENCIES_INSTALLED
using System;
using GoogleMobileAds.Api;
using UnityEngine;

namespace GameUpSDK.Ads
{
    /// <summary>Đọc tên ad source đã thắng trong AdMob mediation. Chỉ chạy khi <see cref="AdsEvent.CaptureAdSource"/> bật.</summary>
    internal static class AdmobAdSource
    {
        /// <summary>Gọi NGAY trong callback native, khi ad còn sống. Không ném; null = không rõ.</summary>
        public static string Read(Func<ResponseInfo> getResponseInfo)
        {
            if (!AdsEvent.CaptureAdSource) return null;
            try
            {
                return getResponseInfo()?.GetLoadedAdapterResponseInfo()?.AdSourceName;
            }
            catch (Exception e)
            {
                Debug.LogError($"[GameUp.Ads AdmobAdSource] {e.Message}");
                Debug.LogException(e);
                return null;
            }
        }
    }
}
#endif
