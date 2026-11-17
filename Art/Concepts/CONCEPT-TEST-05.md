# CONCEPT TEST 05 — Nano giữ canon khi đổi hướng?

Ngày 2026-11-16 21:13–21:20 · `vux2/gemini-nano-banana-2.1` (55đ/ảnh, edit)

Mục tiêu: kiểm chứng giả định "1 ref turnaround là đủ để sinh 8 hướng".

## Lượt A — ref là cả sheet turnaround (1920×1280)

| Hướng | Thời gian | File | Đánh giá |
|---|---:|---|---|
| side (nhìn phải) | 62,8s | `20261116-211327-sontinh-side.jpg` | ✅ đúng góc, đúng trang phục |
| back | 65,6s | `20261116-211433-sontinh-back.jpg` | ✅ đúng góc, khớp bản back trong sheet |

Giữ được: palette da/teal/bronze, quần túi, váy vảy, chân đất, dáng giáo, tóc búi + ruy băng teal.
Lệch: **mất pauldron** ở bản side (sheet có); tay cầm giáo đổi bên so với front.

## Lượt B — ref là crop đúng pose (mạnh hơn về pose)

| Hướng | Thời gian | File | Đánh giá |
|---|---:|---|---|
| side | 33,5s (lần 1 lỗi 524 timeout) | `20261116-211958-sontinh-side-crop.jpg` | ❌ thành góc 3/4, không còn profile |
| back | 49,7s | `20261116-211916-sontinh-back-crop.jpg` | ❌ thành 3/4 sau, xoay người |

Ảnh so sánh: `sontinh-ref-vs-crop.png` (cột 1 ref crop · cột 2 edit từ sheet · cột 3 edit từ crop).

## Kết luận

1. **Crop hẹp làm pose tệ hơn**, không tốt hơn: model mất ngữ cảnh "đây là 1 trong bộ hướng" nên tự diễn giải thành 3/4. → Không dùng crop đơn lẻ làm ref.
2. **Sheet đầy đủ là ref tốt hơn** cho đổi hướng: model thấy cả 6 pose nên hiểu "cùng một nhân vật, nhiều góc".
3. **Nano không phải pose-lock**: sai số ±20–30° và có thể đổi bên tay/pauldron. Muốn khoá pose chính xác phải dùng ControlNet/openpose (ComfyUI đã có `control_v11p_sd15_openpose`), không giải được bằng prompt.
4. **Nguồn ref tự nó mâu thuẫn**: sheet vẽ pauldron ở vai phải (front) nhưng ở vai trái (back); giáo cầm tay phải ở front, tay trái ở back. Không thể "giữ canon" khi canon chưa được chốt.
   > ⚠️ **Ghi chú thêm 2026-11-17, không sửa log:** mô tả ở mục 4 **bị đảo** — đã kiểm lại ảnh: pose front của sheet **đúng vai TRÁI và giáo tay PHẢI**, chỉ pose side nhìn trái là lệch; bản bị lật ngang là sprite V1. Đính chính nằm ở `docs/art/CANON.md` §3 và D-003.

## Hệ quả cho pipeline

- ~~Game 2.5D kiểu Hades **không cần 8 hướng**: chỉ cần 1 sprite mặt trước/nghiêng + **flip ngang** cho hướng đối diện. Bỏ yêu cầu 8 hướng → tiết kiệm 4× chi phí.~~
  > ⚠️ **Ghi chú thêm 2026-11-17, không sửa log:** kết luận này đã bị **D-001** (camera 3/4) và **D-004** (chốt 8 hướng) thay thế.
  > Phần còn hiệu lực: mục 1–4 ở trên và cảnh báo model **không pose-lock**. Xem `docs/DECISIONS.md`.
- Art Bible phải chốt trước: **pauldron vai trái hay phải, giáo cầm tay nào** — nếu không mọi ảnh AI sẽ lệch.
- Với pose đặc biệt (combat, chết, niệm chú): dùng ControlNet openpose + SD1.5 checkpoint sẵn có trong ComfyUI, hoặc vẽ tay.

Chi phí luỹ kế: **568đ**.
