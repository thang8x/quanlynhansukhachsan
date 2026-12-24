# 02 – Thiết kế nghiệp vụ – Module 3

> Đầu vào: [01-dac-ta-yeu-cau.md](01-dac-ta-yeu-cau.md) · Dữ liệu: [03](03-thiet-ke-csdl.md) · API: [04](04-thiet-ke-api.md)

## 1. Bức tranh tổng thể

```mermaid
flowchart LR
    TD[Tiếp nhận ứng viên<br/>M2] -->|HĐ nháp| HD
    HR([HR lập HĐ]) --> HD[Hợp đồng]
    HD -->|trình| GM{{GM duyệt}}
    GM -->|duyệt| IN[In trình ký<br/>mẫu .docx + người ký]
    GM -->|trả lại| HD
    IN --> KY[/Ký giấy/]
    KY --> SC[HR xác nhận đã ký<br/>lần in + ngày ký thực tế]
    SC --> KH[Kích hoạt]
    KH --> NV[Hồ sơ NV<br/>chức danh, ChinhThuc]
    KH --> BH[Biến động BHXH]
    KH --> LG[Lương áp dụng<br/>vw_LuongApDung → M5]
    QD[QĐ M2<br/>thay đổi lương, bổ nhiệm…] -->|phụ lục ChoKy| PL[Phụ lục]
    PL --> IN
    QDT[QĐ thôi việc] -->|chấm dứt| HD
```

> 2026-12-23 – bản cơ bản 3C (PRD v0.8): **không tải bản scan** (tạm hoãn); xác nhận đã ký chỉ ghi lần in đã ký + ngày ký thực tế. Nhập HĐ đã ký (FR-HD-10) hoãn.

## 2. Máy trạng thái hợp đồng

Giá trị enum giữ nguyên 1–4 và nối thêm 5–8 (D1).

```mermaid
stateDiagram-v2
    [*] --> Nhap: tao / nhap tu tuyen dung
    Nhap --> ChoDuyet: TrinhDuyet
    ChoDuyet --> Nhap: TraLai (ly do)
    ChoDuyet --> ChoKy: Duyet (GM)
    ChoKy --> Nhap: ThuHoi (vo hieu ban in)
    ChoKy --> DaKy: XacNhanDaKy (lan in + ngay ky), ngay hieu luc > hom nay
    ChoKy --> HieuLuc: XacNhanDaKy, ngay hieu luc <= hom nay
    DaKy --> HieuLuc: KichHoat (job / HR)
    HieuLuc --> HetHan: job, qua ngay het han
    HieuLuc --> ChamDut: ChamDut / QĐ thoi viec / HĐ thay the hieu luc
    Nhap --> DaHuy: Huy
    ChoDuyet --> DaHuy: Huy
    ChoKy --> DaHuy: Huy
    DaKy --> DaHuy: Huy (ly do)
    [*] --> HieuLuc: NhapHopDongDaKy (FR-HD-10)
    HetHan --> [*]
    ChamDut --> [*]
    DaHuy --> [*]
```

| Hành động (`HanhDongHopDong`) | Từ | Đến | Người | Điều kiện / tác dụng phụ |
|---|---|---|---|---|
| `CapNhat` 1 | Nhap | Nhap | HR | BR-31…37 |
| `TrinhDuyet` 2 | Nhap | ChoDuyet | HR | Kiểm lại BR; xóa lý do trả lại cũ |
| `Duyet` 3 | ChoDuyet | ChoKy | GM (`HOP_DONG.DUYET`) | Ghi `NguoiDuyetId`, `NgayDuyet` |
| `TraLai` 4 | ChoDuyet | Nhap | GM | Bắt buộc lý do |
| `ThuHoi` 5 | ChoKy | Nhap | HR | Mọi `LichSuInVanBan` của HĐ → `ConHieuLuc = false` |
| `InTrinhKy` 6 | ChoKy, DaKy, HieuLuc | (giữ) | HR | Ghi lịch sử in; ở `DaKy`/`HieuLuc` chỉ tải lại bản đã in |
| `XacNhanDaKy` 7 | ChoKy | DaKy / HieuLuc | HR | Lần in đã ký (mặc định lần in mới nhất còn hiệu lực), ngày ký thực tế trong [ngày duyệt, hôm nay] (`NGAY_KY_KHONG_HOP_LE`); ký trễ hơn ngày hiệu lực ⇒ cảnh báo W6010; ⇒ `KichHoat` nếu đến ngày – kích hoạt lỗi thì giữ `DaKy` + W6011 (bản cơ bản 3C: chưa có scan) |
| `KichHoat` 8 | DaKy | HieuLuc | Job / HR | Giao dịch §5 |
| `ChamDut` 9 | HieuLuc | ChamDut | HR / QĐ thôi việc / HĐ thay thế | §8 |
| `HetHan` 10 | HieuLuc | HetHan | Job | §9 |
| `Huy` 11 | Nhap, ChoDuyet, ChoKy, DaKy | DaHuy | HR | Lý do; bản in vô hiệu |
| `TaiKy` 12 | HieuLuc, HetHan | (tạo HĐ mới) | HR | FR-HD-13 |

