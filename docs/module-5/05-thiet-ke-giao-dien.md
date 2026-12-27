# 05 – Thiết kế giao diện – Module 5

> Căn cứ: [01](01-dac-ta-yeu-cau.md), [04](04-thiet-ke-api.md).
> Bắt buộc: skill `win11-fluent-ui`, quy tắc `frontend/.claude/rules/` (`ui-design.md`, `forms-state.md`, `graphql-client.md`, `i18n.md`).
> Trạng thái: **Đã duyệt G3** (2026-12-25).

## 1. Quy tắc tương tác (kế thừa D11 M3, M4 §1)

- **Trang riêng** cho thêm / sửa: ca, mẫu xoay vòng, kíp, import chấm công, gửi đổi ca, gửi giải trình.
- **Drawer** chỉ để xem tóm tắt: ô lịch, ngày công, đơn đổi ca, dòng bảng công.
- **Hộp thoại** cho các thao tác: công bố lịch, sinh lịch (xem trước), duyệt / từ chối đổi ca và giải trình, nhập tay, xác nhận / chốt / mở khóa bảng công, ngừng ca.
- **Ngoại lệ có chủ đích**: sửa ô trên **lưới lịch** tại chỗ.
  - Bấm ô ⇒ menu chọn ca (có tìm kiếm).
  - Chọn vùng nhiều ô ⇒ "Gán ca cho vùng".
  - Thay đổi được gom thành **bản nháp phía FE**, có thanh "n thay đổi chưa lưu · Lưu · Bỏ".
  - Lưu gọi `phanCaNhanVien` theo lô; trước khi lưu, `kiemTraRangBuocLich(thayDoi)` tô ô.
  - Lý do: xếp lịch 30 NV × 31 ngày không thể đi qua từng trang.
- Nút hành động chỉ hiện khi BE cho phép (`thaoTac.*`, `coTheSua`); BE vẫn kiểm lại.
- Self-service (Lịch của tôi, Công của tôi, đổi ca, giải trình) dùng được trên điện thoại: một cột, nút ≥ 40 px.

## 2. Sitemap & route

| Route | Tên route | Màn | Quyền | Đợt |
|---|---|---|---|---|
| `/ca-lich/ca?tab=ca\|mau\|kip\|dinh-bien` | `ca-lich.ca` | Ca & mẫu xoay vòng (4 tab) | `CA.XEM` | 5A |
| `/ca-lich/ca/tao`, `/:id/sua` | `ca-lich.ca.tao/sua` | Form ca | `CA.QUAN_LY` | 5A |
| `/ca-lich/mau/tao`, `/:id/sua` | `ca-lich.mau.tao/sua` | Trình soạn mẫu xoay vòng | `CA.QUAN_LY` | 5A |
| `/ca-lich/kip/tao`, `/:id/sua` | `ca-lich.kip.tao/sua` | Form kíp + gán NV | `CA.QUAN_LY` | 5A |
| `/ca-lich/lich?boPhan=&tu=&den=&kip=` | `ca-lich.lich` | **Lưới lịch NV × ngày** | `LICH.XEM` (sửa: `LICH.QUAN_LY`) | 5B |
| `/ca-nhan/lich?thang=` | `ca-nhan.lich` | Lịch của tôi + đổi ca | `LICH.XEM` C | 5B |
| `/ca-nhan/lich/doi-ca/tao?lich=` | `ca-nhan.lich.doi-ca` | Gửi đổi / nhường ca | `DON.TAO` | 5B |
| `/don-tu/duyet?loai=doi-ca\|giai-trinh` | `don-tu.duyet` (có) | Hộp duyệt M4 thêm 2 loại | `DON.DUYET` | 5B / 5C |
| `/cham-cong?ngay=&boPhan=&trangThai=` | `cham-cong.ngay` | Bảng chấm công ngày | `CHAM_CONG.XEM` | 5C |
| `/cham-cong/import` | `cham-cong.import` | Import Excel + lịch sử | `CHAM_CONG.IMPORT` | 5C |
| `/cham-cong/import/:id` | `cham-cong.import.chi-tiet` | Báo cáo dòng lỗi | `CHAM_CONG.XEM` T | 5C |
| `/ca-nhan/cham-cong?thang=` | `ca-nhan.cham-cong` | Công của tôi + giải trình | `CHAM_CONG.XEM` C | 5C |
| `/ca-nhan/cham-cong/giai-trinh/tao?ngayCong=` | `ca-nhan.cham-cong.giai-trinh` | Gửi giải trình | `DON.TAO` | 5C |
| `/cham-cong/bang-cong?nam=&thang=&boPhan=` | `cham-cong.bang-cong` | Bảng công tháng + xác nhận / chốt | `BANG_CONG.XEM` | 5D |

