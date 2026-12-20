# Trạng thái dự án — Game Spaceship (Unity 2D)

- **Cập nhật lần cuối:** 2026-12-20
- **Đường dẫn:** `D:\spaceship\space ship`
- **Engine:** Unity `6000.4.6f1` (URP 2D)
- **Quản lý phiên bản:** Git nhánh `main` — đã đồng bộ lên GitHub: `https://github.com/tranhuulong21-byte/spaceship-unity`
- **Scene chính:** `Assets/Scenes/SampleScene.unity` *(có bản recovery `Assets/_Recovery/GamePlay.unity`)*
- **Gói asset đã dùng:** `2D Pixel Spaceship - Two Small Ships`, `2D Space Kit`

## 1. Mục tiêu
- Xây dựng game bắn tàu vũ trụ 2D (Spaceship) trên Unity 6 với vòng lặp gameplay hoàn chỉnh (di chuyển, bắn đạn, kẻ địch, va chạm/máu, điểm số & UI).

## 2. Tiến độ hiện tại (đọc trực tiếp từ code trong `Assets/data/`)
- **`Assets/data/InputManager.cs`** *(cập nhật 09/12/2026)*:
  - Đã tạo Singleton `InputManager` đọc vị trí chuột (`MouseWorldPosition` trong `FixedUpdate`) và tín hiệu bắn (`OnFiring` qua `Input.GetAxis("Fire1")` trong `Update`).
- **`Assets/data/Ship/Shipmoverment.cs`** *(cập nhật 03/09/2026)*:
  - Đã làm tàu bay theo con trỏ chuột mượt bằng `Vector3.Lerp` và xoay mũi tàu hướng về mục tiêu (`lookAtTarget`) trong `FixedUpdate`.
- **`Assets/data/Ship/ShipShooting.cs`** *(cập nhật 10/12/2026)*:
  - Đã nối `InputManager.Instance.OnFiring == 1` để `Instantiate(bulletPrefab)` theo vị trí và góc xoay của tàu.
- **`Assets/data/Bullet/BulletFly.cs`** *(cập nhật 03/09/2026)*:
  - Đã làm đạn bay thẳng theo `direction` (`Vector3.right`) và `movespeed * Time.deltaTime`.

## 3. Vấn đề kỹ thuật / Rủi ro đang thấy trong code
1. **Chưa có tốc độ bắn (Fire Rate / Cooldown) trong `ShipShooting.cs`:** Hiện tại giữ chuột là sinh đạn **mỗi frame**, đạn bắn ra quá dày và dễ gây tụt FPS.
2. **Chưa hủy đạn (Despawn / Object Pooling):** Đạn bay ra khỏi màn hình vẫn tồn tại mãi trong Scene, lâu dần sẽ tốn RAM.
3. **Lưu ý đặt tên class:** `Shipmoverment.cs` đang có lỗi chính tả nhẹ (`moverment`) — nếu đã gắn vào Prefab/Scene thì cần cẩn thận khi đổi tên để tránh mất script reference trong Unity.
4. **Di chuyển đang ở `FixedUpdate` dùng `Lerp` cố định (`speed = 0.1f`):** Đã có ghi chú trong code muốn chuyển sang `Update()` cho mượt hơn.

## 4. Việc cần làm tiếp theo
- [ ] Thêm `shootDelay` / cooldown (fire rate) vào `ShipShooting.cs` để kiểm soát nhịp bắn.
- [ ] Thêm cơ chế tự hủy đạn (theo khoảng cách / thời gian hoặc Object Pool) cho `Bullet`.
- [ ] Xây dựng hệ thống **Kẻ địch / Thiên thạch (Enemy/Asteroid Spawner)** và xử lý va chạm + trừ máu.
- [ ] Bổ sung UI cơ bản (HP, Điểm số, Game Over / Restart).
