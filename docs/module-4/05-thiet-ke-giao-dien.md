# 05 – Thiết kế giao diện – Module 4

> Căn cứ: [01](01-dac-ta-yeu-cau.md), [04](04-thiet-ke-api.md) · Bắt buộc: skill `win11-fluent-ui`, quy tắc `frontend/.claude/rules/` (`ui-design.md`, `forms-state.md`, `graphql-client.md`, `i18n.md`) · Trạng thái: **chờ duyệt** · v0.13 (2026-12-24): thêm §3.12 Kỳ phép năm

## 1. Quy tắc tương tác (kế thừa D11 của M3)
- Thêm / sửa (loại nghỉ, ngày lễ, đơn nghỉ, phiếu OT, điều chỉnh số dư, nhập đầu kỳ): **trang riêng**.
- Drawer chỉ để **xem tóm tắt** (đơn, phiếu, số dư NV) – có nút "Mở chi tiết".
- Ngoại lệ có chủ đích: **đổi thời gian đơn chưa duyệt bằng kéo thả** trên Lịch nghỉ phép (§3.11), luôn kết thúc bằng hộp thoại xác nhận.
- Duyệt, từ chối, hủy, rút ngắn, đổi thời gian, xác nhận giờ, đổi nghỉ bù, chốt / mở kỳ, ngừng loại nghỉ, xóa ngày lễ: **hộp thoại**.
- Form gửi đơn và hàng chờ duyệt dùng được trên điện thoại (một cột, nút chạm ≥ 40 px).
- Nút chỉ hiện khi `thaoTac.*` của đơn = true (BE quyết định); BE vẫn kiểm lại.

## 2. Sitemap & route

| Route | Tên route | Màn | Quyền / điều kiện | Đợt |
|---|---|---|---|---|
| `/don-tu/cau-hinh?tab=loai-nghi\|ngay-le\|dinh-muc\|ky-phep` | `don-tu.cau-hinh` | Cấu hình nghỉ phép (3 tab ở 4A; tab *Kỳ phép năm* ở 4B – v0.13) | `PHEP.QUAN_LY` | 4A / 4B |
| `/don-tu/cau-hinh/ky-phep/:nam/chot?buoc=chot-nam\|chot-ton` | `don-tu.cau-hinh.ky-phep.chot` | Xem trước & chốt kỳ phép năm (§3.12, v0.13) | `PHEP.QUAN_LY` | 4B |
| `/don-tu/cau-hinh/loai-nghi/tao`, `/:id/sua` | `…loai-nghi.tao/sua` | Form loại nghỉ | `PHEP.QUAN_LY` | 4A |
| `/don-tu/cau-hinh/ngay-le/tao`, `/:id/sua` | `…ngay-le.tao/sua` | Form ngày lễ | `PHEP.QUAN_LY` | 4A |
| `/don-tu/lich-nghi-tuan` | `don-tu.lich-nghi-tuan` | Lưới NV xoay ca × ngày, bấm ô để đổi nghỉ / làm | `DON.DUYET` | 4A |
| `/ca-nhan/don?tab=nghi-phep\|tang-ca\|so-du` | `ca-nhan.don` | Đơn của tôi (thẻ số dư trên cùng) | Có `nhanVienId` | 4B–4D |
| `/don-tu/so-du` | `don-tu.so-du` | Số dư NV (bảng) + drawer | `DON.XEM` B / T | 4B |
| `/don-tu/so-du/:nhanVienId` | `don-tu.so-du.chi-tiet` | Số dư + sổ bút toán một NV | `DON.XEM` | 4B |
| `/don-tu/so-du/dieu-chinh` | `don-tu.so-du.dieu-chinh` | Form điều chỉnh | `PHEP.QUAN_LY` | 4B |
| `/don-tu/so-du/nhap-dau-ky` | `don-tu.so-du.nhap-dau-ky` | Tải mẫu, tải tệp, báo lỗi dòng | `PHEP.QUAN_LY` | 4B |
| `/ca-nhan/don/nghi-phep/tao` | `ca-nhan.don.nghi-phep.tao` | Gửi đơn nghỉ | `DON.TAO` | 4C |
| `/don-tu/nghi-phep` | `don-tu.nghi-phep` | Danh sách đơn nghỉ + drawer | `DON.XEM` B / T | 4C |
| `/don-tu/nghi-phep/tao` | `don-tu.nghi-phep.tao` | Đơn hộ (cùng component form, có chọn NV) | `DON.TAO` T | 4C |
| `/don-tu/nghi-phep/:id` | `don-tu.nghi-phep.chi-tiet` | Chi tiết đơn | `DON.XEM` | 4C |
| `/don-tu/duyet?loai=nghi-phep\|tang-ca` | `don-tu.duyet` | Hộp duyệt (chọn nhiều, duyệt nhanh) | `DON.DUYET` / `DUYET_CAP2` | 4C |
| `/don-tu/tang-ca` | `don-tu.tang-ca` | Danh sách phiếu OT + drawer | `DON.XEM` B / T | 4D |
| `/don-tu/tang-ca/tao`, `/ca-nhan/don/tang-ca/tao` | `…tang-ca.tao` | Form phiếu OT (TBP nhiều NV / NV tự đăng ký) | `DON.TAO` | 4D |
| `/don-tu/tang-ca/:id` | `don-tu.tang-ca.chi-tiet` | Chi tiết phiếu, phân đoạn | `DON.XEM` | 4D |
| `/don-tu/bao-cao-ot` | `don-tu.bao-cao-ot` | Báo cáo giờ OT | `DON.XEM` B / T | 4D |
| `/don-tu/lich-nghi?cheDo=gantt\|danh-sach&tu=&den=` | `don-tu.lich-nghi` | **Lịch nghỉ phép** – Gantt NV × ngày / danh sách theo tuần; đổi thời gian đơn chưa duyệt (§3.11) | `DON.XEM` B / T | 4C |
| `/ca-nhan/don?tab=lich` | `ca-nhan.don` | Tab *Lịch* trong Đơn của tôi – cùng component, chỉ hàng của chính mình | Có `nhanVienId` | 4C |
| `/don-tu/ky?nam=&thang=` | `don-tu.ky` | Chốt kỳ & tổng hợp tháng | `DON.XEM` T (nút chốt: `BANG_CONG.CHOT`) | 4E |