**Menu** (`frontend/src/config/menu.ts`): 6 mục `sapCo` hiện có chuyển `sanSang` khi đợt tương ứng xong.
- `ca-lich.ca` sau 5A; `ca-lich.lich` và `ca-nhan.lich` sau 5B; `cham-cong.ngay` và `ca-nhan.cham-cong` sau 5C; `cham-cong.bang-cong` sau 5D.
- Thêm mục con `cham-cong.import` (quyền `CHAM_CONG.IMPORT`).
- Màn M4 "Chốt kỳ & tổng hợp" thêm liên kết "Bảng công tháng".

## 3. Wireframe

### 3.1 Ca & mẫu xoay vòng – tab Ca (`/ca-lich/ca`)

```text
┌ Ca & mẫu xoay vòng ─────────────────────────────── [+ Thêm ca] ┐
│ [ Ca ] [ Mẫu xoay vòng ] [ Kíp ] [ Định biên ]   Bộ phận [▾]   │
├────────────────────────────────────────────────────────────────┤
│ Mã  Tên          0   3   6   9   12  15  18  21  24  Giờ  Công │
│ S   Ca sáng      ·   ·   ███████████ ·   ·   ·   ·   8,0  1    │
│ C   Ca chiều     ·   ·   ·   ·   ·   ███████████ ·   8,0  1    │
│ D   Ca đêm       ████·   ·   ·   ·   ·   ·   ·   ████ 8,0  1 🌙 │
│ G   Ca gãy bếp   ·   ·   ████·   ·   ·   ████·   ·   8,0  1    │
│ HC  Hành chính   ·   ·   ·  ██████▒▒█████ ·   ·   ·   8,0  1    │
│ OFF Nghỉ         —                                     0    0    │
└────────────────────────────────────────────────────────────────┘
```

- **Dải thời gian 24h** là điểm nhận diện của màn: mỗi ca một thanh màu `mauHienThi`.
  - Ca qua đêm vẽ hai mảnh (cuối hàng + đầu hàng) kèm biểu tượng trăng.
  - Nghỉ giữa ca vẽ vân `▒`.
- Hàng bấm ⇒ drawer tóm tắt (đoạn, dung sai, số mẫu / lịch đang dùng) + "Sửa".

### 3.2 Form ca

- **Bố cục**: hai cột (≥ 1024 px), một cột trên điện thoại.
- **Trái – thông tin**: mã, tên, bộ phận (trống = dùng chung, chỉ HR), ca nghỉ (toggle), công quy đổi, màu.
- **Phải – giờ**:
  - Đoạn 1 / đoạn 2 nhập bằng `WinTimePicker`. Nút "Thêm đoạn 2" ⇒ thành ca gãy.
  - Nghỉ giữa ca (phút) + "Tính công".
  - Dung sai muộn / sớm.
- **Xem trước** ở cuối form: dải 24h của chính ca đang nhập, cùng các số "Giờ chuẩn 8,0 · Giờ đêm 0 · Qua nửa đêm: Không" (`aria-live`).
- **Lỗi E8002 / E8003** hiện ngay dưới đoạn giờ. W8001 hiện `WinInfoBar` cảnh báo; vẫn lưu được.

### 3.3 Trình soạn mẫu xoay vòng

> Bổ sung 2026-12-26 (D-M5-16): bảng chọn ca của trình soạn **không có ca hành chính**; form ca có ô "Ca hành chính (cố định)" chỉ HR thấy. Lưới lịch (§3.5): hàng NV BO có nhãn "BO", bảng gán chỉ hiện HC + OFF; hàng xoay ca không thấy ca HC; chọn lẫn hai nhóm thì chỉ hiện OFF. Lịch của tôi ẩn đổi ca với NV BO.

