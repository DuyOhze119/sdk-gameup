---
description: Implement một story Unity theo increment nhỏ, ưu tiên hệ thống sẵn có của dự án
argument-hint: [story / task cần làm]
---

Dùng skill `unity-implement-story` để implement: **$ARGUMENTS**

Trước khi sửa file:
1. Grep code dự án tìm hệ thống liên quan — không viết lại thứ đã có.
2. Liệt kê file sẽ đụng.

Sau mỗi increment, báo cáo theo mẫu `Increment` và tự kiểm:
- log theo quy ước `CLAUDE.md` §2
- không `using` thừa, không dead code
- naming theo `CLAUDE.md` §3
- không alloc trong `Update`/`FixedUpdate`
