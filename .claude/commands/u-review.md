---
description: Review code C# Unity theo convention dự án (naming, tái dùng hệ thống sẵn có, hiệu năng, an toàn Unity)
argument-hint: [file / thư mục / để trống = diff hiện tại]
allowed-tools: Read, Grep, Glob, Bash(git diff:*), Bash(git status:*)
---

Review phạm vi: **$ARGUMENTS** (để trống → xem `git diff` và `git status` của working tree).

Kiểm theo đúng thứ tự này, chỉ báo lỗi thật, không báo ý kiến cá nhân:

**1. Luật cứng** (`CLAUDE.md` §2)
- Viết lại thứ dự án đã có: singleton, pool, event bus, save, popup, coroutine runner
- Code game nằm trong package UPM ở `Packages/`
- `using` thừa · dead code · local function lồng trong hàm · nhiều public type trong một file
- Luật riêng của dự án ghi trong `CLAUDE.md` (logger, namespace, framework bắt buộc…)

**2. Naming** (`CLAUDE.md` §3)
- private `_camelCase`; `[SerializeField] private` camelCase **không** `_`
- Class = danh từ; Method bắt đầu bằng động từ
- SO có `[CreateAssetMenu]` với `menuName` phân cấp

**3. Hiệu năng**
- Alloc trong `Update`/`FixedUpdate` (LINQ, string concat, closure, `new`)
- `GetComponent`/`Find`/`Camera.main` trong vòng lặp hoặc mỗi frame
- `Instantiate`/`Destroy` lặp lại thay vì object pool
- Event đăng ký mà không huỷ khi disable/destroy
- Addressables handle không release

**4. An toàn Unity**
- Đổi tên/di chuyển file làm rơi reference scene/prefab
- Đổi `[SerializeField]` field không có `[FormerlySerializedAs]`
- Đổi schema save mà không tăng version / xử lý migrate

Với mỗi phát hiện: `file:line` · vấn đề · hệ quả cụ thể · cách sửa tối thiểu. Không có lỗi thì nói thẳng là sạch.