```text
Mẫu  LT-4K  "Lễ tân 4 kíp 8 ngày"   Chu kỳ [ 8 ] ngày
Ngày   1    2    3    4    5    6    7    8
      [S]  [S]  [C]  [C]  [D]  [D]  [OFF][OFF]      ← bấm ô để chọn ca
Bảng màu ca:  S  C  D  OFF   (kéo thả ca vào ô hoặc gõ mã)
Xem trước 4 kíp (offset theo ngày bắt đầu chu kỳ):
 Kíp A  S S C C D D · ·  S S C C …
 Kíp B  C C D D · · S S  C C D D …
```

- Đổi `soNgayChuKy` ⇒ thêm / bớt ô; ô trống viền đỏ (E8005).
- Phần xem trước 4 tuần lấy kíp đang dùng mẫu. Chưa có kíp ⇒ ẩn.

### 3.4 Kíp & định biên
- **Kíp**: bảng (mã, tên, mẫu, ngày bắt đầu chu kỳ, số NV). Form kíp có `WinComboBox` nhiều lựa chọn NV, lọc xoay ca cùng bộ phận.
- **Định biên**: ma trận ca × loại ngày (Ngày thường / Cuối tuần / Lễ), ô `WinNumberBox`; "Lưu" gọi `luuDinhBien`.

### 3.5 Lưới lịch NV × ngày (`/ca-lich/lich`) – màn trọng tâm

```text
┌ Lịch phân ca · Lễ tân ─ [◀ Tháng 1/2027 ▶] [Kíp ▾] [Tìm NV]   [Sinh theo mẫu] [Công bố] ┐
│ ⛔ 3 ô vi phạm · ⚠️ 5 cảnh báo · 12 ô nháp                          Chú giải ⓘ          │
├──────────────┬────┬────┬────┬────┬────┬────┬────┬─ … ─┬────┤
│ Nhân viên    │ T5 │ T6 │ T7 │ CN │ T2 │ T3 │ T4 │     │ T7 │
│              │ 01🎌│ 02 │ 03 │ 04 │ 05 │ 06 │ 07 │     │ 31 │
├──────────────┼────┼────┼────┼────┼────┼────┼────┼─ … ─┼────┤
│ Kíp A ▸      │    │    │    │    │    │    │    │     │    │
│  NV001 An    │ S  │ S  │ C  │ C  │ D  │ D  │ ·  │     │ S  │
│  NV002 Bình  │ S  │ S  │ C ⛔│ C  │ D  │ D  │ ·  │     │ S  │
│ Kíp B ▸      │    │    │    │    │    │    │    │     │    │
│  NV005 Cúc   │ C  │ C  │ D  │ D  │ ·  │ ·P │ S  │     │ C  │
├──────────────┼────┼────┼────┼────┼────┼────┼────┼─ … ─┼────┤
│ Định biên S  │ 4/3│ 3/3│ 2/3⚠│ …                          │
│ Định biên C  │ 3/3│ …                                    │
│ Định biên D  │ 2/2│ …                                    │
└──────────────┴────┴────┴────┴────┴────┴────┴────┴─ … ─┴────┘
 2 thay đổi chưa lưu   [Bỏ] [Lưu]
```

- **Ô**: mã ca trên nền màu ca nhạt.
  - Viền nét đứt = **Nháp**, viền liền = **Đã công bố**, ổ khóa = **Đã khóa**.
  - Chấm cam = **sửa sau công bố**.
  - "P" góc ô = có đơn nghỉ (nửa ngày: nửa ô).
- **Vi phạm**: ⛔ nền đỏ nhạt + biểu tượng; ⚠️ góc tam giác vàng. Rê chuột / focus ⇒ tooltip danh sách vi phạm (mã TB dịch).
- **Cột**: ngày lễ nền vàng nhạt + 🎌; cuối tuần nền xám nhạt. Ngày thuộc kỳ đã chốt: cột mờ, không sửa được.
- **Hàng định biên** cố định đáy: `thực tế / tối thiểu`, thiếu ⇒ ⚠️.
- **Cột trái** cố định, cuộn ngang theo ngày. Nhóm theo kíp, thu gọn được. Phân trang 50 NV.
- **Bàn phím**: mũi tên di chuyển ô; Enter mở menu ca; gõ mã ca để gán; Shift + mũi tên chọn vùng; Delete xóa ca.
- **Sinh theo mẫu** ⇒ hộp thoại:
  - Chọn kíp, khoảng, "Ghi đè ô nháp phân tay".
  - Bảng xem trước "Thêm 248 · Cập nhật 12 · Bỏ qua 31 (đã công bố)" + số ⛔ / ⚠️ sau khi sinh.
  - Nút "Sinh lịch".