**Menu** (`frontend/src/config/menu.ts`, nhóm `don-tu`): Duyệt đơn · Lịch nghỉ phép · Đơn nghỉ · Tăng ca · Số dư nghỉ · Lịch nghỉ tuần · Chốt kỳ & tổng hợp · Báo cáo OT · Cấu hình nghỉ phép. Nhóm cá nhân: `ca-nhan.don` chuyển `san-sang`. Đồng thời đổi `moc` các mục ca / chấm công sang `M5`, lương `M6`, BH / thuế `M7` (thêm `'M7'` vào `MocTrienKhai`) – xem nợ kỹ thuật TIEN_DO.

## 3. Wireframe

### 3.1 Đơn của tôi (`/ca-nhan/don`)
```text
┌ Đơn của tôi ───────────────────────────────── [+ Gửi đơn nghỉ] [+ Đăng ký tăng ca] ┐
│ ┌ Phép năm 2027 ───────┐ ┌ Phép tồn 2026 ──────┐ ┌ Nghỉ bù ──────────────────────┐ │
│ │ Còn 9,5 / 13 ngày     │ │ 2 ngày · hết 31/03   │ │ 6 giờ còn · 4 giờ dự kiến     │ │
│ │ Chờ duyệt 1           │ │                      │ │ 2 giờ hết hạn 15/02           │ │
│ └───────────────────────┘ └──────────────────────┘ └───────────────────────────────┘ │
│ [Đơn nghỉ] [Tăng ca] [Số dư & sổ bút toán]                                         │
│ Loại           Từ – đến          Số ngày  Trạng thái        Gửi lúc      ⋯         │
│ Phép năm       30/03 – 02/04     4        ● Chờ duyệt       25/03 09:12  Hủy        │
│ Ốm đau         12/02 (sáng)      0,5      ● Đã duyệt        12/02 07:40  Bổ sung giấy│
└─────────────────────────────────────────────────────────────────────────────────────┘
```

### 3.2 Gửi đơn nghỉ
```text
┌ Gửi đơn nghỉ ──────────────────────────────────────────────────────────────┐
│ (HR) Nhân viên   [Tìm NV…                     ]                            │
│ Loại nghỉ        [Phép năm                  ▾]  Đơn vị: nửa ngày · trừ phép │
│ Từ ngày [30/03/2027] [Cả ngày ▾]   Đến ngày [02/04/2027] [Cả ngày ▾]        │
│ Lý do            [                                                       ]  │
│ Giấy tờ          [Chọn tệp]  (không bắt buộc, bổ sung sau được)             │
│ ┌ Xem trước ──────────────────────────────────────────────────────────────┐ │
│ │ T2 30/03  1   tồn 2026      │ T5 02/04  1   phép 2027                  │ │
│ │ T3 31/03  1   tồn 2026      │ T7 03/04  –   nghỉ tuần                  │ │
│ │ T4 01/04  1   phép 2027     │                                          │ │
│ │ Tổng 4 ngày · Còn lại sau đơn 5,5 · Duyệt: TBP                          │ │
│ │ ⚠ W7005 Phép tồn 2026 hết hạn 31/03                                    │ │
│ └─────────────────────────────────────────────────────────────────────────┘ │
│                                                     [Hủy]  [Gửi đơn]       │
└────────────────────────────────────────────────────────────────────────────┘
```
- Xem trước gọi `tinhSoNgayNghi` khi loại / ngày / buổi thay đổi (debounce 300 ms). `loi` của xem trước hiện ngay dưới khối, nút Gửi bị khóa.
- Loại nghỉ bù: thay "buổi" bằng "Số giờ", xem trước liệt kê nguồn nghỉ bù và hạn.
- Đơn hồi tố: trường Lý do chuyển bắt buộc, hiện W7002.