Triển khai bằng `MayTrangThai<TrangThaiHopDong, HanhDongHopDong>` như M2 (`MayTrangThaiTuyenDung`) ⇒ chuyển sai trả `CHUYEN_TRANG_THAI_KHONG_HOP_LE`. Query trả `hanhDongDuocPhep` = giao giữa bảng trên và quyền người gọi.

## 3. Lập & duyệt hợp đồng

```mermaid
sequenceDiagram
    actor HR
    participant FE as Trang lập HĐ
    participant S as HopDongService
    participant DB
    actor GM
    HR->>FE: mở /hop-dong/tao?nhanVienId=…
    FE->>S: goiYHopDong(nhanVienId)
    S-->>FE: loại gợi ý, HĐ trước, số lần XĐTH, chức danh/bộ phận, lương gợi ý (CB, HQ, BH, phụ cấp), tối thiểu vùng (tháng, giờ)
    HR->>FE: nhập & Lưu
    FE->>S: taoHopDongLaoDong(input)
    S->>S: BR-31…36, BR-45 (thời hạn, thử việc 1 lần/chức danh, 85% lương thỏa thuận, tối thiểu vùng, chồng thời gian, XĐTH)
    S->>DB: HopDong(Nhap) + HopDongPhuCap + LichSuXuLy(CapNhat, từ null)
    S-->>FE: KetQuaLuuHopDong { hopDong, canhBao[] } (vd W6002)
    HR->>S: trinhDuyetHopDong(id, rowVersion)
    S->>DB: ChoDuyet
    GM->>S: duyetHopDong(id) / traLaiHopDong(id, lyDo)
    S->>DB: ChoKy (NguoiDuyet, NgayDuyet) | Nhap (LyDoTraLai)
```

**Gợi ý loại HĐ** (`goiYHopDong`):
1. NV chưa từng có HĐ và trạng thái `ThuViec` ⇒ Thử việc.
2. HĐ hiện hành là thử việc ⇒ XĐTH (hoặc KXĐTH theo lựa chọn).
3. Đếm XĐTH liên tiếp theo chuỗi `HopDongTruocId` (dừng khi gặp loại khác hoặc khoảng nghỉ > 0 ngày): `< HD_XDTH_SO_LAN_TOI_DA` ⇒ XĐTH; bằng ⇒ **KXĐTH, khóa XĐTH**.
4. Thời vụ không tính vào chuỗi.

**Gợi ý lương** (3B): nếu có HĐ hiện hành ⇒ chép lương cơ bản, lương hiệu quả, lương đóng BH, phụ cấp của HĐ đó (`luongCoBanGoiY`, `luongHieuQuaGoiY`, `luongDongBaoHiemGoiY`, `phuCapGoiY`); từ 3D đọc lương **áp dụng** (gồm phụ lục). Kèm `mucToiThieuVung` (tháng) và `mucGioToiThieuVung`.