- **Công bố** ⇒ hộp thoại tóm tắt khoảng + số ô:
  - Còn ⛔ ⇒ E8012, nút "Đến ô lỗi đầu tiên".
  - Có ⚠️ ⇒ Q8001, phải tick "Tôi đã xem các cảnh báo".
- Xem với `LICH.XEM` mà không có `LICH.QUAN_LY` ⇒ lưới chỉ đọc.
- Drawer ô: ca, nguồn, lịch sử sửa, ngày công (nếu có), đơn nghỉ, nút "Lập phiếu OT lễ" (ô lễ có ca làm).
- **Hiệu năng**: 50 NV × 62 ngày = 3.100 ô. Render bằng CSS grid + `v-memo` theo hàng; không dùng component nặng cho từng ô (NFR-02 ≤ 2 s).

### 3.6 Lịch của tôi & đổi ca (`/ca-nhan/lich`)
- **Máy tính**: lịch tháng (dùng lại `WinCalendar`). Mỗi ngày: mã ca + giờ, ngày lễ, đơn nghỉ.
- **Điện thoại**: danh sách theo tuần.
- **Bấm ngày có ca** (ngày ≥ hôm nay) ⇒ "Đổi ca / Nhường ca".
  - Mở trang gửi: chọn người nhận (cùng bộ phận). Đổi ca thì chọn thêm ngày ca của người nhận.
  - Khối xem trước "Sau khi đổi: bạn C ngày 06, Bình S ngày 06" kèm ⛔ / ⚠️ (gọi `kiemTraRangBuocLich`).
- **Thẻ "Đổi ca chờ bạn đồng ý"** ở đầu trang (`doiCaChoToiDongY`), nút Đồng ý / Từ chối (hộp thoại).

### 3.7 Bảng chấm công ngày (`/cham-cong`)

```text
Chấm công · [◀ 05/01/2027 ▶]  Bộ phận [▾]  Trạng thái [▾]  [Tính lại]  [Import]
 Đủ công 41 · Đi muộn 3 · Về sớm 1 · Thiếu chấm 2 · Vắng 1 · Nghỉ phép 4 · Lễ 0
┌ NV ─────────┬ Ca ┬ Vào ──┬ Ra ───┬ Muộn ┬ Sớm ┬ Giờ ─┬ Công ┬ Trạng thái ─────┐
│ NV001 An    │ S  │ 05:55 │ 14:02 │  0   │  0  │ 8,00 │ 1    │ ● Đủ công       │
│ NV002 Bình  │ S  │ 06:12 │ 14:00 │ 12   │  0  │ 7,80 │ 1    │ ● Đi muộn       │
│ NV003 Chi   │ D  │ 21:58 │ —     │      │     │      │ 0    │ ● Thiếu chấm  ✎ │
└─────────────┴────┴───────┴───────┴──────┴─────┴──────┴──────┴─────────────────┘
⚠️ Có mặt ngày nghỉ: NV010 Dung (07:58 – 12:03) [Lập phiếu OT]
```

- Giờ hiển thị theo giờ địa phương. Ra hôm sau ghi "+1".
- Bộ đếm trạng thái là bộ lọc nhanh (chip).
- ✎ (`CHAM_CONG.SUA`) ⇒ hộp thoại nhập tay: giờ vào / ra (ngày + giờ), lý do bắt buộc.
- Hàng bấm ⇒ drawer:
  - Dải thời gian ca vs log (mốc B / E, cửa sổ vào / ra tô nhạt, chấm log theo nguồn).
  - Đơn nghỉ, giải trình, lịch sử tính.

- **Bổ sung** (02 §12): drawer ngày công có "Lập đơn nghỉ hộ" (`DON.TAO` B / T, ngày vắng / thiếu chấm) và "Lập phiếu OT bổ sung" (OT phát sinh, có mặt ngày nghỉ, làm lễ) ⇒ mở form M4 điền sẵn NV, ngày, giờ quét ngoài ca. Quá hạn 3 ngày: chỉ HR thấy nút, form bắt lý do, hiện W8056.