### 3.3 Hộp duyệt (`/don-tu/duyet`)
```text
┌ Duyệt đơn ─────────────── [Nghỉ phép 5] [Tăng ca 3]   Bộ phận [Tất cả ▾]       ┐
│ ☐  NV               Loại / thời gian            Số lượng  Cấp   Ghi chú        │
│ ☐  Trần B (FO)      Phép năm 30/03–02/04        4 ngày    1     còn 9,5 → 5,5   │
│ ☐  Lê C (FB)        OT 31/12 22:00–06:00        8 giờ     2     ⚠ 36/40 h tháng │
│ ☐  Phạm D (HK)      Ốm đau 12/02 sáng           0,5       1     📎 giấy ốm     │
│                                       [Từ chối…]  [Duyệt đã chọn (2)]          │
└────────────────────────────────────────────────────────────────────────────────┘
```
- Bấm dòng ⇒ drawer tóm tắt (lịch sử, số dư, phân đoạn OT). Từ chối mở hộp thoại nhập lý do (Q7003).
- Duyệt nhiều: kết quả từng dòng (✓ / mã lỗi) hiện tại chỗ, dòng thành công biến mất.

### 3.4 Phiếu OT (TBP)
```text
┌ Lập phiếu tăng ca ─────────────────────────────────────────────────────────┐
│ Nhân viên   [Lê C ×] [Ngô E ×] [+ thêm]           ☐ Làm lễ trong ca         │
│ Ngày OT [31/12/2026]  Từ [22:00]  Đến [06:00]  (sang 01/01/2027)            │
│ Hình thức bù  (•) Trả tiền  ( ) Nghỉ bù        Lý do [Tiệc tất niên      ]  │
│ ┌ Xem trước – Lê C ───────────────────────────────────────────────────────┐ │
│ │ 31/12 22:00–24:00  Ngày thường · đêm   2h × 210% … (*)                 │ │
│ │ 01/01 00:00–06:00  Ngày lễ · đêm       6h × 390%                        │ │
│ │ Tháng 12: 34 / 40 h ▓▓▓▓▓▓▓▓░  ·  Tháng 01: 6 / 40 h  ·  Năm: 150 / 200 │ │
│ │ ⚠ W7001 ≥ 80% trần tháng – cần GM duyệt                                │ │
│ └─────────────────────────────────────────────────────────────────────────┘ │
│ (*) hệ số đêm ngày thường phụ thuộc đã có OT ban ngày cùng ngày                │
│                                                        [Hủy] [Lập phiếu]   │
└────────────────────────────────────────────────────────────────────────────┘
```
- Mỗi NV một khối xem trước (thu gọn được); NV lỗi tô đỏ, nút Lập phiếu khóa đến khi bỏ NV đó hoặc sửa giờ.
- Thanh trần dùng màu trạng thái Fluent: < 80% trung tính, 80–100% cảnh báo.

### 3.5 Chi tiết phiếu OT – xác nhận giờ
Bảng phân đoạn (ngày lịch, loại ngày, đêm, giờ, hệ số, giờ × hệ số), dòng tổng. Nút **Xác nhận giờ** mở hộp thoại hai ô giờ thực tế (mặc định = giờ duyệt) và xem trước phân đoạn mới. Phiếu chọn nghỉ bù hiện "Sẽ cộng X giờ nghỉ bù, hạn …".

### 3.6 Số dư NV & sổ bút toán
Bảng: NV, bộ phận, định mức, đã dùng, chờ duyệt, còn lại, tồn năm trước (hạn), nghỉ bù còn / sắp hết. Bộ lọc nhanh "Sắp mất phép tồn" (tháng 2–3), "Nghỉ bù sắp hết hạn". Trang chi tiết: thẻ số dư + bảng bút toán (ngày, loại bút toán, quỹ, năm phép, số lượng ±, hạn, nguồn – liên kết đơn / phiếu, người tạo, ghi chú). Nút "Điều chỉnh" (HR) mở trang điều chỉnh có NV điền sẵn.

### 3.7 Lịch nghỉ tuần (TBP)
Lưới NV xoay ca × 14 ngày (cuộn tuần). Ô: "Làm" / "Nghỉ tuần" (quy ước: nhạt; khai báo: đậm) / "Lễ" (khóa). Bấm ô đổi trạng thái, nút **Lưu** gửi `khaiBaoNgayNghiTuan` theo NV. Ngày thuộc kỳ chốt bị khóa.

