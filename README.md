# GameUp SDK

SDK tích hợp Quảng cáo (Ads) và Analytics cho game Unity, hỗ trợ:

- **Ads**: AdMob, AppLovin MAX, IronSource/LevelPlay — dùng riêng hoặc chạy song song (Banner, Interstitial, Rewarded Video, App Open) với hỗ trợ **Multi IDs theo placement (`where`)**
- **Analytics**: Firebase Analytics + MMP (AppsFlyer hoặc Adjust); tùy chọn **GameAnalytics** (progression level/wave, design events) và **Facebook SDK** (bootstrap + purchase event) qua installer
- **Remote Config**: Firebase Remote Config với auto-sync

**Unity**: 6000.0+  |  **Package**: `com.ohze.gameup.sdk`

## Cập nhật gần đây (v2.2.1)

- AppLovin MAX chạy song song AdMob, cài một nút kèm 9 adapter mặc định: AdMob, BIGO Ads, InMobi, Liftoff Monetize, Meta, Mintegral, Moloco, Pangle, Unity Ads.
- Cập nhật Google Mobile Ads, plugin MAX và adapter bằng một nút; build APK test với ID mẫu của Google.
- Sửa doanh thu native iOS bị ghi thấp hơn thực tế 1.000.000 lần, crash native full-screen Android, mất thưởng rewarded, banner chồng nhau khi chạy nhiều mediation.

Chi tiết: [CHANGELOG](Assets/GameUpSDK/CHANGELOG.md).

## Nâng cấp dự án cũ lên 2.2.1

Namespace, tên asmdef, menu và đường dẫn `Assets/SDK` không đổi, nên code game gọi `AdsManager` / `GameUpAnalytics` giữ nguyên. Google Mobile Ads 10.7 / 11.0 và MAX 8.6 đang cài vẫn compile được; có thể nâng SDK trước, nâng SDK bên thứ ba sau.

1. Commit project.
2. **Package Manager** → GameUp SDK → **Update**, đợi compile xong.
3. Đang từ bản trước 2.1.0: **GameUp SDK → Setup** → **Migrate dữ liệu từ Prefab → ScriptableObject**.
4. **GameUp SDK → Setup** → tab **Cài đặt chung & Thứ tự ưu tiên**: đưa **Native CTA Click Rate** về **0** (game cũ thường đang lưu 30), rồi **Lưu cấu hình**. Trên Firebase console, đưa `native_cta_click_rate` về 0.
5. **GameUp SDK → Update Ad SDKs (AdMob + MAX + adapters)** để nâng SDK quảng cáo.
6. Cần MAX: **GameUp SDK → Cài AppLovin MAX + adapter mặc định**, rồi điền SDK Key và ad unit ở **Setup → MAX Mediation**. MAX vừa cài nằm cuối thứ tự ưu tiên.
7. Test trên máy thật trước khi phát hành.

**Số liệu sẽ đổi sau khi cập nhật:**

- Firebase `ad_impression`: `ad_format` là định dạng thật (`banner`, `interstitial`…), placement chuyển sang tham số `placement`. Báo cáo / audience lọc theo giá trị cũ cần sửa.
- Doanh thu native iOS tăng vọt vì trước đây bị ghi thiếu.

**Code cần sửa** chỉ khi game tự nghe `FullScreenNativeAdManager.OnAdPaidEvent`: event có thêm tham số thứ tư là mã tiền tệ.

---

## Mục lục