### 3.8 Import chấm công (`/cham-cong/import`)
- **Bước 1**: "Tải tệp mẫu" (`tepMauImportChamCong`).
- **Bước 2**: `WinFileUpload` (.xlsx ≤ 5 MB) ⇒ "Import" ⇒ thanh tiến trình không xác định.
- **Kết quả**: thẻ N8002 "X dòng hợp lệ · Y dòng lỗi".
  - Bảng lỗi: dòng, cột, mô tả (dịch `chamCong.loiDong.L0x`).
  - Nút "Tải báo cáo lỗi" (xuất CSV phía FE).
- **Dưới cùng**: lịch sử import (`WinCursorPager`).

### 3.9 Công của tôi & giải trình (`/ca-nhan/cham-cong`)
- **Đầu trang**: thẻ tổng tháng (công thực tế / công chuẩn, nghỉ, muộn – sớm phút, OT đã duyệt).
- **Danh sách ngày**: ca, vào – ra, trạng thái badge. Ngày `ThieuCham` / `DiMuon` / `VeSom` / `VangKhongPhep` còn hạn hiện nút "Giải trình".
- **Trang giải trình**: hiện log hiện có; nhập giờ vào / ra đề nghị (một hoặc cả hai), lý do, đính kèm tùy chọn. Hiển thị hạn "Còn 2 ngày để giải trình".

- **Bổ sung từ ngày công** (02 §12): ngày `VangKhongPhep` / `ThieuCham` có thêm nút "Bổ sung đơn nghỉ" ⇒ mở form gửi đơn M4 (`/ca-nhan/don/nghi-phep/tao?tu=&den=`) điền sẵn ngày, nhắc lý do bắt buộc (W7002). Có giải trình đang chờ ⇒ ghi chú "giải trình sẽ tự hủy khi đơn được duyệt".

### 3.10 Bảng công tháng (`/cham-cong/bang-cong`)

```text
Bảng công · [◀ 1/2027 ▶]  Kỳ: ● Mở · Hạn xác nhận 02/02/2027      [Tổng hợp lại] [Xuất Excel] [Chốt bảng công]
┌ Bộ phận ─────┬ NV ┬ Xác nhận ───────────┬ Cảnh báo ┐   Điều kiện chốt
│ Lễ tân       │ 24 │ ✓ Hoa · 01/02 09:10 │ 0        │   ✓ Không còn đơn nghỉ / OT chờ
│ Buồng phòng  │ 31 │ — chưa xác nhận     │ 3 ⚠️     │   ✗ Còn 2 đổi ca / giải trình chờ
│ Bếp          │ 18 │ — chưa xác nhận     │ 1 ⚠️     │   ✗ 2 bộ phận chưa xác nhận
└──────────────┴────┴─────────────────────┴──────────┘   ⚠ 3 NV còn thiếu chấm
[ Bảng chi tiết NV: Công chuẩn · Thực tế · Phép · Bù · Lễ · VR có lương · KL · Ốm/TS · Vắng · Muộn' · Sớm' · OT150/200/300/Đêm · OT chưa phiếu ]
```

- **TBP** chỉ thấy bộ phận mình và nút "Xác nhận bảng công bộ phận" (hộp thoại, ghi chú tùy chọn). Đã xác nhận ⇒ badge + thời điểm. Bị hủy do dữ liệu đổi ⇒ `WinInfoBar` "Bảng công đã thay đổi sau khi bạn xác nhận".
- **HR**:
  - Khối "Điều kiện chốt" bên phải (`dieuKienChot`), mỗi dòng bấm để đi tới hàng chờ / bộ lọc tương ứng.
  - "Chốt bảng công" ⇒ hộp thoại Q8002: liệt kê cảnh báo; quá hạn và còn bộ phận chưa xác nhận ⇒ bắt buộc lý do.
  - Đã chốt ⇒ nút "Mở khóa" (`BANG_CONG.MO_KHOA`, lý do).