### 3.8 Chốt kỳ & tổng hợp tháng
```text
┌ Kỳ đơn từ  [◀ 12/2026 ▶]   Trạng thái: ● Mở                              ┐
│ Còn 2 đơn chờ duyệt · 3 phiếu OT chưa xác nhận giờ · 1 đơn thiếu giấy tờ │
│                                    [Xuất Excel]  [Chốt kỳ]  (khóa nếu còn việc dở) │
│ NV        Phép  Ốm  KL  ...  OT thường  OT nghỉ tuần  OT lễ  OT đêm  Bù quy đổi  Chênh │
└──────────────────────────────────────────────────────────────────────────┘
```
Các con số "việc dở" là liên kết sang danh sách đã lọc. Kỳ mở ⇒ nhãn "Tạm tính" trên bảng.

### 3.9 Cấu hình nghỉ phép
- Tab **Loại nghỉ**: bảng (mã, tên, nhóm, trả lương, đơn vị, giới hạn, cấp 2 >, trạng thái); thêm / sửa trang riêng; ngừng bằng hộp thoại (Q7006).
- Tab **Ngày lễ**: chọn năm; bảng (ngày, thứ, tên, loại); W7008 hiện thành gợi ý "Thêm ngày nghỉ bù lễ T2 dd/MM" một chạm.
- Tab **Định mức**: bảng chức danh × số ngày cơ bản (sửa tại chỗ, lưu từng dòng); NV ghi đè quản lý ở trang số dư NV.
- Tab **Kỳ phép năm** *(v0.13)*: xem §3.12.

### 3.10 Dashboard
- Thẻ cá nhân: "Phép còn", "Nghỉ bù còn", dòng phụ "x giờ hết hạn trước dd/MM" (W7006).
- Hàng chờ duyệt: mục Nghỉ phép / Tăng ca với số lượng; mở `/don-tu/duyet?loai=…`.
- *(v0.13)* HR (`PHEP.QUAN_LY`): thẻ nhắc W7010 khi phép tồn quá hạn chưa chốt; mở tab Kỳ phép năm.

### 3.11 Lịch nghỉ phép – giao diện tổng quát (`/don-tu/lich-nghi`, tab *Lịch* trong Đơn của tôi) *(bổ sung 2026-12-24)*

Màn tổng quát cho biết **ai nghỉ ngày nào**. Có hai chế độ hiển thị trên cùng một bộ lọc. Người dùng **đổi được thời gian đơn chưa duyệt** ngay trên thẻ (FR-NP-11, FR-NP-12, BR-DN-14).

**Thanh công cụ (dùng chung hai chế độ)**
```text
┌ Lịch nghỉ phép ─────────────────────────────────────────────────────────────────────────┐
│ [◀] [Hôm nay] [▶]  Tháng 01/2027 ▾   Hiển thị: (Tuần) (•Tháng) (Quý)                     │
│ Bộ phận [Lễ tân ▾]  Loại nghỉ [Tất cả ▾]  Trạng thái [☑ Đã duyệt ☑ Chờ duyệt ☐ Từ chối/Hủy] │
│ Tìm NV [            ]                               Chế độ: [▤ Danh sách] [▥ Gantt]      │
└─────────────────────────────────────────────────────────────────────────────────────────┘
```
- Chế độ, khoảng thời gian và bộ lọc lưu trên URL (`?cheDo=gantt&tu=2027-01-01&den=2027-01-31&boPhanId=…`) để chia sẻ và quay lại được.
- Khoảng tối đa 93 ngày (Quý). Mặc định: tháng hiện tại, chế độ Gantt trên màn ≥ 1024 px, Danh sách trên màn nhỏ hơn.
- Mặc định chỉ hiện đơn *Đã duyệt* và *Chờ duyệt* (gồm Chờ GM duyệt). Đơn *Từ chối* / *Đã hủy* bật bằng bộ lọc, vẽ mờ, không kéo được.

