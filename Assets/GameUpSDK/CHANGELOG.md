# Changelog

Tất cả thay đổi đáng chú ý của **GameUp SDK** (`com.ohze.gameup.sdk`) được ghi ở đây.

Định dạng theo [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

## [Unreleased]

### Added

- **Chỉ dùng một mạng quảng cáo** (`GameUpAdsConfig.mediationMode`, tab `Cài đặt chung & Thứ tự ưu tiên`): `Waterfall` (mặc định, như cũ) dùng mọi mạng đã cài và mạng nào cũng tự tải sẵn ad; `Single` chỉ init, tải và hiện ad ở mạng được chọn, tránh cùng một format bị request ở cả MAX lẫn AdMob. AdMob vẫn giữ trong project để hiện CMP/GDPR. Tab Setup cảnh báo format chỉ có ID ở mạng bị tắt. Asset cũ được đọc là `Waterfall` nên game đang chạy không đổi hành vi.
  - **Giữ AdMob cho native** (`keepAdmobNative`, ô "Giữ AdMob cho quảng cáo native"): dùng cho game chạy MAX nhưng vẫn cần native. AdMob init nhưng chỉ tải Native Ad và Native Overlay; ID inter, rewarded, banner (gồm collapsible native banner) và App Open của AdMob bị bỏ qua dù còn điền. Không bật mà chọn chỉ MAX thì `ShowNativeAd` gọi `onFail` ngay.
  - Chọn **chỉ MAX** (không giữ native) thì adapter mediation của AdMob không bao giờ chạy: tab Setup và tab AdMob Adapters có nút gỡ toàn bộ adapter (giữ plugin Google Mobile Ads), "Cài tất cả" bỏ qua chúng, và kiểm tra lúc build cảnh báo nếu còn sót.

### Fixed

- **Bật "Giữ AdMob cho quảng cáo native" thì `ShowBanner` / `HideBanner` văng `ArgumentNullException`**: AdMob lúc đó không có ID banner (null) mà vẫn bị hỏi trạng thái. Cùng lỗi này làm bảng `AdsExample` không hiện trạng thái native.
- **Mất quảng cáo khi đổi scene lúc ads đang chờ tải**: `TimerHelper` bị huỷ cùng scene nên các lệnh hẹn giờ đang chờ mất theo — preload rải chậm sau init (rewarded, banner), load lại sau khi no-fill, và chờ reward tới muộn (người chơi không nhận được cả `onSuccess` lẫn `onFail`). Hay gặp khi scene loading chuyển đi ngay sau khi ads init. Giờ `TimerHelper` sống xuyên scene.
- Nhận sai trạng thái và không gỡ được adapter AdMob của Meta (`MetaAudienceNetwork`) và i-mobile (`IMobile`) vì sai đường dẫn thư mục.

## [2.2.1] — 2026-12-21

### Summary

Đồng bộ từ `gameup-unity-template` bản 2.2.1. **Giữ nguyên** namespace, tên asmdef, menu `GameUp SDK/…`, đường dẫn `Assets/SDK` và GUID `.meta`; vẫn không phụ thuộc GameUp Core. Giữ các sửa CMP / build iOS riêng của repo này (`__has_include`, `MarshalAs(I1)`, `NativeBanner_SetLogCallback`).

### Added

- **Cài MAX một nút**: `GameUp SDK → Cài AppLovin MAX + adapter mặc định` (hoặc nút trong tab MAX Mediation) cài plugin rồi tự cài 9 adapter mặc định khớp native SDK với AdMob. "Cài tất cả" ở tab Dependencies khi tick MAX cũng tự cài đủ bộ này.
- Bản test quảng cáo: tự ký bằng key debug khi chưa nhập mật khẩu keystore, in GAID của máy ra log, cảnh báo khi MAX chưa khai Test Devices (MAX không có ID mẫu nên sẽ ra quảng cáo thật).
- **Cập nhật SDK quảng cáo bằng một nút** (`GameUp SDK → Update Ad SDKs (AdMob + MAX + adapters)`): tải đủ Google Mobile Ads, plugin MAX và mọi adapter đang có theo đúng cặp phiên bản tương thích rồi mới import; tải thiếu file nào thì không đổi gì trong project. Dọn luôn file cũ mà bản mới đổi tên. Bản GMA mới hơn nhưng chưa dùng được thì hiện kèm lý do.
- **Bản test quảng cáo** (`GameUp SDK → Bản test quảng cáo`): build APK chỉ có SDK + `AdsExample` với ID mẫu của Google, IL2CPP + ARM64 như bản phát hành; build xong trả lại nguyên config và setting của project.
- **AppLovin — gửi thẳng event IAP** (`MaxAdsSettings.trackPurchasesToAppLovin`, mặc định tắt): chỉ bật khi MMP chưa gửi purchase cho AppLovin, bật cả hai sẽ đếm đôi. `GameUpAnalytics.LogPurchase` có thêm tham số tuỳ chọn `receipt`.
- **Doanh thu IAP lên Firebase**: `GameUpAnalytics.LogPurchase` gửi thêm `in_app_purchase` với `value` dạng số + `currency`, `quantity`, `product_id`, `transaction_id` (trước chỉ có `af_purchase` toàn chuỗi, Firebase không tính ra doanh thu). Mặc định chỉ iOS (Unity IAP v5 dùng StoreKit 2, Firebase không tự thu); Android để Google tự log qua liên kết Google Play. Đổi ở tab Firebase RC (`logIapRevenueToFirebaseIOS` / `logIapRevenueToFirebaseAndroid`).
- **Log quảng cáo đủ funnel cho mọi mạng, gồm MAX**: `ad_inter_start_load`, `ad_rewarded_start_load` (có hằng nhưng chưa từng gửi), bộ `ad_app_open_start_load / complete_load / load_fail`, `ads_show_success` cho interstitial / rewarded / native fullscreen, `ads_show_fail` cho native fullscreen, và tham số `mediation` (`admob` / `max` / `levelplay`) ở event load, `ads_available`, `ads_show_success`, `ads_show_fail`.
- Tab MAX / AdMob: công tắc App Open lúc cold start và hướng dẫn gọi `ShowAppOpenAds` ngay dưới App Open Configuration.
- **Kiểm tra dự án** (`GameUpProjectHealthCheck`) ở `GameUp SDK → Setup` và trước mỗi build (chỉ cảnh báo): SDK prefab không ở scene đầu / có nhiều bản, thiếu hoặc nhầm `google-services.json` / `GoogleService-Info.plist`, AdMob App ID trống hay dán nhầm ad unit, còn ID test, thiếu App Key LevelPlay / API Key AppMetrica, thiếu Gradle template, `.aar` cũ, Advertisement Legacy trùng Unity Ads — cùng các cảnh báo MMP và MAX đã có.
- `GameUpSdkConfig.isAdmobLinkedToFirebase` (tab Firebase RC): bật khi AdMob đã liên kết Firebase để SDK ngừng log tay `ad_impression` của AdMob, tránh đếm đôi với event Google tự log. Mặc định tắt = giữ hành vi cũ.
- **AppLovin MAX — tab `MAX Mediation`** trong `GameUp SDK → Setup Dependencies`: cài / đồng bộ / gỡ bộ adapter mặc định (AdMob, BIGO Ads, InMobi, Liftoff Monetize, Meta, Mintegral, Moloco, Pangle, Unity Ads) qua UPM registry của AppLovin. Tự chọn bản khớp native SDK mà AdMob đang ghim (Google, Liftoff, Unity Ads…) và bỏ các bản iOS không còn CocoaPods khi plugin MAX < 9. Có nút cập nhật plugin và nhắc ở tab Dependencies khi thiếu adapter.
- **AppLovin MAX — kiểm tra lúc build** (`GameUpMaxBuildCheck`, chỉ cảnh báo): thiếu SDK Key / ad unit / adapter mặc định, có adapter Google mà thiếu AdMob App ID, Mediation Debugger hoặc verbose log còn bật ở release, consent flow của MAX chạy chồng với UMP.
- `MaxAdsSettings`: `testDevices`, `verboseLogging`, `preloadStaggerSeconds`, `bannerBackgroundColor`. SDK Key và AdMob App ID tự chép sang `AppLovinSettings` khi Save và trước khi build.
- MAX hỗ trợ MREC: `BannerSize.MediumRectangle` dùng API MREC (trước đây tạo nhầm banner thường).
- **AdsExample làm lại UI test**: bảng thu gọn / nửa / toàn màn hình, từng mục gập mở, co giãn theo màn hình + safe area, trạng thái ad theo từng mediation, đổi mediation ưu tiên, nhật ký và danh sách mạng đã phục vụ impression. `AdImpressionData.DebugAdSource` (chỉ có khi bật `AdsEvent.CaptureAdSource`) cho biết ad source thật trong AdMob mediation; không gửi lên analytics / MMP.

### Changed

- **Google Mobile Ads 10.7.0 → 11.5.0** (Android 25.4.0, iOS 13.9, UMP 4.0.0 / 3.1.0). Chưa lên 11.6+ vì bản đó tự thêm một External Dependency Manager thứ hai vào project, và adapter đi kèm 11.7.0 đã bỏ CocoaPods nên iOS sẽ mất mạng quảng cáo.
- **`ad_impression` trên Firebase: `ad_format` giờ là định dạng thật** (`banner`, `mrec`, `interstitial`, `rewarded`, `app_open`, `native`); trước đây trường này chứa tên placement. Placement chuyển sang tham số riêng `placement`. AppsFlyer `ad_type` và AppMetrica cũng dùng tên chuẩn hoá, không còn hậu tố tầng (`Interstitial_High`). Báo cáo / audience đang lọc theo giá trị cũ cần sửa lại.
- LevelPlay: placement của ad revenue là tham số `ShowAd` thay cho tên line item trên dashboard.
- AppsFlyer do SDK tự tạo: gửi chuỗi TCF (DMA) và trên iOS chờ user trả lời ATT tối đa 60 giây trước khi gửi install đầu tiên. Project còn AppsFlyerObject riêng trong scene không đổi.
- **AppLovin MAX: installer cài plugin 8.7.1** (native 13.7.1), trước là 8.6.3. Chưa lên 9.x vì bản đó bỏ CocoaPods, không dùng chung được với Google Mobile Ads / LevelPlay trên iOS.
- **MAX: không gọi `SetHasUserConsent` khi project có AdMob (UMP)** — MAX và adapter đọc chuỗi TCF. Cờ cũ gộp cả ATT nên báo "đã đồng ý" cho user EEA từ chối cá nhân hoá.
- MAX: placement của ad revenue là `where` của game thay cho `NetworkPlacement` (ID nội bộ của ad network). Báo cáo theo placement sẽ đổi tên từ bản này.
- MAX: banner có nền đen mặc định theo yêu cầu của SDK; alpha = 0 để tắt.

### Fixed

- **Native ad không còn ép bấm nhầm mặc định**: `nativeCtaClickRate` và `native_cta_click_rate` mặc định 0 (trước 30%; code native Android/iOS là 100% cho tới khi nhận config). Project cũ đã lưu giá trị trong asset và key trên Firebase console phải tự đưa về 0; Setup báo lỗi khi giá trị lớn hơn 0.
- Bản test quảng cáo không còn để lại App ID mẫu của Google trong `GoogleMobileAdsPlugin.androidlib/AndroidManifest.xml`, build id Crashlytics và các file `mainTemplate.gradle.backupN`; thư mục `TestBuild` tự bỏ qua khỏi git. Build được cả khi đang mở scene Untitled.
- MAX: SDK key trống/sai không còn bị log là "Initialized" — báo lỗi rõ khi server AppLovin chưa trả cấu hình.
- **Build Android / iOS hỏng khi project có cả GameAnalytics và MAX** (`CS0246: MaxSdkBase`): `GameAnalyticsSDK.asmdef` do installer sinh ra thiếu tham chiếu MAX / LevelPlay. Asmdef cũ được tự nâng cấp khi mở project.
- **Build Android hỏng trên Unity 6.3 khi có AppsFlyer** (`Namespace 'com.appsflyer' is used in multiple modules`): SDK tự thêm `android.uniquePackageNames=false` vào Gradle project lúc build.
- Kiểm tra dự án báo lỗi khi `AndroidManifest.xml` có `android:debuggable="true"` (Adjust tự tạo file này từ bản mẫu của họ khi project chưa có).
- **Firebase init lỗi (thiếu / sai `google-services.json`) làm mất quảng cáo cả phiên**: event `start_load` ném lỗi trước khi request được gửi và cờ đang-load bị kẹt. Nay Firebase hỏng chỉ mất log Firebase; lỗi trong listener không còn chặn load / show.
- AdMob: một adapter treo làm mọi quảng cáo AdMob phải đợi tới 30 giây; nay tối đa 10 giây. Gọi init lại khi đang init không còn tạo hai bộ format.
- **AdMob: doanh thu ghi sai placement.** Ad preload bằng `default` rồi hiện ở `end_level` vẫn bị ghi là `default` trong `ad_impression` / MMP; nay ghi theo nơi hiển thị, giống MAX và LevelPlay.
- Tự đồng bộ define ngừng chạy sau lần compile đầu tiên cho tới khi mở lại Unity.
- **`video_ads_available` và `video_ads_started` chưa từng được gửi** (Firebase + AppMetrica): không nơi nào mở phiên show nên cả hai luôn bị bỏ, chỉ có `video_ads_watch`. Tham số `connection` giờ là trạng thái mạng thật thay vì luôn `true`.
- `LogPurchase`: một SDK ném lỗi không còn làm các SDK sau mất log IAP; mã tiền tệ luôn viết hoa; giá không phải số thì có cảnh báo.
- **iOS: doanh thu native banner / native fullscreen thấp hơn thực tế 1.000.000 lần.** `GADAdValue.value` đã là đơn vị tiền tệ nhưng bị quy đổi như micros. Sau khi cập nhật, doanh thu native iOS trên dashboard sẽ tăng vọt — đó là số đúng.
- **Native (Android + iOS): mất mã tiền tệ**, tài khoản AdMob không dùng USD bị ghi nhầm thành USD.
- **AppMetrica đếm đôi doanh thu MAX / LevelPlay**: plugin AppMetrica tự thu, SDK lại gửi tay lần nữa. Nay bỏ phần gửi tay khi module tự thu đang bật.
- Impression và event phát sinh trước khi Firebase init xong bị bỏ im lặng; nay giữ lại (tối đa 500) và gửi khi init xong.
- LevelPlay: gọi init lại khi đang init làm nhân đôi ad revenue; ILRD đăng ký trước init đúng yêu cầu SDK; init lỗi (mở app lúc mất mạng) tự thử lại 5 lần thay vì bỏ cả phiên.
- Một SDK analytics hoặc listener của game ném lỗi không còn làm các nơi nhận còn lại mất impression. Revenue -1 / NaN bị chặn cho mọi mediation.
- **AdMob `ShowNativeAd` không bao giờ gọi `onSuccess`** — nay gọi khi ad đóng, giống interstitial. Gọi show lúc đang có native full-screen hiển thị thì nhận `onFail` (trước đây không callback nào chạy). iOS: `HideNativeAd` nay báo đóng ad về Unity như Android, và show chồng bị chặn.
- **MAX init hai lần** khi `RetryInitializeAfterConsent` chạy lúc MAX đang init → hai bộ format, revenue gửi đôi. Handler nay được gỡ khi destroy.
- **MAX revenue -1** (không xác định) không còn bị gửi lên analytics / MMP.
- MAX: event chạy trên main thread; mỗi format đăng ký event một lần thay vì thêm closure mỗi lần load/show; ad kế tiếp được load trước khi gọi callback của game; format được nạp giãn cách sau init, App Open trước.
- MAX banner: chỉ Create một lần, tắt auto-refresh khi ẩn, `ShowBanner` rồi `HideBanner` trong cùng frame không còn để banner hiện.
- **Mọi mạng — banner chồng nhau sau fullscreen ad** khi chạy từ hai mediation: chỉ khôi phục banner của mạng đang hiện.
- **Mọi mạng — banner không hiện khi nhiều placement dùng chung ad unit** (vd tắt Multi IDs, preload báo `default` còn game gọi `ShowBanner("main")`).
- **Crash NPE native full-screen (Android)** — `UnityNativeFullScreen.java` `renderFullScreenAd` gọi `NativeAd.getHeadline()` trên null khi `showAd` bị gọi 2 lần liền: bước kiểm tra chạy ở thread Unity còn `remove` chạy ở UI thread. Giờ kiểm tra + lấy ad cùng trên UI thread, map đổi sang `ConcurrentHashMap`, bỏ qua khi đang có ad hiển thị hoặc activity đã destroy, render lỗi thì log + đóng (luôn bắn `onAdClosed`, không crash game). `hideAd` luôn reset view kể cả khi render dở. `FullScreenNativeAdManager` (Android) chặn gọi show chồng trước khi xuống Java. `NativeBannerManager.java` bọc render trong try/catch, bỏ qua khi activity finishing/destroyed, headline null không còn NPE.
- **2.1.4 — Rewarded: lỗi lúc đóng ad không còn nuốt mất thưởng.** `NotifyAdClosed` (mọi mạng) và việc giải phóng ad AdMob được bọc try/catch riêng, lỗi được log qua `Debug.LogException` và `onSuccess`/`onFail` vẫn chạy. Đóng ad mà chưa có thưởng thì chờ 1,5 giây (trước là 2 giây) rồi mới `onFail`; AdMob rewarded chỉ `Destroy()` sau khi đã chốt kết quả để không cắt mất reward tới muộn từ adapter mediation.
- **2.1.2 — AdMob mediation adapter cài đúng bản tương thích Google Mobile Ads.** Trước đây URL adapter hard-code version cũ, và cả 16 bản đó đều yêu cầu GMA ≥ 11.0.0 trong khi installer cài GMA 10.7.0 → lỗi ở một số project. Nay `Setup Dependencies` tra metadata adapter trên OpenUPM (`com.google.ads.mobile.mediation.*`, kèm GMA tối thiểu từng bản), chọn **bản mới nhất tương thích GMA đang cài** (chưa cài GMA thì theo bản installer sẽ cài), zip vẫn tải từ `dl.google.com`; đổi GMA thì tự tra lại. Không có mạng → dùng bản dự phòng đã hạ về mức tương thích GMA 10.7.0. Sau khi import, installer ghi `GameUpAdapterVersion.txt` trong thư mục adapter để biết bản đã cài; tab AdMob Mediation hiện "Đã cài / Bản sẽ cài", cảnh báo khi bản mới nhất cần GMA cao hơn, có nút cập nhật từng adapter, **Cập nhật N adapter** và **Kiểm tra bản mới nhất**. Adapter cài trước bản này hiện "không rõ version" — bấm cài lại để đồng bộ. Cập nhật / cài lại adapter giờ **xoá thư mục adapter cũ rồi mới import** (chỉ xoá sau khi tải + giải nén thành công): Google đã đổi tên file trong các bản adapter mới (`GoogleMobileAds.Mediation.X.Api.asmdef` → `Api.asmdef`, `XMediationDependencies.xml` → `Dependencies.xml`) với cùng GUID, import đè khiến Unity giữ file cũ và cấp GUID mới cho file mới → lỗi "Assembly with name ... already exists" và hai file Dependencies.xml khác version cho EDM.

### Migration

Các bước nâng cấp dự án cũ nằm trong README. `FullScreenNativeAdManager.OnAdPaidEvent` có thêm tham số thứ tư là mã tiền tệ; game không tự nghe event này thì không phải sửa code.

## [2.1.0] — 2026-10-06

### Summary

Đồng bộ toàn bộ logic SDK từ `gameup-unity-template` (bản 1.3.0 → 2.1.0 của template) sang repo này. **Giữ nguyên** namespace (`GameUpSDK`, `GameUpSDK.Ads`, `GameUpSDK.Editor(.Setup)`, `GameUpSDK.Installer`), tên class / hàm public, tên asmdef (`GameUpSDK.Runtime` / `GameUpSDK.Editor` / `GameUpSDK.Installer`), menu `GameUp SDK/…` và GUID `.meta`. SDK **không** phụ thuộc GameUp Core: `GULogger` → `Debug.Log*`, `MonoSingleton` → `MonoSingletonSdk`.

### Added

- **Cấu hình bằng ScriptableObject** thay cho prefab: `GameUpAdsConfig` (AdMob / MAX / LevelPlay, `mediationPriority`, `nativeCtaClickRate`, `appOpenOnColdStart`) và `GameUpSdkConfig` (AppsFlyer, Adjust, AppMetrica, Remote Config defaults) tại `Assets/SDK/Resources/GameUpSDK/`. `configOverride` trên các network / `AppsFlyerUtils` / `AppMetricaActivator` / `FirebaseRemoteConfigUtils`. Menu migrate dữ liệu cũ: **GameUp SDK → Migrate Ads Config / Migrate SDK Config (Prefab → ScriptableObject)**.
- **Adjust làm MMP thay thế AppsFlyer** (`AdjustAnalyticsUtils`, `MmpProvider`, define `GAMEUP_MMP_APPSFLYER` / `GAMEUP_MMP_ADJUST`, `ADJUST_DEPENDENCIES_INSTALLED`), tab Adjust trong Setup, `GameUpMmpBuildCheck` cảnh báo cấu hình MMP lúc build.
- **Native Overlay** (`AdmobNativeOverlayAd`, `INativeOverlayAd`, `AdsManager.NativeOverlay`).
- `MediationPriority` — waterfall tự khớp với SDK đang cài; tab **Cài đặt chung & Thứ tự ưu tiên**.
- `PrivacyResult` (`CanRequestAds` / `TrackingAllowed`), `PrivacyManager.ShowPrivacyOptionsForm`, `AdsManager.RetryInitializeAfterConsent`.
- `AdsManager.SetRemoveAds(removeInterstitial, removeAllAds)` — thay cho `RemoveAdsSetting` của template (vốn phụ thuộc GameUp Core). `RemoveAdCondition` vẫn dùng như cũ.
- `AdImpressionData.Mediation` / `Currency`; `GameUpConfigValidator`, `AdPlacementGenerator`, `GameUpGitignoreSync`, custom Inspector cho 2 asset config.

### Changed

- Setup Dependencies: chọn tổ hợp AdMob / MAX / LevelPlay + MMP thay cho một "Primary Mediation" (define `GAMEUP_PRIMARY_MEDIATION_*` giữ lại dạng `[Obsolete]`).
- `PrivacyManager.BeginPrivacyFlow` nhận `Action<PrivacyResult>`; overload cũ `Action<bool>` vẫn giữ (nhận `TrackingAllowed`). `ConsentGranted` đánh dấu `[Obsolete]`.
- `MainThreadDispatcher` có runner riêng (không còn phụ thuộc `AdsManager.Update`); `TimerHelper` dùng thời gian thực.
- `SDK.prefab` không còn nhúng `AppsFlyerObject` — `AppsFlyerUtils` tự tạo khi cần.
- Yêu cầu Unity 6 (`"unity": "6000.0"`), `com.unity.services.core` 1.18.0.

### Fixed

- Banner tự hiện lại sau `HideBanner` khi auto-refresh; banner đè fullscreen ad.
- Ad revenue: MAX Banner/App Open, collapsible native banner Android (`setOnPaidEventListener`), đúng mediation & currency cho Firebase / AppsFlyer / Adjust / AppMetrica.
- Callback AdMob / UMP marshal về main thread (bỏ `RaiseAdEventsOnUnityMainThread`).
- **Gỡ package chạy 2 pha: gỡ define → đợi compile → mới xóa file.** Trước đây gỡ lẻ / gỡ toàn bộ clear define và xóa asset trong cùng một lần chạy, nên Unity có thể compile `GameUpSDK.Runtime` với define cũ trong khi SDK đang bị xóa dở. Nay pha 2 (xóa file, gộp trong `StartAssetEditing`) chỉ chạy sau `compilationFinished` / domain reload; danh sách path lưu trong `SessionState` nên vẫn chạy khi cửa sổ installer đã đóng; guard chặn auto-sync define được giữ suốt hai pha.
- Installer: gỡ dependencies không sót define, không xóa `Assets/Plugins/Android`, "Cài tất cả" chạy tiếp sau domain reload, lỗi cài không bị nuốt.

### Migration

Mở **GameUp SDK → Setup** → **Migrate dữ liệu từ Prefab → ScriptableObject** → **Save Configuration**. Field cũ trong prefab được giữ (ẩn) để migrate.

## [1.1.3] — 2026-04-02

### Summary

- **GameAnalytics**: luồng cài đặt, asmdef runtime (`Ensure GameAnalytics runtime asmdef`), define `GAMEANALYTICS_DEPENDENCIES_INSTALLED`, Setup / scene SDK và analytics level–wave được coi là **hoàn thiện** cho consumer.
- **Facebook SDK**: tích hợp trong installer & Setup, define `FACEBOOK_DEPENDENCIES_INSTALLED`, bootstrap/analytics phía GameUp — **hoàn thiện** cùng bản này.

### Changed

- `package.json`: phiên bản **1.1.3**; mô tả & keywords cập nhật (Facebook).

## [1.1.1] — 2026-04-01

### Changed

- **GameAnalytics**: `GameUpAnalytics` gửi **progression events** (Start / Complete / Fail) theo [GA Unity — Progression](https://docs.gameanalytics.com/event-tracking-and-integrations/sdks-and-collection-api/game-engine-sdks/unity/event-tracking); hierarchy cố định `main` → số level → wave (`w{n}`).
- **`GameAnalyticsUtils`**: gọi trực tiếp API `GameAnalyticsSDK`; thêm assembly definition `GameAnalyticsSDK` (`Assets/GameAnalytics/Plugins`) và reference từ `GameUpSDK.Runtime` (không dùng reflection).
- `package.json`: phiên bản **1.1.1** (consumer cập nhật qua Package Manager / Git).

## [1.1.0] — 2026-04-01

### Added

- Tích hợp **GameAnalytics** (tùy chọn): cài qua **GameUp SDK → Setup Dependencies**, define `GAMEANALYTICS_DEPENDENCIES_INSTALLED`, mirror tiến trình **level / wave** qua design events (`gameup:`) trong `GameUpAnalytics`.
- `GameAnalyticsUtils` — gọi GameAnalytics (assembly `GameAnalyticsSDK`); khi chưa bật define GA thì no-op.
- Phát hiện GameAnalytics khi dùng **.unitypackage** cổ điển (type trong `Assembly-CSharp`), không chỉ assembly `GameAnalyticsSDK` (UPM).

### Changed

- `GameUpDependenciesWindow`: thêm package GameAnalytics (hosted `GA_SDK_UNITY.unitypackage`), đưa vào batch cài theo Primary Mediation; `IsGameAnalyticsSdkPresent()` cho define & UI.
- `GameUpDefineSymbolsAutoSync`: đồng bộ `GAMEANALYTICS_DEPENDENCIES_INSTALLED`.
- `GUDefinetion`: `GameAnalyticsDepsInstalled`.

### Fixed

- Trạng thái “chưa cài” GameAnalytics dù đã import `Assets/GameAnalytics` (sai tên assembly so với UPM).

## [1.0.1] — trước đó

- Bản ổn định trước GameAnalytics / cập nhật installer trên.

## [1.0.0]

- Phát hành ban đầu GameUp SDK (Ads + Firebase/AppsFlyer, Setup Dependencies).

[1.1.3]: https://github.com/DuyOhze119/sdk-gameup/compare/v1.1.2...v1.1.3
[1.1.1]: https://github.com/DuyOhze119/sdk-gameup/compare/v1.1.0...v1.1.1
[1.1.0]: https://github.com/DuyOhze119/sdk-gameup/compare/v1.0.1...v1.1.0
[1.0.1]: https://github.com/DuyOhze119/sdk-gameup/compare/v1.0.0...v1.0.1
[1.0.0]: https://github.com/DuyOhze119/sdk-gameup/releases/tag/v1.0.0