**Số HĐ**: `IMaTuSinhService` với mẫu tham số `HD_DINH_DANG_SO` (mặc định `HD-{yyyy}-{00000}`), sinh khi **tạo nháp**; `{yyyy}` = **năm tạo nháp**, bộ đếm đánh số lại mỗi năm; số không tái sử dụng khi xóa / hủy (chấp nhận lỗ số) – chốt 2026-12-23 (PRD §11.1 #22).

**HĐ thay thế / kế tiếp**: chỉ khai báo bằng `HopDongTruocId`. Nếu thời hạn HĐ mới giao HĐ `HieuLuc`/`DaKy` khác thì chỉ hợp lệ khi `HopDongTruocId` = **chính HĐ bị giao** (thay thế); có `HopDongTruocId` ⇒ `NguonTao = TaiKy`.

**Lương thỏa thuận** (BR-45): lương thỏa thuận = lương cơ bản + lương hiệu quả. Kiểm 85% (BR-32) so (CB + HQ) của HĐ thử việc với `LuongChinhThucDuKien` (= lương thỏa thuận chính thức dự kiến). Lương đóng BH mặc định = lương cơ bản, không gồm lương hiệu quả; lương đóng BH > lương CB + phụ cấp tính BH ⇒ cảnh báo W6002 (không chặn). HĐ `TheoGio` vẫn có lương hiệu quả (mức tháng).

**Trình – duyệt** (3B): trình duyệt kiểm lại toàn bộ BR; GM duyệt **không** kiểm lại BR và không chặn người lập tự duyệt; trả lại / hủy bắt buộc lý do (`THIEU_LY_DO`). Thu hồi về nháp xóa `NguoiDuyetId`/`NgayDuyet` trên HĐ (lịch sử xử lý giữ nguyên); 3B chỉ đổi trạng thái – vô hiệu bản in ở 3C.

## 4. Mẫu văn bản & trộn dữ liệu

### 4.1 Tải mẫu

```mermaid
flowchart TD
    A[HR chọn .docx] --> B{đuôi .docx,<br/>≤ dung lượng?}
    B -- không --> E1[E: MAU_KHONG_PHAI_DOCX / TEP_QUA_LON]
    B -- có --> C[Mở bằng OpenXML]
    C -- lỗi --> E2[E: MAU_KHONG_DOC_DUOC]
    C --> D[Chuẩn hóa run: gộp text các run<br/>trong đoạn có '{{' giữ định dạng run đầu]
    D --> F[Quét {{...}}: trường, vòng lặp, điều kiện]
    F --> G{vòng lặp / điều kiện<br/>đóng mở đúng?}
    G -- không --> E3[E: MAU_VONG_LAP_KHONG_HOP_LE]
    G -- có --> H[Đối chiếu danh mục trường]
    H --> I[Lưu tệp chuẩn hóa + phiên bản mới<br/>DanhSachTruong JSON]
    I --> J[Trả: trường hợp lệ, trường lạ → W6003]
```

**Cú pháp trường trộn** (chi tiết danh mục: [04 §7](04-thiet-ke-api.md#7-danh-mục-trường-trộn)):

| Cú pháp | Ý nghĩa |
|---|---|
| `{{NLD.HoTen}}` | Giá trị đơn, đã định dạng (ngày, tiền theo vi-VN) |
| `{{HD.LuongCoBan:chu}}` | Bộ định dạng: `:chu` (số tiền bằng chữ), `:ngay-dai` ("ngày 05 tháng 01 năm 2027"), `:hoa` (IN HOA) |
| `{{#PhuCap}} … {{/PhuCap}}` | Lặp; đặt trong **một dòng bảng** ⇒ nhân dòng bảng; trong đoạn ⇒ nhân đoạn |
| `{{?HD.NgayHetHan}} … {{/HD.NgayHetHan}}` | Chỉ hiện khi trường có giá trị (vd câu "đến ngày …" cho XĐTH) |

### 4.2 Trộn (dùng cho in & xem trước)
1. Lấy **ảnh chụp dữ liệu** (`DuLieuTron`) tại thời điểm in: đơn vị, người ký, NLĐ, HĐ, lương & phụ cấp đang trong HĐ / phụ lục, phụ lục (nếu in phụ lục).
2. Kiểm tra **trường bắt buộc** của mẫu (danh mục đánh dấu bắt buộc: `NLD.HoTen`, `NLD.SoCCCD`, `NLD.NgaySinh`, `NLD.DiaChiThuongTru`, `HD.So`, `NguoiKy.HoTen`, `NguoiKy.ChucVu`) có giá trị ⇒ thiếu: `THIEU_DU_LIEU_IN` + danh sách.
3. Mở bản sao phiên bản mẫu, thay trường, mở vòng lặp, áp điều kiện.
4. Chèn chân trang hệ thống (FR-IN-02); xem trước ⇒ thêm watermark "BẢN XEM TRƯỚC".
5. Xuất .docx; nếu yêu cầu .pdf và có `InVanBan:BoChuyenPdf` ⇒ gọi LibreOffice headless (timeout), lỗi ⇒ `KHONG_CHUYEN_DUOC_PDF` (vẫn trả .docx).

## 5. In trình ký → xác nhận đã ký → kích hoạt

```mermaid
sequenceDiagram
    actor HR
    participant FE as Trang in trình ký
    participant S as InVanBanService
    participant T as Lưu trữ tệp
    participant DB
    HR->>FE: /hop-dong/:id/in
    FE->>S: thongTinIn(hopDongId) → mẫu mặc định, người ký mặc định, trường thiếu
    HR->>FE: chọn mẫu, người ký, định dạng → "In trình ký"
    FE->>S: inTrinhKyHopDong(id, mauId, nguoiKyId, dinhDang)
    S->>S: trạng thái ∈ {ChoKy}, người ký còn hiệu lực, dữ liệu đủ
    S->>S: trộn (§4.2), mã tra cứu, SHA-256
    S->>T: lưu tệp đã in
    S->>DB: LichSuInVanBan(LanIn = n+1) · HĐ.MauVanBanPhienBanId, NguoiKyDaiDienId
    S-->>FE: duongDanTai + tenFile (+ canhBao W6006 nếu PDF không chuyển được)
    FE->>T: GET /tep/xuat/{id} (một lần, 10 phút) → tải tệp · tải lại sau: /tep/van-ban-in/{lichSuInId}
    Note over HR: In – trình GM ký – NLĐ ký
    HR->>FE: chi tiết HĐ → hộp thoại "Xác nhận đã ký": ngày ký thực tế + lần in
    FE->>S: xacNhanDaKyHopDong(id, rowVersion, ngayKyThucTe, lichSuInId?)
    S->>DB: HĐ.NgayKy = ngày thực tế · NgayXacNhanKy · LichSuInDaKyId · NguoiKyDaiDienId (từ lần in) · DaKy
    alt NgayHieuLuc ≤ hôm nay
        S->>S: KichHoat (§6)
    end
```

Ghi chú:
- `HopDong.NgayKy` hiện có được hiểu là **ngày ký thực tế** khi `DaKy` trở đi; trước đó là ngày ký dự kiến (in vào mẫu). Không thêm cột trùng nghĩa.
- In lại ở `ChoKy` tạo **lần in mới**; bản cũ vẫn `ConHieuLuc` (nhiều bản cùng nội dung) cho tới khi thu hồi / hủy.
- Ở `DaKy`/`HieuLuc` "In" chỉ **tải lại tệp đã lưu** của lần in đã ký (không trộn lại).

## 6. Kích hoạt hợp đồng (một giao dịch)

```mermaid
flowchart TD
    S[KichHoat HĐ X] --> A{X.DaKy và<br/>NgayHieuLuc ≤ hôm nay?}
    A -- không --> E[E: CHUA_DEN_NGAY_HIEU_LUC]
    A -- có --> B{NV có HĐ Y HieuLuc?}
    B -- có, Y = X.HopDongTruoc<br/>hoặc Y hết hạn trước X --> C[Y → ChamDut / HetHan<br/>NgayChamDut = X.NgayHieuLuc − 1]
    B -- có, không liên quan --> E2[E: HOP_DONG_HIEU_LUC_DA_TON_TAI]
    B -- không --> D
    C --> D[X → HieuLuc]
    D --> F{chức danh / bộ phận<br/>khác hồ sơ NV?}
    F -- có --> G[Cập nhật NV + LichSuCongTac<br/>LoaiThayDoi theo ngữ cảnh]
    F -- không --> H
    G --> H{X.Loai ≠ ThuViec và<br/>NV.TrangThai = ThuViec?}
    H -- có --> I[NV → ChinhThuc]
    H -- không --> J
    I --> J[Sinh biến động BHXH §10]
    J --> K[LichSuXuLy, audit]
```

## 7. Phụ lục

```mermaid
stateDiagram-v2
    [*] --> Nhap: HR lap
    [*] --> ChoKy: sinh khi QĐ chuyen DaKy (v0.9)
    Nhap --> ChoDuyet: TrinhDuyet
    ChoDuyet --> Nhap: TraLai
    ChoDuyet --> ChoKy: Duyet (GM)
    ChoKy --> Nhap: ThuHoi
    ChoKy --> DaKy: XacNhanDaKy, hieu luc tuong lai
    ChoKy --> HieuLuc: XacNhanDaKy, den ngay
    DaKy --> HieuLuc: job
    ChoKy --> DaHuy: QĐ da ky bi huy
    Nhap --> DaHuy
    ChoDuyet --> DaHuy
    ChoKy --> DaHuy
    DaKy --> DaHuy
    HieuLuc --> [*]
    DaHuy --> [*]
```

- Dùng chung enum `TrangThaiHopDong` (không dùng `HetHan`, `ChamDut` – phụ lục hết tác dụng theo HĐ cha).
- Khi phụ lục `HieuLuc` (cần HĐ cha `HieuLuc`): thêm dòng `HopDongPhuCap` từ `PhuLucPhuCapDeXuat` (tiền **hoặc** %) với `PhuLucHopDongId`, `NgayHieuLuc` = ngày phụ lục; **không** cập nhật NV – phụ lục tay không đổi chức danh, phụ lục từ QĐ thì QĐ đã cập nhật NV khi áp dụng (FR-PL-08); sinh biến động BHXH (FR-PL-07 – đợt 3E).
- **Hủy HĐ cha / chấm dứt** ⇒ phụ lục chưa hiệu lực của HĐ bị hủy theo.
- Phụ lục sinh từ QĐ **khi QĐ được ký** (v0.9 – Q-3D-01): `ChoKy`, bỏ duyệt, không sửa / thu hồi; QĐ `DaKy` bị hủy ⇒ phụ lục `ChoKy`/`DaKy` → `DaHuy` + bản in vô hiệu. Áp dụng QĐ không sinh thêm phụ lục.
- Phụ lục **lập tay**: chỉ cho HĐ `HieuLuc` / `DaKy`, không cho HĐ thử việc; đổi lương CB / HQ / BH, phụ cấp, nội dung – **không** đổi chức danh (v0.9 – Q-3D-04, Q-3D-07).
- *(v0.10)* Phụ lục sinh từ QĐ tuy vào thẳng `ChoKy` vẫn phải **in trình ký** (`IN_TRINH_KY`) trước khi `XAC_NHAN_DA_KY` – như phụ lục lập tay. Hộp thoại xác nhận: duyệt **Q6019**, thu hồi **Q6020**.

## 8. Chấm dứt hợp đồng

| Nguồn | Hành vi |
|---|---|
| QĐ thôi việc được áp dụng (M2 `ApDungTheoLoai`) | HĐ `HieuLuc` → `ChamDut` (`NgayChamDut` = ngày hiệu lực QĐ – tạm, PRD §11.2 #21; `QuyetDinhChamDutId`; loại lý do ánh xạ từ lý do nghỉ việc của QĐ, không khớp ⇒ `Khac`); HĐ / phụ lục `Nhap…DaKy` (kể cả đã ký giấy) → `DaHuy` lý do "Thôi việc theo QĐ {số}"; NV không có HĐ hiệu lực vẫn áp dụng được; biến động `Giam` (3E) |
| HĐ thay thế được kích hoạt | HĐ cũ → `ChamDut` ngày trước ngày hiệu lực HĐ mới (lý do hệ thống `THAY_THE`); **không** sinh `Giam` |
| HR chấm dứt trực tiếp (`chamDutHopDong`, v0.9 đưa vào 3D) | Chỉ `ChuyenChinhThuc`, `Khac` (bắt buộc diễn giải); `HetHanKhongTaiKy`, `NldDonPhuong`, `NsdldDonPhuong`, `NghiHuu`, `KyLuatSaThai`, `ThoaThuan` (tạm – PRD §11.2 #22) ⇒ `CAN_QUYET_DINH_THOI_VIEC`; phụ lục chưa hiệu lực của HĐ → `DaHuy`. *(v0.10)* `NgayChamDut` phải trong [`NgayHieuLuc`, `NgayHetHan`] của HĐ; HĐ `HieuLuc` có hành động `CHAM_DUT` trong `hanhDongDuocPhep` |
| Hết hạn không tái ký | Job → `HetHan`; HR cần lập QĐ thôi việc (cảnh báo `HopDongQuaHan` trên Dashboard cho tới khi xử lý) |

## 9. Job hằng ngày `HopDongHangNgayJob` (00:30, sau job áp dụng QĐ)

1. HĐ `DaKy` có `NgayHieuLuc ≤ hôm nay` ⇒ `KichHoat` (§6).
2. Phụ lục `DaKy` có `NgayHieuLuc ≤ hôm nay` và HĐ cha `HieuLuc` ⇒ kích hoạt (theo ngày tăng dần). *(v0.9: đảo thứ tự – HĐ trước để phụ lục của HĐ vừa hiệu lực cùng ngày kích hoạt trong cùng lượt.)*
3. HĐ `HieuLuc` có `NgayHetHan < hôm nay` và không có HĐ kế tiếp hiệu lực ⇒ `HetHan`.
4. Mỗi bước từng bản ghi một giao dịch; lỗi một bản ghi ghi log và tiếp tục; idempotent.

Cảnh báo Dashboard **không** cần job – tính trực tiếp qua `vw_HopDongSapHetHan`.

> **v0.11 (2026-12-23 – duyệt Q-3E-01, 02, 15):** bước 3 dùng `NgayHetHan < hôm nay` (ngày hết hạn là ngày làm việc cuối). Bước này **không** đổi trạng thái / bộ phận NV, **không** sinh biến động BH, **không** hủy phụ lục chưa hiệu lực của HĐ (HR xử lý). HĐ kế tiếp `DaKy` có ngày hiệu lực tương lai ⇒ HĐ cũ vẫn `HetHan`; khi tới ngày, HĐ mới kích hoạt bình thường. Mỗi HĐ một giao dịch, nạp lại và kiểm tra trạng thái trong giao dịch; lỗi đồng thời của một HĐ chỉ bỏ qua HĐ đó. NV vẫn làm sau khi HĐ hết hạn ⇒ cảnh báo **quá hạn** trên Dashboard, không tự chuyển HĐ thành KXĐTH.
>
> **Cảnh báo (v0.11):** tính trực tiếp bằng truy vấn LINQ trên `HopDong` (không dùng view). Định nghĩa 3 loại cảnh báo theo PRD §4.4 v0.11 / 01 (điều chỉnh 3E).

## 10. Biến động BHXH sinh từ hợp đồng

| Sự kiện | Điều kiện | `PhuongAn` | `TuThang` |
|---|---|---|---|
| Kích hoạt HĐ đầu tiên của NV | thuộc diện đóng (§10.1) | `TangMoi` (NV chưa có mã số BHXH) / `TangLai` | tháng hiệu lực |
| Kích hoạt HĐ kế tiếp | lương đóng BH khác HĐ trước | `DieuChinhMucDong` | tháng hiệu lực |
| Kích hoạt HĐ kế tiếp từ thử việc (không đóng) | HĐ mới thuộc diện | `TangMoi` / `TangLai` | tháng hiệu lực |
| Phụ lục hiệu lực | lương đóng BH đổi / chức danh đổi | `DieuChinhMucDong` / `DieuChinhChucDanh` | tháng hiệu lực |
| Chấm dứt / hết hạn không HĐ kế tiếp | đang đóng | `Giam` | tháng sau ngày chấm dứt |

**10.1 Diện đóng**: HĐ ≥ 1 tháng (thời vụ < 1 tháng không đóng); HĐ thử việc chỉ đóng khi tham số `HD_THU_VIEC_DONG_BH = true` (thực tế phổ biến: không đóng khi ký HĐ thử việc riêng). Biến động sinh ở `ChoKeKhai` với `HopDongId` / `PhuLucHopDongId`; kê khai thuộc lát cắt BHXH.

> **v0.11 (2026-12-23 – duyệt Q-3E-02…07, 17):**
> - **Tăng mới / tăng lại**: `TangLai` khi NV từng có biến động `Giam` (khác `DaHuy`) tại đơn vị; còn lại `TangMoi` (thay cho tiêu chí "chưa có mã số BHXH" ở bảng trên).
> - **NV đang đóng**: biến động gần nhất (khác `DaHuy`, theo `TuThang`, `Id`) là tăng / điều chỉnh; NV chưa có biến động ⇒ theo `NhanVien.TrangThaiBaoHiem = DangDong`. M3 **không** cập nhật `TrangThaiBaoHiem`.
> - **Giảm**: do nghỉ việc chỉ sinh khi **áp dụng QĐ thôi việc**: HĐ hiệu lực ⇒ từ tháng sau `NgayChamDut`; HĐ đã `HetHan` ⇒ từ tháng sau ngày hiệu lực QĐ; gắn `QuyetDinhId` (+ `HopDongId` nếu có). Dòng "hết hạn không HĐ kế tiếp" ở bảng trên **không** áp dụng; chấm dứt trực tiếp (chuyển chính thức / khác) không sinh. Ngoại lệ: kích hoạt HĐ kế tiếp **không thuộc diện** khi NV đang đóng ⇒ `Giam` từ tháng hiệu lực HĐ mới.
> - Đổi cả lương BH và chức danh ⇒ **2 dòng**. Phụ lục: lương cũ = lương BH áp dụng ngày `NgayHieuLuc − 1`.
> - Thời vụ thuộc diện khi `NgayHetHan ≥ NgayHieuLuc.AddMonths(1).AddDays(-1)`.
> - `TuThang` = ngày 01 tháng hiệu lực (kể cả hiệu lực giữa tháng; HR chỉnh khi kê khai); có thể nằm trong quá khứ khi kích hoạt muộn.
> - Sinh **trong cùng giao dịch** với thao tác nguồn; bỏ qua nếu đã có dòng (khác `DaHuy`) cùng nguồn + phương án. Index lọc duy nhất là tùy chọn khi triển khai.
> - Chưa có màn xem biến động – UAT đối chiếu bằng truy vấn; giao diện thuộc phân hệ BHXH. Chi tiết: [analyze/bien-dong-bhxh-tu-hop-dong-api-analysis.md](analyze/bien-dong-bhxh-tu-hop-dong-api-analysis.md).

## 11. Lương áp dụng theo ngày

```mermaid
flowchart LR
    Q[luongApDung NV, ngày D] --> A[HĐ có TrangThai ∈ HieuLuc, HetHan, ChamDut<br/>và NgayHieuLuc ≤ D ≤ coalesce NgayChamDut, NgayHetHan, ∞]
    A --> B[Phụ lục của HĐ, TrangThai = HieuLuc,<br/>NgayHieuLuc ≤ D, mới nhất có từng trường khác null]
    B --> C[Lương = coalesce từng trường<br/>phụ lục mới nhất → HĐ]
    A --> P[HopDongPhuCap: mỗi loại lấy dòng<br/>NgayHieuLuc ≤ D mới nhất, bỏ mức 0, trả tiền hoặc %]
    C --> R[Kết quả + nguồn<br/>lương CB, lương HQ, lương thỏa thuận, BH]
    P --> R
```

- Coalesce **theo từng trường**: phụ lục chỉ đổi chức danh không làm mất mức lương do phụ lục trước đặt.
- Tính bằng view `vw_LuongApDung` (đoạn hiệu lực của từng mức, [03 §5](03-thiet-ke-csdl.md#5-view)) để M5 join theo khoảng ngày; service đọc view rồi lọc ngày. *(v0.9: view **một định nghĩa** chạy cả SQL Server và SQLite – truy vấn con theo `MAX(NgayHieuLuc)`, trả `TuNgayKeTiep` (exclusive); service tính `DenNgay`.)*
- Theo khoảng: gộp đoạn liền kề có mức giống hệt (kể cả phụ cấp). Gợi ý tái ký dùng lương đang áp dụng.
- HĐ `HetHan`/`ChamDut` vẫn được tính cho các ngày trong thời hạn (tính lương truy lĩnh tháng trước).

## 12. Tích hợp Module 2

| Điểm nối | Hiện trạng | Thay đổi M3 |
|---|---|---|
| `TiepNhanService` `TODO(M3)` (NK-05) | Không sinh HĐ | Sinh HĐ `Nhap` từ đề nghị (FR-TH-02): thử việc nếu `SoNgayThuViec > 0` (lương thử việc, lương chính thức dự kiến), ngược lại XĐTH 12 tháng; `NguonTao = TuyenDung`. Lương trong đề nghị là **lương thỏa thuận**: sinh nháp với lương cơ bản = lương thỏa thuận, lương hiệu quả = 0, HR tự tách khi hoàn thiện HĐ. *(v0.9: HĐ thử việc ⇒ CB chính thức = lương chính thức, HQ = 0, tỷ lệ = lương thử việc ÷ lương chính thức kẹp [sàn, 100]; lương BH = max(CB chính thức, lương tối thiểu vùng); không kiểm quy tắc chặn khi sinh.)*. *(v0.10)* Số HĐ nháp cấp trong giao dịch tiếp nhận; trùng số ⇒ tiếp nhận thất bại, không tự thử lại |
| `HuyTiepNhanService` | Chặn khi có dữ liệu phát sinh | Thêm: chặn khi HĐ ∈ {DaKy, HieuLuc}; HĐ `Nhap…ChoKy` → `DaHuy` |
| `ApDungTheoLoai` – `ThoiViec` `TODO(M3)` | Chỉ cập nhật NV | Gọi `ChamDutTheoQuyetDinhAsync` (§8) |
| QĐ `ThayDoiLuong` | `LOAI_CHUA_HO_TRO` (chặn khi lập) | Hỗ trợ: lương CB / HQ / BH mới + phụ cấp (tiền hoặc %); **ký QĐ** ⇒ phụ lục `ChoKy` (FR-PL-04, v0.9); NV phải có HĐ hiệu lực bao phủ ngày QĐ, không thử việc; lương trên QĐ ẩn khi không có `HOP_DONG.XEM_LUONG`. *(v0.10)* Người thiếu `HOP_DONG.XEM_LUONG` (phạm vi NV) gửi lương ⇒ `KHONG_DU_QUYEN`; sửa QĐ không gửi lương ⇒ giữ nguyên lương / phụ cấp đã có (áp dụng cả `BoNhiem` / `MienNhiem` / `DieuChuyen`) |
| QĐ `BoNhiem` / `MienNhiem` / `DieuChuyen` | Cập nhật NV + lịch sử công tác | Nếu đổi chức danh, có lương mới hoặc có `QuyetDinhPhuCap` (bổ nhiệm thêm phụ cấp chức vụ, miễn nhiệm cắt = mức 0) ⇒ phụ lục `ChoKy`, phụ cấp chép sang `PhuLucPhuCapDeXuat` – sinh **khi ký QĐ** (v0.9); phụ cấp HR nhập trên form QĐ, không tự gợi ý theo chức vụ |
| Dashboard `canhBaoHopDong` | Chỉ chứng chỉ | Thêm 3 loại HĐ (enum đã có) |
| Dashboard khối "chờ duyệt" | 10 loại | Thêm `HopDong`, `PhuLucHopDong` cho `HOP_DONG.DUYET` |

## 12a. Đề xuất tăng lương (2026-12-23 – chờ phân tích)

```mermaid
flowchart LR
    HS[Hệ số hiệu quả tháng] --> DX[Đề xuất tăng lương]
    DX -->|duyệt| QD[QĐ ThayDoiLuong M2]
    QD -->|áp dụng| PL[Phụ lục ChoKy<br/>lương CB / HQ mới]
```

Hệ số hiệu quả tháng dùng (1) cho M5 tính lương hiệu quả thực nhận = mức chuẩn × hệ số; (2) làm căn cứ đề xuất tăng lương. Quy trình chi tiết chốt khi phân tích (PRD §11.2 #20).

## 13. Ngoại lệ & xử lý

| Tình huống | Xử lý |
|---|---|
| NV nghỉ việc khi HĐ đang `ChoKy` | QĐ thôi việc hủy HĐ (§8) |
| GM duyệt rồi phát hiện sai lương | HR "Thu hồi về nháp" → sửa → trình lại; bản in cũ vô hiệu |
| Đã in, chưa ký, mẫu có phiên bản mới | In lại dùng phiên bản mới (lần in mới); xác nhận ký phải chọn đúng lần in đã ký |
| Bản scan sai | Thay scan (FR-IN-06) – lưu lịch sử · *tạm hoãn cùng chức năng scan (2026-12-23)* |
| Đã xác nhận ký, kích hoạt lỗi (VD NV còn HĐ hiệu lực khác) | HĐ giữ `DaKy`, trả cảnh báo W6011; HR xử lý rồi bấm "Kích hoạt" hoặc chờ job 00:30 (bản cơ bản 3C) |
| Người ký nghỉ việc | Ngừng người ký; HĐ đã in giữ nguyên tên; in mới chọn người khác |
| Lương tối thiểu vùng tăng giữa chừng | Không tự sửa HĐ; báo cáo "HĐ có lương đóng BH dưới tối thiểu vùng mới" (S, 3E) để HR lập phụ lục |
| Hai HR thao tác cùng HĐ | `RowVersion` ⇒ `DU_LIEU_DA_THAY_DOI` |