**Chế độ Gantt** – mỗi hàng là một NV, mỗi cột là một ngày, mỗi thanh là một đơn
```text
                  T6 T7 CN T2 T3 T4 T5 T6 T7 CN T2 T3 T4 T5 T6 T7 CN T2 …
                  01 02 03 04 05 06 07 08 09 10 11 12 13 14 15 16 17 18
Nhân viên         LE ░░ ░░             ░░ ░░             ░░ ░░
Trần B   FO · XC  ▓▓ ▓▓ ██ ▓▓ ▓▓|          ┆╌╌╌╌╌╌╌╌╌╌╌┆                 ← ┆╌┆ chờ duyệt (kéo được)
                    Phép năm 4 ngày ✓        ⠿ Phép năm 3 · Chờ duyệt ⠿
Lê C     FO · XC        ░░             [██ Ốm đau ½ ✓]   ░░
Phạm D   FO · BO  ▓▓ ░░ ░░             ░░ ░░ ┆╌╌ KL 2 · Chờ GM ╌┆
──────────────────────────────────────────────────────────────────────────
Số người nghỉ      1  1  1  1  1  0  0  1  1  1  2  1  0  …            ← hàng tổng, ô ≥ ngưỡng tô cảnh báo
```
- **Nền cột**: ngày lễ (mọi loại) tô màu "lễ" có ghi tên khi rê chuột; T7 / CN tô nhạt ở hàng BO; ngày nghỉ tuần của NV xoay ca (quy ước hoặc khai báo) tô nhạt **theo từng hàng**; đường dọc "Hôm nay".
- **Thanh đơn**: màu theo nhóm loại nghỉ (phép năm, nghỉ bù, việc riêng, BHXH, không lương), luôn kèm chữ tên loại + số ngày / giờ (không chỉ dựa vào màu). Đơn nửa ngày vẽ nửa ô (sáng = nửa trái, chiều = nửa phải). Ngày lễ / nghỉ tuần nằm trong khoảng đơn vẽ gạch chéo nhẹ (không tính ngày).
  - *Đã duyệt*: nền đặc, biểu tượng ✓, không kéo được.
  - *Chờ duyệt* / *Chờ GM duyệt*: viền nét đứt, nền sọc nhạt, nhãn trạng thái; có tay kéo ⠿ hai đầu nếu `doiThoiGian = true`.
- **Bấm thanh** ⇒ drawer tóm tắt đơn (dùng lại `DrawerDon`). **Bấm ô trống** trên hàng của chính mình (hoặc của NV bất kỳ với HR) ⇒ mở trang gửi đơn điền sẵn ngày đó.
- **Cột trái cố định** (tên, bộ phận, nhóm lao động, phép còn lại); cuộn ngang theo ngày, cuộn dọc theo NV; tải NV theo trang 50 (`WinCursorPager` cuối danh sách).
- **Hàng tổng** "Số người nghỉ" theo ngày (đơn đã duyệt + chờ duyệt) giúp TBP thấy ngày thiếu người. Ngưỡng cảnh báo tạm dùng tỷ lệ NV bộ phận (tham số `LICH_NGHI_CANH_BAO_TY_LE`, mặc định 30%); khi M5 có định biên ca sẽ thay bằng định biên.

**Chế độ Danh sách**
```text
┌ Tuần 04/01 – 10/01/2027 ───────────────────────────────────────────────────────────────┐
│ NV            Bộ phận  Loại        Từ – đến                 Số ngày  Trạng thái    ⋯     │
│ Trần B        FO       Phép năm    T2 04/01 – T5 07/01      4        ● Đã duyệt          │
│ Phạm D        FO       Không lương T3 12/01 – T4 13/01      2        ● Chờ GM duyệt [Đổi thời gian] │
├ Tuần 11/01 – 17/01/2027 ───────────────────────────────────────────────────────────────┤
│ Trần B        FO       Phép năm    T4 13/01 – T6 15/01      3        ● Chờ duyệt  [Đổi thời gian] │
└─────────────────────────────────────────────────────────────────────────────────────────┘
```
- Nhóm theo **tuần của ngày bắt đầu**, sắp theo ngày bắt đầu rồi tên NV; đơn vắt qua nhiều tuần chỉ hiện ở tuần bắt đầu, kèm nhãn "→ dd/MM".
- Bấm dòng ⇒ drawer. Nút **Đổi thời gian** (chỉ đơn có `doiThoiGian = true`) mở hộp thoại đổi thời gian (dưới). Đây cũng là cách thay thế kéo thả cho bàn phím và điện thoại.
- Trên màn < 640 px dòng chuyển dạng thẻ.

**Đổi thời gian đơn chưa duyệt trên thẻ**

Ai được đổi (`DonNghiPhep.thaoTac.doiThoiGian`, BE quyết định – BR-DN-14):
- Người gửi (NV) hoặc người lập đơn hộ (HR), khi đơn ở *Chờ duyệt* hoặc *Chờ GM duyệt*.
- TBP / GM **không** đổi thay NV: họ từ chối hoặc duyệt. Đơn *Đã duyệt* dùng hủy / rút ngắn như cũ (§1).

