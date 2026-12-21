# CLAUDE.md — Unity project

File này do **Unity AI Bridge** cài (`Tools → AI Bridge → Settings`). Sửa thoải mái cho hợp dự án; muốn lấy lại bản gốc thì bấm **Cập nhật** trong cửa sổ đó (có xác nhận trước khi ghi đè).

> Điền các mục đánh dấu `TODO` cho dự án của bạn — Claude đọc file này ở đầu mỗi phiên.

---

## 1. Dự án này là gì

TODO: một đoạn mô tả game/app, platform đích, phiên bản Unity, render pipeline.

| Thứ | Ở đâu |
|---|---|
| Code game (feature) | TODO, vd `Assets/_Project/Scripts/` |
| Prefab / ScriptableObject | TODO, vd `Assets/_Project/Prefabs/`, `Assets/_Project/ScriptableObjects/` |
| Thư viện ngoài | `Assets/Plugins/`, `Assets/ThirdParty/` |
| Package cài qua UPM | `Packages/manifest.json` — file thật nằm trong `Library/PackageCache/` (bị chặn đọc) |

---

## 2. Luật cứng (vi phạm là sai, không phải "tuỳ khẩu vị")

1. **Không sửa `.meta`** thủ công và không xoá `.meta` của asset đang tồn tại — mất reference toàn project.
2. **Không sửa YAML `.unity` / `.prefab` / `.asset` bằng text** khi có Unity MCP — sửa qua tool của Editor.
3. **Không thêm code game vào package UPM** (`Packages/` restore từ registry/Git là read-only) — mở rộng trong `Assets/`.
4. **Không để `using` thừa.** Sau mỗi lần sửa file C#, xoá mọi import không dùng.
5. **Không dead code.** Refactor xong mà class/field/method không còn ai gọi thì xoá luôn.
6. **Một public type = một file**, tên file trùng tên type.
7. **Đổi tên `[SerializeField]` field** phải kèm `[FormerlySerializedAs("tênCũ")]`, nếu không mất dữ liệu đã serialize.

TODO: thêm luật riêng của dự án (logger bắt buộc, framework nội bộ phải dùng, namespace…).

---

## 3. Naming & style C#

| Thành phần | Quy ước | Ví dụ |
|---|---|---|
| Class / Struct | PascalCase, **danh từ** | `PlayerManager`, `WeaponConfig` |
| Method | PascalCase, **bắt đầu bằng động từ** | `CalculateDamage()`, `SpawnEnemy()` |
| `private` field | `_camelCase` | `_playerScore` |
| `[SerializeField] private` | camelCase, **không** `_` | `maxHealth`, `bulletPrefab` |
| Property | PascalCase | `CurrentScore`, `IsDead` |
| ScriptableObject class | hậu tố `Data`/`Config`/`Settings` | `EnemyConfig` |

- Chuỗi động: interpolation `$"..."`, không nối `+`.
- `[CreateAssetMenu]` bắt buộc cho SO, `menuName` phân cấp rõ.
- Không viết hàm lồng trong hàm (local function) — tách thành `private` method.

---

## 4. Scene & Prefab

- **Prefab is King** — phần tái sử dụng phải thành Prefab; không lắp logic phức tạp trực tiếp trên Scene.
- Scene "nhạt": Environment, Light, Camera, Manager tĩnh. Gameplay/UI đi qua Prefab.
- Biến thể gần giống base → **Prefab Variant**, không Unpack rồi copy.
- UI/entity lớn → **Nested Prefab** để nhiều người sửa song song, giảm conflict merge.

---

## 5. Unity MCP — khi phiên Claude có tool `unity-editor-mcp`

Cài bằng `Tools → AI Bridge → Claude Code × Unity (Plugin + MCP)`. Có MCP thì:

- **Scene/prefab sửa qua tool MCP** (`add_component`, `set_serialized_field`, `apply_prefab_overrides`…), không sửa YAML bằng text.
- **Tự kiểm chứng** trước khi báo xong: `recompile` + `recompile_status` sau khi sửa code, đọc `console`, `run_tests` cho EditMode/PlayMode.
- **Hỏi trước** khi gọi tool khó hoàn tác hoặc tốn thời gian: `save_scene`/`save_all`, `delete_asset`, `move_asset`, `eval`/`run_script`, `set_*_settings`, `package_add`/`package_remove`, `build`, `switch_build_target`, bake.
- Sắp sửa scene/prefab hàng loạt → nhắc người dùng commit hoặc stash trước.
- Hỏi hẹp (`find_gameobjects`, hierarchy một nhánh) thay vì lấy cả scene để tiết kiệm context.
- Skill `/unity:*` là hướng dẫn chung — luật trong file này **ưu tiên** hơn code mẫu của skill.
- Tool báo "Command Not Found" → nhắc Reload Window; "Cannot connect … 127.0.0.1" ngay sau recompile → đợi domain reload rồi gọi lại.

---

## 6. Cách làm việc (workflow gates)

1. **Brief** — player value, in/out scope, acceptance criteria đo được.
2. **Rủi ro & giả định** — liệt kê thứ có thể gây làm lại.
3. **Tăng dần** — implement từng increment nhỏ, validate sau mỗi increment.
4. **Test** — non-trivial thì phải có ít nhất một chiến lược test (EditMode / PlayMode / manual có bước tái hiện).
5. **Báo cáo** — file đã đổi, đã test gì, rủi ro còn lại.

Skill: `unity-feature-kickoff` → `unity-design-to-tasks` → `unity-implement-story` → `unity-test-plan` → `unity-release-checklist`.
Lệnh tắt: `/u-kickoff`, `/u-tasks`, `/u-story`, `/u-refactor`, `/u-test`, `/u-bug`, `/u-perf`, `/u-release`, `/u-review`.

---

## 7. Test

- **EditMode** cho logic thuần; **PlayMode** cho hành vi phụ thuộc scene/lifecycle.
- Mỗi bug fix → thêm regression check **fail trước fix, pass sau fix**.
- Logic non-trivial: phủ success path + failure path + ít nhất 1 edge case.
- Không assert theo thời gian thực (flaky) — setup tất định, tolerance rõ ràng.

---

## 8. Ngân sách hiệu năng (sửa theo platform đích)

| Chỉ số | Mục tiêu |
|---|---|
| Frame rate | 60 FPS ổn định (tối thiểu 30 trên máy low-end) |
| Thời gian vào game | < 3s tới màn đầu tiên |
| GC alloc trong gameplay loop | ~0 B/frame ở `Update`/`FixedUpdate` |
| Crash rate | < 0.1% |

Nguyên tắc: **đo trước, sửa sau** (Profiler / Frame Debugger). Ưu tiên: pool thay `Instantiate`/`Destroy` → cache `GetComponent` → bỏ alloc trong vòng lặp (LINQ, string concat, closure) → atlas sprite → giảm overdraw UI → nén texture/audio.

---

## 9. Điều Claude **không** tự làm

- Không chạy build Unity, không mở Unity Editor bằng CLI trừ khi được yêu cầu rõ.
- Không `git push`, không tạo commit trừ khi được yêu cầu.
- Không xoá/di chuyển asset hàng loạt (kéo theo mất `.meta` và reference) — đề xuất, để người dùng làm trong Editor.
- Không sửa `ProjectSettings/` hay `Packages/manifest.json` mà không nói trước.
- Không đọc `Library/`, `Temp/`, `Logs/`, `obj/` — sinh tự động, vô nghĩa với context.