1. [Cài đặt](#1-cài-đặt)
2. [Cài đặt Dependencies](#2-cài-đặt-dependencies)
3. [Cấu hình qua Setup Window](#3-cấu-hình-qua-setup-window)
4. [Thêm SDK vào Scene](#4-thêm-sdk-vào-scene)
5. [Hoàn tất & kiểm tra trước khi dùng API](#5-hoàn-tất--kiểm-tra-trước-khi-dùng-api)
6. [AdsManager – Quảng cáo](#6-adsmanager--quảng-cáo)
7. [GameUpAnalytics – Analytics](#7-gameupanalytics--analytics)
8. [FirebaseRemoteConfigUtils – Remote Config](#8-firebaseremoteconfigutils--remote-config)
9. [Remote Config Keys Reference](#9-remote-config-keys-reference)

---

## Luồng cài đặt GameUp SDK (thứ tự khuyến nghị)

Làm lần lượt; **chỉ sang bước sau khi bước trước compile sạch** (Console không lỗi liên quan GameUp / GameAnalytics).

| Bước | Việc cần làm |
|------|----------------|
| **1** | [Cài package GameUp SDK](#1-cài-đặt) (UPM hoặc copy `Assets/GameUpSDK`). |
| **2** | Mở **GameUp SDK → Setup Dependencies**, cài **packages bắt buộc** (LevelPlay, Firebase, …) và các mục **tùy chọn** bạn cần (ví dụ **GameAnalytics**). |
| **3** | **Nếu bạn cài GameAnalytics** (thường là file `.unitypackage`): ngay sau khi import, nếu project báo lỗi compile thiếu assembly **`GameAnalyticsSDK`**, chạy menu **GameUp SDK → Ensure GameAnalytics runtime asmdef** để tạo `Assets/GameAnalytics/Plugins/GameAnalyticsSDK.asmdef`, đợi Unity **recompile** xong. Có thể thêm **GameUp SDK → Sync Define Symbols** nếu define chưa khớp. **Chỉ sau bước này** (và khi không còn lỗi) mới chuyển sang cấu hình Setup. |
| **4** | Khi cửa sổ Dependencies hiện nút **→ Mở cấu hình SDK** (điều kiện analytics + mediation đã đủ), mở **GameUp SDK → Setup**, điền key/tab cần thiết, bấm **Save Configuration**. |
| **5** | Trong Setup, bấm **Tạo SDK trong Scene hiện tại** (scene load đầu tiên). Xem [Hoàn tất & kiểm tra](#5-hoàn-tất--kiểm-tra-trước-khi-dùng-api) để biết khi nào coi là xong và cách kiểm tra **GameAnalytics** trên scene. |
| **6** | Sau đó dùng các API: [AdsManager](#6-adsmanager--quảng-cáo), [GameUpAnalytics](#7-gameupanalytics--analytics), [FirebaseRemoteConfigUtils](#8-firebaseremoteconfigutils--remote-config), [bảng key Remote Config](#9-remote-config-keys-reference). |

> **Tóm lại**: Dependencies (và **asmdef GameAnalytics** nếu dùng GA) → **Setup** → **SDK trong scene** → kiểm tra → tài liệu API.

---

## 1. Cài đặt

### Cài qua UPM (khuyến nghị)

Mở **Package Manager** → **Add package from git URL**:

```
https://github.com/DuyOhze119/sdk-gameup.git?path=Assets/GameUpSDK#main
```

Sau khi import xong, Unity sẽ tự động mở cửa sổ **"GameUp SDK — Setup Dependencies"** để hướng dẫn cài các package phụ thuộc → xem [Bước 2](#2-cài-đặt-dependencies).

### Cài thủ công

Copy thư mục `Assets/GameUpSDK` vào project, sau đó mở thủ công: **GameUp SDK → Setup Dependencies**.

---

## 2. Cài đặt Dependencies

Mở **GameUp SDK → Setup Dependencies** trên thanh menu (hoặc để cửa sổ tự động mở khi cài lần đầu). Logic installer và đồng bộ define nằm trong `Assets/GameUpSDK/Editor/Installer` (ví dụ `GameUpDependenciesWindow`, `GameUpDefineSymbolsAutoSync`).

### GameAnalytics — tránh lỗi compile trước khi vào Setup

`GameUpSDK.Runtime` tham chiếu assembly tên **`GameAnalyticsSDK`**. Bản GameAnalytics cài bằng **`.unitypackage`** cổ điển thường **không** kèm `GameAnalyticsSDK.asmdef`, khiến Unity không tạo assembly đúng tên → **lỗi compile**.

**Sau khi import GameAnalytics từ cửa sổ Dependencies (hoặc tay), luôn làm như sau trước khi mở GameUp SDK → Setup:**

1. Đợi Unity import xong, xem **Console**.
2. Nếu có lỗi thiếu `GameAnalyticsSDK` / không resolve reference: menu **GameUp SDK → Ensure GameAnalytics runtime asmdef** (tạo `Assets/GameAnalytics/Plugins/GameAnalyticsSDK.asmdef`).
3. Đợi **recompile**; khi cần, **GameUp SDK → Sync Define Symbols**.

Auto-sync sau compile cũng gọi bước tạo asmdef nội bộ, nhưng chạy menu trên **một lần** sau import GA là cách chắc chắn để hết lỗi ngay.

### Packages bắt buộc

| Package | Version | Ghi chú |
|---|---|---|
| IronSource LevelPlay SDK | 9.2.0 | Mediation chính: Banner, Interstitial, Rewarded |
| Firebase SDK (Analytics + Crashlytics + Remote Config) | — | Bao gồm EDM4U |

### Packages tùy chọn

| Package | Version | Ghi chú |
|---|---|---|
| Google Mobile Ads (AdMob) | 11.5.0 | Mạng quảng cáo mặc định |
| AppLovin MAX | 8.7.1 | Chạy riêng hoặc song song AdMob; adapter cài ở tab **MAX Mediation** |
| Adjust SDK | 5.8.0 | MMP thay thế AppsFlyer |
| AppsFlyer Attribution SDK | 6.17.81 | Attribution & MMP |
| GameAnalytics SDK | 7.10.6 (unitypackage) | Tùy chọn — progression / funnels; cài qua installer hoặc [tài liệu GA Unity](https://docs.gameanalytics.com/event-tracking-and-integrations/sdks-and-collection-api/game-engine-sdks/unity/) |
| Facebook Unity SDK | 18.0.0 (unitypackage) | Tùy chọn — bootstrap Facebook runtime + mirror purchase event trên Android/iOS |

### GameAnalytics — Installer (tùy chọn)

- **Cài package**: trong **GameUp SDK → Setup Dependencies**, GameAnalytics nằm nhóm **TÙY CHỌN**. Nút **⬇ Cài dependency theo Primary Mediation** sẽ cố gắng cài cả GameAnalytics cùng Firebase, AppsFlyer và bộ mediation đã chọn (nếu chưa có). Mỗi package có file `.unitypackage` trong `Packages~/` của SDK hoặc **Hosted URL** tải về (GameAnalytics: `GA_SDK_UNITY.unitypackage` từ CDN GameAnalytics, bản tương ứng **7.10.6**).
- **Phát hiện đã cài**: coi là đã có SDK khi load được assembly **`GameAnalyticsSDK`** *hoặc* type **`GameAnalyticsSDK.GameAnalytics`** trong bất kỳ assembly nào (hỗ trợ bản import `.unitypackage` cổ điển đặt script trong `Assembly-CSharp`).
- **Define `GAMEANALYTICS_DEPENDENCIES_INSTALLED`**: được **bật/tắt tự động** theo trạng thái trên (Android / iOS / Standalone). Khi **bật**, `GameUpAnalytics` mới gửi dữ liệu lên GameAnalytics (progression + design event tiền tố `gameup:`); khi tắt, lớp wrapper GA là no-op.
- **Assembly definition**: xem mục [GameAnalytics — tránh lỗi compile](#gameanalytics--tránh-lỗi-compile-trước-khi-vào-setup) ở trên; menu **GameUp SDK → Ensure GameAnalytics runtime asmdef** tạo `Assets/GameAnalytics/Plugins/GameAnalyticsSDK.asmdef` khi thiếu (auto-sync cũng thử khi compile).
- **Cấu hình key & scene**: tạo **GameObject GameAnalytics** (prefab/SDK) và điền Game Key / Secret Key — có thể dùng **Window → GameAnalytics** hoặc tab **Game Analytics** trong **GameUp SDK → Setup** (asset `Assets/Resources/GameAnalytics/Settings.asset`).

Đồng bộ define thủ công bất cứ lúc nào: **GameUp SDK → Sync Define Symbols**.

### Cách cài trong cửa sổ Setup Dependencies

- Chọn **Primary Mediation** (LevelPlay hoặc AdMob), rồi dùng **⬇ Cài dependency theo Primary Mediation** để tải/import gói còn thiếu (Firebase, AppsFlyer, GameAnalytics, Google Mobile Ads hoặc LevelPlay, v.v. — từng mục đã có thì bỏ qua). Gói có file trong `Packages~/` của SDK sẽ import ngay; gói chỉ có URL sẽ được tải rồi import.
- Nhấn **↻ Làm mới trạng thái** sau khi import tay từ trang nhà cung cấp.
- **Scripting Define Symbols** (gồm `GAMEANALYTICS_DEPENDENCIES_INSTALLED`, `GAMEUP_SDK_DEPS_READY`, …) được cập nhật khi mở cửa sổ / sau compile — hoặc chạy **GameUp SDK → Sync Define Symbols**.
- Khi điều kiện bật SDK thỏa (ít nhất một analytics + một mediation), nút **→ Mở cấu hình SDK** xuất hiện → nhấn để sang **GameUp SDK → Setup**. **Không bỏ qua bước asmdef GameAnalytics** (nếu dùng GA) — nếu vẫn lỗi compile, Setup/editor có thể không hoạt động đúng.

> **Quan trọng**: `GAMEUP_SDK_DEPS_READY` được installer đặt khi có **ít nhất một** analytics (Firebase, AppsFlyer hoặc GameAnalytics) **và** có mediation (AdMob hoặc LevelPlay). Đây là cờ backward-compat “SDK enabled”; logic no-op cụ thể của từng tính năng có thể dùng thêm define từng nhà cung cấp (ví dụ `GAMEANALYTICS_DEPENDENCIES_INSTALLED` cho GameAnalytics).

### Menu items liên quan

| Menu | Chức năng |
|---|---|
| **GameUp SDK → Setup Dependencies** | Mở cửa sổ cài đặt package phụ thuộc |
| **GameUp SDK → Setup** | Mở cửa sổ cấu hình keys |
| **GameUp SDK → Cài AppLovin MAX + adapter mặc định** | Cài plugin MAX và 9 adapter mặc định |
| **GameUp SDK → Update Ad SDKs (AdMob + MAX + adapters)** | Nâng SDK quảng cáo lên bản mới nhất dùng chung được với nhau |
| **GameUp SDK → Bản test quảng cáo** | Build APK test với ID mẫu của Google |
| **GameUp SDK → Reset Setup Status** | Reset trạng thái để mở lại installer vào lần load tiếp theo |
| **GameUp SDK → Ensure GameAnalytics runtime asmdef** | Tạo `GameAnalyticsSDK.asmdef` khi GA import thiếu asmdef (bản `.unitypackage` cũ) |
| **GameUp SDK → Sync Define Symbols** | Đồng bộ mọi define dependency (Firebase, AppsFlyer, GameAnalytics, mediation, `GAMEUP_SDK_DEPS_READY`) theo package thực tế |

---

## 3. Cấu hình qua Setup Window

Mở **GameUp SDK → Setup** để cấu hình toàn bộ SDK trong một cửa sổ duy nhất. Window gồm các tab: AppsFlyer, IronSource Mediation, AdMob, Game Analytics, Firebase Remote Config.

### Tab: AppsFlyer

| Trường | Mô tả |
|---|---|
| Dev Key | AppsFlyer Dev Key (lấy từ AppsFlyer dashboard) |
| App ID (iOS) | App ID trên App Store |
| SDK Key | Key dùng trong `AppsFlyerUtils` (thường giống Dev Key) |
| Dev Mode | Bật log chi tiết khi test – **tắt khi release** |

### Tab: IronSource Mediation

| Trường | Mô tả |
|---|---|
| App Key (bắt buộc) | App Key từ LevelPlay/IronSource dashboard |
| Use Multi IDs | Bật để dùng nhiều placement theo `where` (`AdType + NameId + Id`) |
| Ad Unit ID list (Multi) | Mỗi dòng: `IntId` (tăng tự động), `AdType`, `NameId` (= `where`), `Id` (= placement id LevelPlay) |
| Banner / Interstitial / Rewarded ID | Ad Unit ID (để trống = dùng `DefaultBanner`, `DefaultInterstitial`, `DefaultRewardedVideo`) |
| Android/iOS App Key | App Key điền vào `LevelPlayMediationSettings` |

### Tab: AdMob

AdMob có thể chạy đủ 4 format (Banner/Interstitial/Rewarded/App Open) khi chọn **Primary Mediation = AdMob**.  
Nếu chọn **Primary Mediation = LevelPlay**, thường chỉ dùng AdMob cho App Open (LevelPlay không hỗ trợ App Open).

| Trường | Mô tả |
|---|---|
| Use Multi IDs | Bật để map nhiều ad unit theo `where` |
| Ad Unit ID list (Multi) | Mỗi dòng: `IntId`, `AdType`, `NameId` (= `where`), `Id` (= Ad Unit ID) |
| Banner / Interstitial / Rewarded / App Open ID (single) | ID dự phòng kiểu cũ (legacy/fallback) khi tắt Multi IDs |
| Android/iOS App ID | Google Mobile Ads App ID (điền vào `GoogleMobileAdsSettings`) |

### Tab: Game Analytics

Cấu hình Game Key / Secret Key / Build trên asset `Assets/Resources/GameAnalytics/Settings.asset`. Chỉ hiệu lực khi package GameAnalytics đã được import và class `GameAnalyticsSDK.Setup.Settings` tồn tại.

### Tab: Firebase Remote Config

Giá trị mặc định (fallback khi chưa fetch hoặc Firebase lỗi):

| Key | Mặc định | Mô tả |
|---|---|---|
| `inter_capping_time` | `120` | Thời gian tối thiểu (giây) giữa 2 lần hiện Interstitial |
| `inter_start_level` | `3` | Level bắt đầu cho phép hiện Interstitial |
| `enable_rate_app` | `false` | Bật/tắt popup Rate App |
| `level_start_show_rate_app` | `5` | Level bắt đầu hiện Rate App |
| `no_internet_popup_enable` | `true` | Bật/tắt popup yêu cầu Internet |
| `enable_banner` | `true` | Bật/tắt Banner (ưu tiên cao hơn `showBannerAfterInit`) |

Sau khi chỉnh sửa, bấm **Save Configuration** để lưu vào prefab.

---

## 4. Thêm SDK vào Scene

Sau khi **Save Configuration** trong **GameUp SDK → Setup**, bấm **"Tạo SDK trong Scene hiện tại"**.

SDK được khởi tạo từ prefab `SDK.prefab` (Singleton, `DontDestroyOnLoad`).

> **Lưu ý**: Chỉ cần thêm vào scene **đầu tiên** (Splash/Loading). Không thêm lại ở các scene khác.

---

## 5. Hoàn tất & kiểm tra trước khi dùng API

### Khi nào coi là cài đặt xong

Bạn có thể chuyển sang gọi API (mục 6–9) khi **đồng thời** thỏa:

1. **Console** không còn lỗi compile liên quan GameUp / `GameAnalyticsSDK` / mediation.
2. Trong **Setup Dependencies**, điều kiện analytics + mediation đã đủ (nút **→ Mở cấu hình SDK** đã từng xuất hiện hoặc tương đương — define `GAMEUP_SDK_DEPS_READY` đã được sync).
3. Đã **Save Configuration** trong **GameUp SDK → Setup**.
4. Scene load đầu đã có **một** GameObject SDK (từ **Tạo SDK trong Scene hiện tại** hoặc prefab tương đương).

### Kiểm tra GameAnalytics trên scene (chỉ khi bạn dùng GameAnalytics)

- **Nếu không cài GameAnalytics**: không cần object GameAnalytics trong Hierarchy; `GameUpAnalytics` vẫn log Firebase/AppsFlyer như tài liệu.
- **Nếu đã cài GameAnalytics** (`GAMEANALYTICS_DEPENDENCIES_INSTALLED` bật sau sync): mở **Hierarchy**, chọn root **SDK**, mở rộng cây con:
  - **Có GameAnalytics**: bạn sẽ thấy **một GameObject con** (thường từ prefab `GameAnalytics`) chứa component **`GameAnalytics`** — flow **Tạo SDK trong Scene hiện tại** cố gắng tự thêm prefab này làm con của SDK khi GA đã được phát hiện.
  - **Không thấy** nhưng bạn cần GA: kiểm tra prefab GA tồn tại (mặc định thường `Assets/GameAnalytics/Plugins/Prefabs/GameAnalytics.prefab`), tab **Game Analytics** trong Setup (key/settings), rồi tạo lại SDK trong scene hoặc gắn prefab GameAnalytics thủ công dưới root SDK theo hướng dẫn [GameAnalytics Unity](https://docs.gameanalytics.com/event-tracking-and-integrations/sdks-and-collection-api/game-engine-sdks/unity/).

Sau khi các mục trên ổn, xem tiếp **phân API** bên dưới.

---

## 6. AdsManager – Quảng cáo

`AdsManager` là điểm trung tâm để hiển thị tất cả loại quảng cáo. Dùng **waterfall**: network có độ ưu tiên cao nhất (`OrderExecute` nhỏ nhất) và đang available sẽ được dùng.

### Multi Ads (Use Multi IDs)

SDK hỗ trợ map nhiều ad unit theo placement qua `AdUnitIdEntry`:

- `adType`: loại quảng cáo (`Banner`, `Interstitial`, `RewardedVideo`, `AppOpen`)
- `nameId`: placement key (chính là tham số `where` khi gọi API)
- `id`: ad unit id / placement id của network
- `intId`: id số nguyên để gọi nhanh qua `ShowById(intId, ...)`

Trong Setup Window:

- Bật `Use Multi IDs` tại tab IronSource hoặc AdMob
- Thêm các dòng mapping trong danh sách Multi IDs
- Khi bật Multi IDs, `AdsManager` sẽ chọn quảng cáo theo `where` (hoặc resolve từ `intId`)

### Banner

```csharp
// Hiện Banner
AdsManager.Instance.ShowBanner("main");

// Ẩn Banner
AdsManager.Instance.HideBanner("main");
```

**Kích thước Banner** được chọn qua field `Banner Size` trên component `AdsManager` trong Inspector:

| Giá trị | Kích thước | Ghi chú |
|---|---|---|
| `Banner` | 320 × 50 | Nhỏ, phổ biến nhất |
| `Large` | 320 × 90 | **Mặc định** – fill rate tốt |
| `Adaptive` | Full width × auto | Fill rate cao nhất – **IronSource khuyến nghị** |
| `Medium Rectangle` | 300 × 250 | MREC, thường dùng trong content |
| `Leaderboard` | 728 × 90 | Chỉ phù hợp iPad / tablet |

> Kích thước được áp dụng khi `Initialize()` – **không thay đổi được sau khi init**.  
> Banner luôn hiện ở vị trí **BottomCenter**.  
> Banner chỉ hiện khi `enable_banner = true` trên Firebase Remote Config.  
> `enable_banner` có ưu tiên cao hơn `showBannerAfterInit`: nếu Remote Config = `false` thì Banner không hiện dù Inspector = `true`.

### Collapsible Banner

```csharp
// 1) Request trước để preload (network hỗ trợ)
AdsManager.Instance.RequestCollapsibleBanner(
    where: "main",
    placement: CollapsibleBannerPlacement.Bottom
);

// 2) Show theo where (string placement key)
AdsManager.Instance.ShowCollapsibleBanner(
    where: "main",
    placement: CollapsibleBannerPlacement.Bottom,
    onRqFail: () => { /* fallback UI nếu không có ad khả dụng */ }
);

// 3) Show theo whereId (int -> SDK tự ToString làm placement key)
AdsManager.Instance.ShowCollapsibleBanner(
    whereId: 101,
    placement: CollapsibleBannerPlacement.Bottom,
    onRqFail: () => { /* fallback UI */ }
);

// 4) Flow khuyến nghị: check readiness trước khi show
if (AdsManager.Instance.IsCollapsibleBannerReadyForPlacement("main"))
{
    AdsManager.Instance.ShowCollapsibleBanner("main", CollapsibleBannerPlacement.Bottom);
}
else
{
    AdsManager.Instance.RequestCollapsibleBanner("main", CollapsibleBannerPlacement.Bottom);
    // Có thể đợi callback/timer rồi thử show lại theo flow game của bạn
}
```

> `onRqFail` chạy khi không chọn được network khả dụng cho placement hiện tại.
> Có overload theo `whereId` tương tự Banner thường.

### Interstitial

```csharp
// Hiện Interstitial (chỉ kiểm tra capping time, không kiểm tra level)
AdsManager.Instance.ShowInterstitial(
    where: "level_complete",
    onSuccess: () => { /* tiếp tục flow game */ },
    onFail: () => { /* tiếp tục flow game */ }
);

// Hiện Interstitial với kiểm tra level (khuyến nghị)
int currentLevel = 5;
AdsManager.Instance.ShowInterstitial(
    where: "level_complete",
    currentLevel: currentLevel,
    onSuccess: () => { /* tiếp tục flow game */ },
    onFail: () => { /* tiếp tục flow game */ },
    onRqFail: () => { /* không có ad khả dụng ở bước request/select network */ }
);
```

> SDK tự động kiểm tra `inter_start_level` và `inter_capping_time` qua `AdsRules`.  
> `onSuccess` được gọi khi quảng cáo **đóng lại** bình thường.  
> `onFail` được gọi khi bị block bởi rule, không có quảng cáo, hoặc hiển thị lỗi.  
> Với Multi IDs, `where` cần khớp `NameId` đã cấu hình để có ad đúng placement.  
> **Luôn xử lý cả `onSuccess` và `onFail`** để tiếp tục flow game.

### Rewarded Video

```csharp
// Hiện Rewarded Video (không cần level)
AdsManager.Instance.ShowRewardedVideo(
    where: "revive",
    onSuccess: () => { /* trao thưởng cho người chơi */ },
    onFail: () => { /* không trao thưởng, người chơi bỏ qua */ }
);

// Truyền thêm currentLevel để log analytics đầy đủ hơn
AdsManager.Instance.ShowRewardedVideo(
    where: "revive",
    currentLevel: currentLevel,
    onSuccess: () => { /* trao thưởng */ },
    onFail: () => { /* không trao thưởng */ },
    onRqFail: () => { /* không có ad khả dụng */ }
);
```

> `onSuccess` chỉ được gọi khi người chơi **xem đủ** để nhận reward (sự kiện `OnAdRewarded`).  
> `onFail` được gọi khi không có quảng cáo, lỗi hiển thị, hoặc người chơi **đóng sớm** trước khi nhận reward.  
> Với Multi IDs, `where` cần khớp `NameId` đã cấu hình.

### App Open Ads

```csharp
AdsManager.Instance.ShowAppOpenAds(
    where: "app_foreground",
    onSuccess: () => { /* tiếp tục */ },
    onFail: () => { /* tiếp tục */ },
    onRqFail: () => { /* không có ad khả dụng */ }
);
```

> App Open Ads chỉ khả dụng khi đã cài và cấu hình **AdMob**. IronSource/LevelPlay không hỗ trợ loại quảng cáo này.  
> Ở mode Multi IDs, cần map `AdType = AppOpen` cho `where` tương ứng.

### Tham số `where`

Chuỗi mô tả vị trí/ngữ cảnh hiển thị quảng cáo, dùng để tracking analytics (Firebase + AppsFlyer). Ví dụ: `"main_menu"`, `"level_complete"`, `"revive"`, `"settings"`.

- **Single ID mode**: có thể dùng `where` tự do cho analytics.
- **Multi IDs mode**: `where` phải trùng với `NameId` đã cấu hình trong danh sách Multi IDs để lấy đúng ad unit.

### Gọi quảng cáo bằng `intId` (Multi IDs)

`AdsManager` hỗ trợ API gọi theo id số nguyên, SDK tự resolve loại quảng cáo + `where` theo danh sách Multi IDs:

```csharp
AdsManager.Instance.ShowById(
    intId: 2,            // map trong list Multi IDs
    currentLevel: 10,    // dùng cho Interstitial/Rewarded rules + analytics
    onSuccess: () => { /* success */ },
    onFail: () => { /* fail */ }
);
```

> `ShowById` chỉ hoạt động khi network đang dùng có bật Multi IDs và có dòng `intId` hợp lệ.

### Readiness check theo placement

```csharp
bool canShowBanner = AdsManager.Instance.IsBannerReadyForPlacement("main");
bool canShowInterstitial = AdsManager.Instance.IsInterstitialReadyForPlacement("level_complete");
bool canShowRewarded = AdsManager.Instance.IsRewardedVideoReadyForPlacement("revive");
bool canShowAppOpen = AdsManager.Instance.IsAppOpenReadyForPlacement("app_foreground");
```

> Dùng để quyết định prefetch/fallback UI trước khi gọi hàm `Show*`.

### GDPR / Consent

```csharp
// Thường không cần gọi tay nếu dùng flow mặc định (AdsManager tự chạy PrivacyManager trong Awake).
// Có thể gọi tay khi bạn có flow consent riêng:
AdsManager.Instance.SetAfterCheckGDPR(isConsent: true);
```

---

## 7. GameUpAnalytics – Analytics

`GameUpAnalytics` là static class, log event đến Firebase và/hoặc AppsFlyer. Khi **`GAMEANALYTICS_DEPENDENCIES_INSTALLED`** được bật (sau khi cài GameAnalytics — xem [GameAnalytics — Installer](#gameanalytics--installer-tùy-chọn)), cùng API còn mirror **progression** và **design events** lên GameAnalytics (hierarchy cố định world `main` → số level → segment wave `w{n}`, theo [GA Unity — Progression](https://docs.gameanalytics.com/event-tracking-and-integrations/sdks-and-collection-api/game-engine-sdks/unity/event-tracking)).

### Lifecycle Loading

```csharp
// Gọi khi bắt đầu loading (màn hình splash/loading)
GameUpAnalytics.LogStartLoading();

// Gọi khi loading xong, vào màn hình home
GameUpAnalytics.LogCompleteLoading();
```

### Level Events

```csharp
// Bắt đầu level (level tính từ 1, index = số lần bắt đầu level này)
GameUpAnalytics.LogLevelStart(level: 1, index: 1);

// Thua level (index = số lần thua ở level này, timeSeconds = giây từ lúc bắt đầu đến khi thua)
GameUpAnalytics.LogLevelFail(level: 1, index: 1, timeSeconds: 45.5f);

// Thắng level → log Firebase (level_complete) + AppsFlyer (af_level_achieved)
GameUpAnalytics.LogLevelComplete(level: 1, index: 1, timeSeconds: 120f);

// Thắng level kèm điểm (score dùng cho AppsFlyer af_score)
GameUpAnalytics.LogLevelComplete(level: 1, index: 1, timeSeconds: 120f, score: 5000);
```

### Wave Events (game có chia wave)

```csharp
GameUpAnalytics.LogWaveStart(level: 3, wave: 1);
GameUpAnalytics.LogWaveFail(level: 3, wave: 1);
GameUpAnalytics.LogWaveComplete(level: 3, wave: 1);
```

### Tutorial (Level 1)

```csharp
// Dùng khi game coi level 1 là tutorial
GameUpAnalytics.LogStartLevel1();
GameUpAnalytics.LogCompleteLevel1();
```

### Virtual Currency

```csharp
// Nhận tiền ảo (earn_virtual_currency)
GameUpAnalytics.LogEarnVirtualCurrency(
    virtualCurrencyName: "coin",
    value: "100",
    source: "level_complete"
);

// Tiêu tiền ảo (spend_virtual_currency)
GameUpAnalytics.LogSpendVirtualCurrency(
    virtualCurrencyName: "coin",
    value: "50",
    source: "buy_revive"
);
```

### Button Click

```csharp
// source = tên button kèm vị trí để phân biệt
GameUpAnalytics.LogButtonClick("btn_play_home");
GameUpAnalytics.LogButtonClick("btn_revive_popup");
```

### AppsFlyer – Registration, Purchase, Achievement

```csharp
// Đăng ký tài khoản (af_complete_registration)
GameUpAnalytics.LogCompleteRegistration("Facebook");

// Hoàn thành tutorial (af_tutorial_completion)
GameUpAnalytics.LogTutorialCompletion(success: true, tutorialId: "intro");

// Mua hàng trong app (af_purchase)
GameUpAnalytics.LogPurchase(
    currencyCode: "USD",
    quantity: 1,
    contentId: "no_ads_pack",
    purchasePrice: "1.99",   // giá USD quy đổi (localized price * 0.63)
    orderId: "order_123"
);

// Mở khóa thành tích (af_achievement_unlocked)
GameUpAnalytics.LogAchievementUnlocked("first_win", level: 1);
```

> Khi `FACEBOOK_DEPENDENCIES_INSTALLED` bật và runtime Facebook đã init (Android/iOS), `LogPurchase(...)` còn mirror sự kiện purchase sang Facebook (`FB.LogPurchase`).

### Ad Revenue (tự động)

Ad Revenue được log tự động đến cả Firebase và AppsFlyer thông qua `AdsEvent.OnImpressionDataReady`. **Không cần gọi thủ công** — `AdsManager` đã subscribe event này khi khởi tạo.

---

## 8. FirebaseRemoteConfigUtils – Remote Config

`FirebaseRemoteConfigUtils` tự động fetch và sync giá trị từ Firebase Remote Config vào các public field cùng tên (via reflection). Không cần gọi thủ công trong luồng bình thường.

### Đọc giá trị

```csharp
var rc = FirebaseRemoteConfigUtils.Instance;

int cappingTime    = rc.inter_capping_time;           // capping Interstitial (giây)
int startLevel     = rc.inter_start_level;            // level bắt đầu hiện Interstitial
bool bannerOn      = rc.enable_banner;                // Banner bật/tắt
bool rateAppOn     = rc.enable_rate_app;              // Rate App bật/tắt
int rateLevel      = rc.level_start_show_rate_app;    // Level hiện Rate App
bool internetPopup = rc.no_internet_popup_enable;     // Popup no-internet bật/tắt
```

### Chờ Remote Config sẵn sàng

```csharp
void Start()
{
    var rc = FirebaseRemoteConfigUtils.Instance;

    if (rc.IsRemoteConfigReady)
    {
        OnConfigReady(true);
    }
    else
    {
        rc.OnFetchCompleted += OnConfigReady;
    }
}

void OnConfigReady(bool activated)
{
    // activated = true: fetch thành công, dữ liệu đã được cập nhật từ server
    // activated = false: dùng giá trị mặc định (Firebase lỗi hoặc không có gì mới)
    Debug.Log("Remote Config ready. Banner: " + FirebaseRemoteConfigUtils.Instance.enable_banner);
}
```

### Fetch lại thủ công (tùy chọn)

```csharp
FirebaseRemoteConfigUtils.Instance.FetchAndActivate(ok =>
{
    Debug.Log("Fetch result: " + ok);
});
```

> **Trong Unity Editor**: Remote Config luôn dùng giá trị mặc định (không kết nối Firebase) để thuận tiện khi test.

---

## 9. Remote Config Keys Reference

Các key phải đặt **đúng tên** trên Firebase Remote Config console để SDK tự động sync (tên biến = tên key):

| Key | Type | Default | Mô tả |
|---|---|---|---|
| `inter_capping_time` | Number (int) | `120` | Thời gian tối thiểu (giây) giữa 2 lần hiện Interstitial |
| `inter_start_level` | Number (int) | `3` | Level tối thiểu để hiện Interstitial (tính từ 1) |
| `enable_banner` | Boolean | `true` | `false` = tắt Banner trên toàn bộ game |
| `enable_rate_app` | Boolean | `false` | `true` = hiện popup Rate App |
| `level_start_show_rate_app` | Number (int) | `5` | Level bắt đầu hiện Rate App |
| `no_internet_popup_enable` | Boolean | `true` | `true` = hiện popup yêu cầu kết nối Internet |
| `native_cta_click_rate` | Number | `0` | Để `0`. Lớn hơn 0 là ép bấm nhầm quảng cáo, vi phạm chính sách AdMob |

> **Ưu tiên `enable_banner`**: Remote Config `enable_banner = false` sẽ tắt hoàn toàn Banner, kể cả khi `showBannerAfterInit = true` trong Inspector của `AdsManager`.

---

## Ghi chú

- **Namespace**: Tất cả class đều trong namespace `GameUpSDK`.
- **Singleton**: `AdsManager`, `FirebaseRemoteConfigUtils` là `MonoSingleton` – truy cập qua `.Instance`.
- **Define symbols**: `GAMEANALYTICS_DEPENDENCIES_INSTALLED` và các define từng nhà cung cấp được đồng bộ bởi **Setup Dependencies** / **Sync Define Symbols** / auto-sync sau compile. `GAMEUP_SDK_DEPS_READY` bật khi có ít nhất một analytics (Firebase, AppsFlyer hoặc GameAnalytics) **và** có mediation (AdMob hoặc LevelPlay) — tránh chỉnh tay trừ khi bạn biết rõ hệ quả.
- **Test capping**: Dùng `AdsManager.Instance.ResetInterstitialCappingForTest()` để reset timer capping khi test – **không dùng trong production**.
- **GDPR**: Sau khi hoàn tất consent flow, gọi `AdsManager.Instance.SetAfterCheckGDPR()` để forward thông tin đến ad network.