Thao tác trên Gantt:
| Thao tác | Kết quả | Bước bắt dính |
|---|---|---|
| Kéo thân thẻ ⠿ | Dời cả đơn, giữ nguyên số ngày lịch của khoảng | Theo đơn vị của loại: ½ ngày (nửa ô) hoặc 1 ngày; nghỉ bù: 1 ngày (giữ số giờ) |
| Kéo mép trái / phải | Đổi ngày + buổi bắt đầu / kết thúc | Như trên; nghỉ bù **không** kéo mép (đổi giờ qua hộp thoại) |
| Bàn phím (thẻ đang chọn) | ← / → dời 1 bước; Shift + ← / → kéo mép phải; Alt + ← / → kéo mép trái; Enter xác nhận; Esc bỏ | – |

Luồng:
```mermaid
sequenceDiagram
  actor U as NV / HR
  participant G as GanttLichNghi
  participant API
  U->>G: kéo / thả thẻ chờ duyệt
  G->>G: vẽ thẻ "bóng" ở vị trí mới, giữ thẻ cũ mờ
  G->>API: tinhSoNgayNghi(donTuId, ngày & buổi mới)
  API-->>G: số ngày, số dư sau đổi, cấp duyệt, lỗi / cảnh báo
  alt có lỗi E7xxx
    G-->>U: thẻ trượt về vị trí cũ + thông báo mã lỗi
  else hợp lệ
    G-->>U: hộp thoại Q7009 (cũ → mới, số ngày, số dư, cảnh báo)
    U->>G: Xác nhận
    G->>API: doiThoiGianDonNghi(id, rowVersion, …)
    API-->>G: đơn mới (rowVersion mới) → cập nhật thẻ, N7020
  end
```
- Hộp thoại xác nhận (`HopThoaiDoiThoiGian`) cũng là hộp thoại của nút *Đổi thời gian*: hai ô ngày + buổi (nghỉ bù: thêm ô số giờ), khối xem trước dùng lại `XemTruocDonNghi`, nhãn "Thời gian cũ: …".
- Đơn *Chờ GM duyệt* khi đổi sẽ **quay về Chờ duyệt cấp 1** ⇒ hộp thoại hiện W7009 trước khi xác nhận.
- Không thả được vào ngày thuộc kỳ đã chốt (cột kỳ chốt có biểu tượng khóa; thả vào ⇒ E7005, trượt về). Khoảng mới không còn ngày làm việc ⇒ E7008. Chồng đơn khác ⇒ E7004 và tô đỏ thẻ bị chồng trong lúc kéo.
- Đang chờ phản hồi: thẻ hiện spinner nhỏ, các thẻ khác vẫn thao tác được; xung đột `rowVersion` ⇒ thông báo "Đơn vừa được người khác xử lý", tải lại hàng NV đó.
- Kéo thả chỉ bật với chuột / bút; trên màn cảm ứng dùng nút *Đổi thời gian* trong drawer để tránh kéo nhầm khi cuộn.

### 3.12 Kỳ phép năm *(v0.13 – 2026-12-24, [analyze/ky-phep-nam.md](analyze/ky-phep-nam.md))*

Tab **Kỳ phép năm** (thứ 4) trong Cấu hình nghỉ phép:
```text
┌ Kỳ phép năm ────────────────────────────────────────────────────────────────┐
│ Năm   Trạng thái      Hạn tồn     Số NV  Tồn chuyển  Quy đổi tiền  Chốt bởi   │
│ 2027  ● Mở            31/03/2028    –        –            –          –         │
│ 2026  ● Đã chốt năm   31/03/2027   142    386,5          –       hr01 05/01  [Chốt tồn] [Mở lại] │
│ 2025  ● Đã chốt tồn   31/03/2026   138    352,0        41,5      hr01 02/04  [Mở lại]          │
└──────────────────────────────────────────────────────────────────────────────┘
⚠ W7010 Phép tồn năm 2026 đã quá hạn 31/03/2027 nhưng chưa chốt.   (khi áp dụng)
```
- Nút theo trạng thái: `MO` ⇒ *Chốt năm* (khóa đến khi qua 31/12 và tháng 12 đã chốt công – tooltip nêu lý do), *Sửa hạn tồn*; `DA_CHOT_NAM` ⇒ *Chốt tồn* (khóa trước hạn tồn), *Mở lại*, *Sửa hạn tồn*; `DA_CHOT_TON` ⇒ *Mở lại*.
- *Chốt năm* / *Chốt tồn* mở **trang xem trước** `/don-tu/cau-hinh/ky-phep/:nam/chot?buoc=chot-nam|chot-ton` (khuôn `TrangFormCauHinh`): `WinDataTable` NV × số liệu (định mức, đã cấp, đã dùng, tồn chuyển; bước chốt tồn thêm tồn đã dùng, **sẽ quy đổi**), lọc bộ phận / tìm kiếm / "Chỉ NV gia hạn riêng" (badge *Gia hạn đến dd/MM*, bị bỏ qua), nút *Xuất Excel*. Khung "Trước khi lưu": tổng NV, tổng ngày; bước chốt tồn có `WinComboBox` **kỳ lương nhận** (kỳ đang mở). Nút *Chốt* ⇒ `WinDialog` Q7010 / Q7011 ⇒ N7022, quay về tab.
- *Mở lại*: `WinDialog` có ô lý do bắt buộc (E7026) ⇒ N7023. Kỳ lương đã khóa ⇒ E7030 trong `WinInfoBar` của hộp thoại.
- *Sửa hạn tồn*: `WinDialog` với `WinDatePicker` (> 31/12/N).