- **Bảng chi tiết**:
  - Cột NV cố định; nhóm cột "Công" / "Giờ" / "OT" có tiêu đề nhóm.
  - Số 0 hiện "·" cho dễ quét.
  - Dòng có cảnh báo có biểu tượng; bấm dòng ⇒ drawer danh sách ngày công của NV trong tháng.

- **Tab "Đối soát"** (cạnh tab bảng chi tiết – `doiSoatBangCong`, 02 §7.5):
  - Bộ đếm theo mã ĐS-01..08; ĐS-01..03 badge nguy hiểm "Chặn chốt", còn lại cảnh báo.
  - Bảng dòng: mã, NV, ngày, giá trị bảng công ↔ nguồn, nút xử lý (mở ngày công / đơn / phiếu tương ứng).
  - "Xuất Excel" (HR, `xuatDoiSoatBangCong`).

### 3.11 Dashboard & hộp duyệt
- `hangChoDuyet` thêm thẻ "Đổi ca", "Giải trình", "Bảng công chờ xác nhận" (TBP) / "Bộ phận chưa xác nhận" (HR).
- Hộp duyệt M4: tab "Đổi ca" hiện cặp ô trước → sau; tab "Giải trình" hiện log hiện có → giờ đề nghị. Không có duyệt nhiều cho đổi ca.
- `theCaNhan` (NV): dòng "Ca hôm nay: S 06:00–14:00".

## 4. Badge trạng thái

| Trạng thái | Nhãn vi | Màu (token Fluent) |
|---|---|---|
| Lịch `NHAP` / `DA_CONG_BO` / `DA_KHOA` | Nháp / Đã công bố / Đã khóa | Trung tính / Thông tin / Trung tính đậm |
| `DU_CONG` | Đủ công | Thành công `#DFF6DD / #107C10` |
| `DI_MUON` / `VE_SOM` | Đi muộn / Về sớm | Cảnh báo `#FFF4CE / #9D5D00` |
| `THIEU_CHAM` | Thiếu chấm | Cảnh báo đậm |
| `VANG_KHONG_PHEP` | Vắng không phép | Nguy hiểm `#FDE7E9 / #A4262C` |
| `NGHI_PHEP` / `NGHI_BU` | Nghỉ phép / Nghỉ bù | Thông tin |
| `NGHI_LE` | Nghỉ lễ | Nhấn phụ vàng đồng `#D97706` |
| Bảng công `NHAP` / `DA_XAC_NHAN` / `DA_CHOT` | Nháp / Đã xác nhận / Đã chốt | Trung tính / Thông tin / Thành công |
| Đổi ca chờ người nhận | Chờ người nhận | Cảnh báo nhạt |

Badge luôn có chữ; không chỉ dựa vào màu.

## 5. Thành phần FE

| Thành phần | Vai trò |
|---|---|
| `components/ca-lich/DaiThoiGianCa.vue` | Dải 24h của một / nhiều ca (danh mục, form, drawer) |
| `components/ca-lich/FormCa.vue`, `FormMauXoayVong.vue`, `FormKip.vue`, `BangDinhBien.vue` | Danh mục 5A |
| `components/ca-lich/luoi/LuoiLich.vue` | Khung lưới, đầu cột ngày, hàng định biên |
| `components/ca-lich/luoi/HangLich.vue`, `OLich.vue` | Hàng NV, ô (nhẹ, không Win* bên trong) |
| `components/ca-lich/luoi/MenuChonCa.vue` | Menu chọn ca (tìm kiếm, phím tắt) |
| `composables/useBanNhapLich.ts` | Bản nháp thay đổi, chọn vùng, điều hướng bàn phím |
| `components/ca-lich/HopThoai{SinhLich,CongBoLich}.vue` | Hộp thoại 5B |
| `components/ca-lich/FormDoiCa.vue`, `TheDoiCaChoDongY.vue` | Đổi ca |
| `components/cham-cong/BangChamCongNgay.vue`, `DaiLogNgayCong.vue`, `HopThoaiNhapTay.vue` | 5C |
| `components/cham-cong/ImportChamCong.vue`, `BangLoiImport.vue` | Import |
| `components/cham-cong/FormGiaiTrinh.vue` | Giải trình |
| `components/cham-cong/bang-cong/BangCongThang.vue`, `KhoiDieuKienChot.vue`, `HopThoai{XacNhan,Chot,MoKhoa}BangCong.vue` | 5D |
| `composables/useCa.ts`, `useLichLamViec.ts`, `useChamCong.ts`, `useBangCong.ts` | Apollo, làm mới cache |
| `graphql/caLich/*.graphql`, `graphql/chamCong/*.graphql` | Document; type sinh bằng codegen |