## 4. Badge trạng thái

| Trạng thái | Nhãn vi | Màu (token Fluent) |
|---|---|---|
| `CHO_DUYET` | Chờ duyệt | Cảnh báo (vàng) |
| `CHO_GM_DUYET` | Chờ GM duyệt | Cảnh báo đậm |
| `DA_DUYET` | Đã duyệt | Thành công |
| `TU_CHOI` | Từ chối | Nguy hiểm |
| `DA_HUY` | Đã hủy | Trung tính |
| Phiếu `DA_DUYET` + chưa xác nhận | Chờ xác nhận giờ | Thông tin (xanh) |
| Kỳ `MO` / `DA_CHOT_CONG` / `DA_KHOA` | Mở / Đã chốt / Đã khóa lương | Thông tin / Thành công / Trung tính |
| Kỳ phép năm `MO` / `DA_CHOT_NAM` / `DA_CHOT_TON` *(v0.13)* | Mở / Đã chốt năm / Đã chốt tồn | Thông tin / Cảnh báo / Thành công |

## 5. Thành phần FE

| Thành phần | Vai trò |
|---|---|
| `components/don-tu/FormDonNghi.vue` | Form gửi đơn (NV / đơn hộ), khối xem trước |
| `components/don-tu/XemTruocDonNghi.vue` | Lưới ngày, phân bổ quỹ, cảnh báo |
| `components/don-tu/FormPhieuOT.vue`, `XemTruocPhanDoan.vue`, `ThanhTranOT.vue` | Phiếu OT, phân đoạn, thanh trần |
| `components/don-tu/BangPhanDoanOT.vue` | Bảng đoạn (dùng ở chi tiết, drawer, hộp thoại xác nhận) |
| `components/don-tu/DrawerDon.vue` | Tóm tắt đơn / phiếu |
| `components/don-tu/HopThoai{Duyet,TuChoi,Huy,RutNgan,XacNhanGio,ChotKy}.vue` | Hộp thoại thao tác |
| `components/don-tu/lich-nghi/LichNghiPhep.vue` | Trang / tab: thanh công cụ, đồng bộ URL, chuyển chế độ |
| `components/don-tu/lich-nghi/GanttLichNghi.vue` | Lưới NV × ngày (CSS grid, cột trái cố định, nền lễ / nghỉ tuần theo hàng, hàng tổng) |
| `components/don-tu/lich-nghi/TheDonGantt.vue` | Thanh đơn: trạng thái, tay kéo, kéo thả bằng Pointer Events + bàn phím, bắt dính ½ / 1 ngày |
| `components/don-tu/lich-nghi/DanhSachLichNghi.vue` | Chế độ danh sách nhóm theo tuần |
| `components/don-tu/HopThoaiDoiThoiGian.vue` | Hộp thoại đổi thời gian (dùng chung kéo thả và nút) |
| `composables/useKeoThaDon.ts` | Toán quy đổi px ↔ ngày / buổi, trạng thái kéo, gọi xem trước |
| `components/don-tu/TheSoDu.vue` | Thẻ số dư (Đơn của tôi, Dashboard, chi tiết NV) |
| `components/don-tu/BangButToan.vue` | Sổ bút toán |
| `components/don-tu/LuoiNghiTuan.vue` | Lưới khai báo ngày nghỉ tuần |
| `components/don-tu/cau-hinh/TabKyPhepNam.vue`, `views/don-tu/ChotKyPhepView.vue` *(v0.13)* | Tab kỳ phép năm, trang xem trước & chốt |
| `composables/useDonTu.ts`, `useSoDuNghi.ts`, `usePhieuOT.ts` | Gọi GraphQL (Apollo), làm mới cache sau mutation |
| `graphql/donTu/*.graphql` | Document; type sinh bằng codegen |

Mỗi tệp ≤ 300 dòng, không `any`; dùng lại `WinButton`, `WinDialog`, `WinDrawer`, `WinDataTable`, `WinCursorPager`, `WinDatePicker`, `WinComboBox`, `WinBadge`, `WinInfoBar`, `WinFileUpload` hiện có. Chưa có ô chọn giờ ⇒ thêm `WinTimePicker` (24h, bước 15 phút) vào `components/ui` theo skill `win11-fluent-ui`.