- Mỗi tệp ≤ 300 dòng, không `any`.
- Dùng lại `WinButton`, `WinDialog`, `WinDrawer`, `WinDataTable`, `WinCursorPager`, `WinDatePicker`, `WinTimePicker`, `WinComboBox`, `WinBadge`, `WinInfoBar`, `WinFileUpload`, `WinCalendar`, `WinTabs`, `WinNumberBox`, `WinEmptyState`, `WinSkeleton` hiện có.
- Không thêm thư viện lưới / lịch ngoài.

## 6. i18n & mã thông báo

- **Khóa** theo không gian `ca.*`, `mauXoayVong.*`, `kip.*`, `dinhBien.*`, `lich.*`, `doiCa.*`, `chamCong.*` (gồm `chamCong.loiDong.L01..L07`), `giaiTrinh.*`, `bangCong.*`, `rangBuoc.RB01..RB11`. Khai báo đủ **vi / en / fr**.
- **Mã E / W / Q / N 8xxx**: xem [04 §8](04-thiet-ke-api.md#8-bảng-mã-lỗi--thông-báo-dải-8xxx). Bổ sung:

| Mã | vi |
|---|---|
| N8004 | Đã lưu ca {ma}. |
| N8005 | Đã lưu mẫu xoay vòng {ma}. |
| N8006 | Đã lưu kíp {ma}. |
| N8007 | Đã lưu định biên. |
| N8008 | Đã sinh {n} dòng lịch. |
| N8009 | Đã lưu {n} ô lịch; {m} ô không lưu được. |
| N8010 | Đã gửi đề nghị đổi ca tới {nv}. |
| N8011 | Đã đồng ý đổi ca. |
| N8012 | Đã duyệt đổi ca. |
| N8013 | Đã gửi giải trình ngày {ngay}. |
| N8014 | Đã ghi chấm công thủ công. |
| N8015 | Đã tính lại {n} ngày công. |
| N8016 | Đã mở khóa bảng công {thang}/{nam}. |
| Q8003 | Ngừng sử dụng ca {ma}? |
| Q8004 | Bỏ {n} thay đổi chưa lưu? |

- **Giờ / ngày** định dạng theo locale (`vi`: 24h). Tên thứ lấy theo locale.

## 7. Trạng thái rỗng / lỗi / tải
- **Lưới lịch rỗng**: vẫn vẽ cột ngày. Nếu bộ phận chưa có ca / mẫu ⇒ `WinEmptyState` "Bộ phận chưa có ca. Tạo ca trước khi xếp lịch." + nút (nếu có quyền).
- **Chấm công ngày rỗng**: "Chưa có dữ liệu chấm công cho ngày này. Import tệp chấm công." + nút (HR).
- **Đang tải**: skeleton lưới (hàng mờ); bảng công dùng skeleton bảng.
- **Lỗi nghiệp vụ**: theo mã, không hiện `message` thô (trừ `DU_LIEU_KHONG_HOP_LE`).
- **Xung đột `rowVersion`** khi lưu lịch: "Lịch vừa được người khác thay đổi". Tải lại vùng, giữ bản nháp ô không xung đột.
- **Rời trang khi còn bản nháp lịch**: hỏi Q8004.

## 8. Khả năng tiếp cận & đáp ứng
- **Lưới lịch**: `role="grid"`, ô `role="gridcell"` với `aria-label` "NV001 An, thứ Bảy 03/01, ca C, nháp, 1 vi phạm"; focus ô có viền accent `#0067C0`.
- **Dải thời gian** có văn bản thay thế (giờ bắt đầu – kết thúc).
- **< 640 px**:
  - Lưới lịch chuyển chế độ "một NV × danh sách ngày" (chọn NV) – chỉ xem / sửa từng ô.
  - Bảng công chuyển dạng thẻ NV.
- Tôn trọng `prefers-reduced-motion`: không hiệu ứng khi chuyển tháng.