## 6. i18n & mã thông báo

Khóa nhãn theo không gian `donTu.*`, `nghiPhep.*`, `tangCa.*`, `soDu.*`, `kyDonTu.*`, `loaiNghi.{MA}` (tên loại nghỉ seed), khai báo đủ **vi / en / fr**. Mã lỗi E7001–E7026, E7029–E7032 (v0.13) và W7001–W7010: [04 §8](04-thiet-ke-api.md#8-bảng-mã-lỗi). Bổ sung:

| Mã | vi |
|---|---|
| N7001 | Đã gửi đơn nghỉ {loai} từ {tu} đến {den}. |
| N7002 | Đã duyệt đơn. |
| N7003 | Đã duyệt {n} đơn; {m} đơn không duyệt được. |
| N7004 | Đã từ chối đơn. |
| N7005 | Đã hủy đơn. |
| N7006 | Đã rút ngắn đơn đến {ngay}. |
| N7007 | Đã lập {n} phiếu tăng ca. |
| N7008 | Đã xác nhận {gio} giờ tăng ca. |
| N7009 | Đã chuyển phiếu sang nghỉ bù. |
| N7010 | Đã lưu loại nghỉ {ma}. |
| N7011 | Đã lưu ngày lễ {ngay}. |
| N7012 | Đã chốt kỳ {thang}/{nam}. |
| N7013 | Đã mở khóa kỳ {thang}/{nam}. |
| N7014 | Đã điều chỉnh số dư {nv}. |
| N7015 | Đã nhập số dư đầu kỳ cho {n} nhân viên. |
| N7016 | Đã cấp phép năm {nam} cho {n} nhân viên. |
| N7017 | Đã lưu định mức phép. |
| N7018 | Đã lưu lịch nghỉ tuần. |
| N7019 | Đã bổ sung giấy tờ. |
| N7020 | Đã đổi thời gian đơn sang {tu} – {den}. |
| Q7001 | Gửi đơn này? Đơn có cảnh báo: {canhBao}. |
| Q7002 | Hủy đơn {ma}? Số dư đã giữ sẽ được hoàn lại. |
| Q7003 | Từ chối đơn của {nv}? Nhập lý do. |
| Q7004 | Chốt kỳ {thang}/{nam}? Sau khi chốt không gửi, duyệt hay hủy đơn trong kỳ. |
| Q7005 | Mở khóa kỳ {thang}/{nam}? Nhập lý do. |
| Q7006 | Ngừng sử dụng loại nghỉ {ma}? Đơn đã gửi không bị ảnh hưởng. |
| Q7007 | Xóa ngày lễ {ngay}? |
| Q7008 | Rút ngắn đơn đến {ngay}? Ngày bỏ đi sẽ được hoàn số dư. |
| Q7009 | Đổi thời gian đơn {loai} từ {tuCu}–{denCu} sang {tuMoi}–{denMoi} ({soNgay} ngày)? |
| N7022 *(v0.13)* | Đã chốt {buoc} kỳ phép năm {nam}. |
| N7023 *(v0.13)* | Đã mở lại kỳ phép năm {nam}. |
| Q7010 *(v0.13)* | Chốt năm phép {nam} cho {soNv} nhân viên? Sau khi chốt không điều chỉnh số dư năm này được. |
| Q7011 *(v0.13)* | Quy đổi {soNgay} ngày phép tồn năm {nam} của {soNv} nhân viên vào kỳ lương {ky}? |

Bản en / fr soạn cùng lúc triển khai, kiểm bằng test i18n hiện có (đủ khóa cho 3 ngôn ngữ).

## 7. Trạng thái rỗng / lỗi / tải
- Lịch nghỉ phép rỗng: "Không có ai nghỉ trong khoảng này." (vẫn vẽ lưới ngày, lễ).
- Rỗng: "Bạn chưa có đơn nào. Gửi đơn nghỉ đầu tiên." kèm nút; hộp duyệt rỗng: "Không còn đơn chờ bạn duyệt."
- Đang tải: skeleton bảng / thẻ; xem trước hiện spinner nhỏ trong khối, không khóa cả form.
- Lỗi mạng: thông báo E0xxx chung + nút thử lại. Lỗi nghiệp vụ hiện theo mã, không hiện `message` thô trừ `DU_LIEU_KHONG_HOP_LE`.
- Xung đột `rowVersion`: thông báo "Đơn vừa được người khác xử lý", tự tải lại đơn.

## 8. Khả năng tiếp cận & đáp ứng
- Ô ngày / giờ có nhãn và định dạng theo locale; xem trước có `aria-live="polite"`.
- Màu badge luôn kèm chữ; thanh trần có nhãn số.
- < 640 px: bảng chuyển dạng thẻ; hộp duyệt chọn từng đơn, nút cố định đáy.
