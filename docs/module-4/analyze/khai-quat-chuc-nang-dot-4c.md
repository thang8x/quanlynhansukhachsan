# Khái quát chức năng – Đợt 4C: Nghỉ phép · Nghỉ bù · Tăng ca

| Thuộc tính | Giá trị |
|---|---|
| Module | 4 – Nghỉ phép, Nghỉ bù & Tăng ca (v0.2: tách module riêng – trước đây là đợt 4C của mốc "Ca, Chấm công, Nghỉ & OT") |
| Đợt | 4C (phần nghỉ phép, quỹ phép, chuyển năm, tăng ca, nghỉ bù – **chưa gồm** bảng công & chốt công) |
| Mã tài liệu | M4-4C-KQ |
| Phiên bản / ngày | v0.2 – 2026-12-23 (v0.1 cùng ngày: bản nháp) |
| Trạng thái | **Reviewed – chấp nhận theo đề xuất BA** (2026-12-23): người dùng chọn lấy cột "Đề xuất BA" của Q-4C-01…22 làm căn cứ thiết kế; các mục mức **High** (Q-4C-02, 03, 04, 11, 12, 14) **chờ pháp chế / HR xác nhận** trước UAT. Đã đồng bộ PRD v0.12 §6 và bộ 01–07 ([`../README.md`](../README.md)). Tên "4C" trong tài liệu này = toàn bộ Module 4 mới; "4A / 4B" nhắc ở đây = Ca / Chấm công, nay là **M5** |
| Người lập | Claude Code (vai trò Business Analyst) |
| Phạm vi khảo sát | Nhánh `develop`, working tree 2026-12-23: PRD v0.11 §1.4, §5, §6, §7.2, §7.5, §9.2, §11; ROADMAP M4; entity `Domain/Entities/{DonTu,CaLich,Luong}`; enum `LoaiNghi`, `LoaiOT`, `LoaiQuyNghi`, `LoaiButToanNghi`, `TrangThaiDon`, `HanhDongDuyet`, `HinhThucBuOT`; `DanhSachQuyen.cs`, `VaiTroMacDinh.cs`; `THIET_KE_CSDL.md` |
| Liên quan | PRD §6 (nguồn chính), §5.1/§5.4/§5.5 (ca, lịch, chấm công), §7.2 (công thức lương), §7.5 (tạm dừng BHXH) · ROADMAP M4 đợt 4C |

**Nhãn mức độ xác minh** dùng trong tài liệu:
- *Đã xác minh*: có trong code / schema hiện tại.
- *Theo PRD*: có trong PRD đã duyệt.
- *Theo luật – cần xác nhận*: diễn giải văn bản luật; **pháp chế / HR phải xác nhận** trước khi chốt.
- *Đề xuất*: phương án BA đề xuất, chờ duyệt.
- *Chưa xác định*: chưa có thông tin.

---

## 1. Mục tiêu

Hoàn thiện nghiệp vụ **đơn từ nghỉ – quỹ phép – tăng ca – nghỉ bù** để:
1. Nhân viên gửi đơn nghỉ đúng loại, thấy số dư phép / nghỉ bù chính xác theo thời gian thực.
2. TBP / GM duyệt đúng cấp. Hệ thống chặn các vi phạm luật như vượt trần OT, nghỉ quá số dư hay trùng lịch.
3. Quỹ phép năm được cấp, chuyển năm và hủy tự động, đúng luật và đúng chính sách nội bộ (PRD §11.1 #5).
4. Giờ OT được **phân đoạn theo loại ngày và giờ đêm**, đúng cả với ca qua đêm và ca vắt sang ngày lễ. Đây là đầu vào chuẩn để M5 tính tiền.
5. Nghỉ bù (từ OT, từ làm ngày lễ, từ ngày lễ trùng ngày nghỉ tuần) được ghi sổ, có hạn dùng; khi hết hạn hoặc khi nghỉ việc thì được quy đổi tiền.

PRD §6 hiện chỉ mô tả ở mức khung. Tài liệu này bổ sung **quy tắc chi tiết, ngoại lệ và câu hỏi** để chốt PRD v0.12, rồi mới lập bộ 01–07 cho Module 4.

## 2. Phạm vi

| Trong 4C (tài liệu này) | Ngoài 4C – chỉ nêu dữ liệu trao đổi (§12) |
|---|---|
| Danh mục loại nghỉ & quy tắc từng loại | Định nghĩa ca, mẫu xoay vòng, lịch phân ca, danh mục ngày lễ (**4A**) |
| Đơn nghỉ: gửi, tính số ngày, duyệt 1–2 cấp, hủy, khóa kỳ | Import log, ghép ca, ngày công, giải trình chấm công (**4B**) |
| Quỹ phép năm: định mức, thâm niên, năm đầu, cấp phép, điều chỉnh | Bảng công tháng, xác nhận & chốt công (4C – lát cắt "Bảng công & chốt", phân tích riêng) |
| Chuyển số dư sang năm mới, hủy phép tồn 01/04 | Tính tiền OT, phụ cấp đêm, tiền phép / nghỉ bù khi nghỉ việc (**M5**) |
| Phiếu OT: lập, phân đoạn, phân loại, trần, duyệt, đối chiếu giờ thực tế | Hồ sơ hưởng chế độ 01B-HSB, kê khai tạm dừng BHXH (**M6**) |
| Nghỉ bù: nguồn, quỹ giờ, hạn dùng, đơn nghỉ bù, hết hạn | Đổi ca (đơn `DonDoiCa` – thuộc 4A) |
| Số dư, self-service, hàng chờ duyệt Dashboard | Thông báo đẩy email / Zalo (backlog) |

## 3. Căn cứ pháp lý & đối chiếu PRD

> ⚖️ Toàn bộ bảng dưới là *Theo luật – cần xác nhận*. Giá trị đưa vào **tham số có ngày hiệu lực**, không viết cứng (PRD §1.4).

| Căn cứ | Nội dung chính | Đối chiếu PRD / hệ thống |
|---|---|---|
| BLLĐ 2019 Đ.105 | Giờ làm việc bình thường ≤ 8h/ngày, ≤ 48h/tuần | PRD: BO 40h/tuần, Xoay ca 48h/tuần ✔ |
| BLLĐ Đ.106 | Giờ làm việc ban đêm **22:00 – 06:00** | PRD §5.1 "Giờ đêm" ✔ |
| BLLĐ Đ.107 + NĐ 145/2020 Đ.60 | OT ≤ 50% giờ bình thường/ngày; nếu áp dụng theo tuần thì tổng giờ bình thường + OT ≤ **12h/ngày**; ngày nghỉ tuần / lễ ≤ 12h/ngày; **≤ 40h/tháng, ≤ 200h/năm** (300h với một số ngành – khách sạn không thuộc) | PRD §6.4: trần tháng / năm ✔; **thiếu trần theo ngày** ⇒ BR-OT-06 |
| BLLĐ Đ.98 + NĐ 145 Đ.55, Đ.57 | OT ngày thường ≥ 150%, ngày nghỉ tuần ≥ 200%, lễ / tết / ngày nghỉ có hưởng lương ≥ 300% (chưa kể lương ngày lễ với NLĐ hưởng lương ngày); làm đêm +30%; **OT ban đêm** = hệ số OT + 30% + **20% × lương giờ ban ngày của chính ngày đó** (100% / 150% nếu ban ngày đã OT / 200% / 300%) | PRD §6.4 ghi "+30% + 20% × đơn giá giờ ngày" ⇒ **thiếu phần "của chính ngày đó"** – xem §9.4 |
| NĐ 145 Đ.55 | Lương giờ làm căn cứ OT = tiền lương **thực trả theo công việc đang làm** của tháng (gồm mức lương, phụ cấp lương, khoản bổ sung – Đ.90 BLLĐ) ÷ số giờ thực tế làm việc (≤ giờ bình thường). NLĐ được **nghỉ bù** giờ làm thêm thì NSDLĐ **chỉ trả phần chênh lệch** so với lương ngày bình thường | PRD §7.2: `DonGiaGio = LuongCoBan / NgayCongChuan / 8` ⇒ **có thể thấp hơn căn cứ luật** (Q-4C-12). PRD §6.5 quy đổi 1:1 **không trả phần chênh** ⇒ rủi ro vi phạm (Q-4C-14) |
| BLLĐ Đ.111 | Nghỉ hằng tuần ≥ 24h liên tục (bình quân ≥ 4 ngày/tháng nếu không bố trí được theo tuần); **ngày nghỉ hằng tuần trùng ngày lễ ⇒ nghỉ bù vào ngày làm việc kế tiếp** | PRD chưa có ⇒ §10.3 |
| BLLĐ Đ.112 | Nghỉ lễ / tết hưởng nguyên lương **11 ngày**: Tết DL 1, Tết AL 5, 30/4, 1/5, Quốc khánh 2 (2/9 + 1 ngày liền kề), Giỗ Tổ 10/3 AL; lịch cụ thể theo thông báo hằng năm | Entity `NgayLe(Ngay, Ten)` (*Đã xác minh*) – HR nhập hằng năm (4A) |
| BLLĐ Đ.113 | Phép năm khi làm đủ 12 tháng: **12** ngày (bình thường) · **14** (chưa thành niên, khuyết tật, nặng nhọc độc hại nguy hiểm) · **16** (đặc biệt nặng nhọc…); chưa đủ 12 tháng ⇒ tính theo tỷ lệ số tháng; nghỉ việc chưa nghỉ hết ⇒ **thanh toán**; NSDLĐ quy định lịch nghỉ; NLĐ có thể **thỏa thuận nghỉ gộp tối đa 3 năm một lần** | PRD §6.2: 12 ngày, cấu hình theo chức danh ✔; tỷ lệ năm đầu ✔; thanh toán khi nghỉ việc ✔; **gộp 3 năm** mâu thuẫn chính sách hủy 31/03 (Q-4C-05) |
| BLLĐ Đ.114 | Đủ **5 năm** làm việc cho một NSDLĐ ⇒ +1 ngày phép | PRD §6.2 ✔; chưa rõ mốc tính (Q-4C-04) |
| NĐ 145 Đ.65 | Thời gian **được tính** là thời gian làm việc để tính phép: thử việc (nếu tiếp tục làm), nghỉ việc riêng có lương, nghỉ không lương được đồng ý (cộng dồn ≤ 1 tháng/năm), nghỉ ốm (cộng dồn ≤ 2 tháng/năm), nghỉ TNLĐ–BNN (≤ 6 tháng), nghỉ thai sản theo BHXH, ngừng việc không do lỗi NLĐ… | PRD chưa có ⇒ BR-PN-03 |
| NĐ 145 Đ.66 | Số ngày phép năm làm chưa đủ năm = (định mức + thâm niên) ÷ 12 × số tháng làm việc thực tế; tháng được tính khi số ngày làm việc + nghỉ hưởng lương ≥ ½ ngày làm việc bình thường của tháng; **làm tròn đến hàng đơn vị, phần thập phân ≥ 0,5 làm tròn lên** | PRD "tính tỷ lệ" – chưa có quy tắc tháng & làm tròn ⇒ BR-PN-04 |
| BLLĐ Đ.115 | Việc riêng **có lương**: kết hôn 3 ngày · con đẻ/nuôi kết hôn 1 ngày · cha/mẹ đẻ, nuôi, cha/mẹ vợ/chồng, vợ/chồng, con chết 3 ngày. **Không lương** 1 ngày (phải thông báo): ông bà, anh chị em ruột chết; cha/mẹ hoặc anh chị em ruột kết hôn. Ngoài ra thỏa thuận nghỉ không lương | PRD §6.1 gộp "việc riêng có lương" ⇒ tách danh mục §5 |
| Luật BHXH 2024 | Ốm đau (số ngày tối đa / năm theo số năm đóng và điều kiện công việc; con ốm theo tuổi con), thai sản (nữ sinh con 6 tháng; nam có vợ sinh 5–14 ngày làm việc tùy trường hợp; khám thai…); nghỉ hưởng BHXH **không trừ phép, DN không trả lương** | PRD §6.1 ✔ (chi tiết mức hưởng thuộc M6) |
| Luật BHXH 2024 / QĐ 595 | Tháng **không làm việc và không hưởng lương ≥ 14 ngày làm việc** (không lương, ốm đau, thai sản) ⇒ không đóng BHXH tháng đó (thai sản vẫn tính thời gian đóng) | PRD §7.5 ✔ – 4C phát sinh *tín hiệu* tạm dừng (§12) |

## 4. Tác nhân & quyền (*Đã xác minh* `DanhSachQuyen.cs`, `VaiTroMacDinh.cs`)

Ký hiệu phạm vi: T = toàn khách sạn, B = bộ phận, C = cá nhân. Mã vai trò: 1 Admin · 2 HR · 3 TBP · 4 Kế toán · 5 GM · 6 Nhân viên.

| Quyền | Seed hiện tại | Ý nghĩa trong 4C |
|---|---|---|
| `DON.XEM` (17) | 1T 2T 3B 4T 5T 6C | Xem đơn / phiếu OT / số dư theo phạm vi |
| `DON.TAO` (18) | **3B 6C** | NV gửi đơn của mình; TBP lập phiếu OT cho NV bộ phận. **HR không có** ⇒ HR không lập đơn hộ được (Q-4C-08) |
| `DON.DUYET` (19) | 2T 3B | Duyệt cấp 1 (TBP trong bộ phận; HR toàn KS) |
| `DON.DUYET_CAP2` (20) | 2T 5T | Duyệt vượt hạn mức (GM, HR) |
| `BANG_CONG.*` (21–23) | – | Khóa kỳ: không gửi / hủy đơn vào kỳ đã chốt (PRD §6.3) |

**Quyền đề xuất bổ sung** (*Đề xuất*, Q-4C-20):
- `PHEP.QUAN_LY` (T, HR): cấu hình loại nghỉ, định mức, điều chỉnh số dư thủ công, chạy lại job cấp phép.
- Tách `OT.TAO` khỏi `DON.TAO` nếu NV **không** được tự đăng ký OT (Q-4C-10).

| Tác nhân | Việc trong 4C |
|---|---|
| Nhân viên | Gửi / hủy đơn nghỉ, đăng ký OT (nếu cho phép), chọn trả tiền / nghỉ bù, xem số dư & lịch sử bút toán của mình |
| TBP | Lập phiếu OT cho NV bộ phận, duyệt cấp 1 đơn & phiếu OT bộ phận, xem số dư NV bộ phận |
| HR | Duyệt cấp 1 toàn KS / cấp 2, cấu hình loại nghỉ & định mức, điều chỉnh số dư, xử lý phép khi nghỉ việc, theo dõi job |
| GM | Duyệt cấp 2 (đơn > ngưỡng, OT ≥ 80% trần) |
| Kế toán | Xem giờ OT đã phân loại, quỹ nghỉ bù hết hạn / thanh toán (đầu vào M5) |
| Hệ thống (job) | Cấp phép năm, tích lũy năm đầu, hủy phép tồn 01/04, hết hạn nghỉ bù, nhắc đơn chờ duyệt |

## 5. Danh mục loại nghỉ (mở rộng PRD §6.1)

**Đề xuất**: chuyển từ enum cứng `LoaiNghi` (7 giá trị, *Đã xác minh*) sang **bảng cấu hình `LoaiNghiPhep`** (mã ổn định, HR chỉnh tham số). Lý do: luật đổi theo thời kỳ, khách sạn có chính sách riêng (sinh nhật, hiếu hỉ mở rộng…), và mỗi loại cần nhiều thuộc tính hơn một enum. Giữ `LoaiNghi` làm *nhóm* (phép năm / nghỉ bù / việc riêng / BHXH / không lương / lễ) để engine xử lý (Q-4C-01).

| Mã (đề xuất) | Nhóm | Trả lương | Trừ quỹ | Đơn vị tối thiểu | Giới hạn | Giấy tờ | Đếm ngày | Ảnh hưởng BHXH |
|---|---|---|---|---|---|---|---|---|
| `PHEP_NAM` | Phép năm | DN 100% | Phép năm (tồn trước) | ½ ngày | Số dư khả dụng | – | Ngày làm việc theo lịch | – |
| `NGHI_BU` | Nghỉ bù | DN 100% | Quỹ nghỉ bù (giờ, FIFO theo hạn) | 1 giờ | Số dư khả dụng | – | Giờ ca theo lịch | – |
| `KET_HON` | Việc riêng có lương | DN 100% | – | 1 ngày | 3 ngày / sự kiện | Giấy ĐKKH (bổ sung sau) | *Q-4C-03* | – |
| `CON_KET_HON` | Việc riêng có lương | DN 100% | – | 1 ngày | 1 ngày | – | *Q-4C-03* | – |
| `TU_TUAT` (cha mẹ, vợ chồng, con) | Việc riêng có lương | DN 100% | – | 1 ngày | 3 ngày / sự kiện | – | *Q-4C-03* | – |
| `VIEC_RIENG_KHONG_LUONG` (ông bà, anh chị em…) | Không lương | Không | – | 1 ngày | 1 ngày / sự kiện | – | Ngày làm việc | Cộng ngày không lương |
| `KHONG_LUONG` (thỏa thuận) | Không lương | Không | – | ½ ngày | Theo thỏa thuận; cấp 2 nếu > ngưỡng | – | Ngày làm việc | ≥ 14 ngày/tháng ⇒ tạm dừng |
| `OM_DAU` | BHXH | BHXH chi trả | – | ½ ngày (*Theo luật – cần xác nhận*: Luật BHXH 2024 cho tính nửa ngày) | Theo luật BHXH | Giấy chứng nhận nghỉ hưởng BHXH (số seri) | Ngày làm việc | ≥ 14 ngày/tháng ⇒ tạm dừng |
| `CON_OM` | BHXH | BHXH | – | ½ ngày | Theo tuổi con | Giấy chứng nhận | Ngày làm việc | như trên |
| `THAI_SAN` (sinh con / khám thai / nam có vợ sinh…) | BHXH | BHXH | – | 1 ngày | Theo luật | Giấy khai sinh / chứng nhận | Sinh con: **ngày lịch**; khám thai, nam: ngày làm việc | Tạm dừng (sinh con) |
| `NGHI_LE` | Lễ | DN 100% | – | – | Theo `NgayLe` | – | **Không qua đơn** – sinh từ lịch | – |
| `TNLD_BNN` (*Đề xuất thêm*) | BHXH / DN | Theo luật | – | 1 ngày | – | Biên bản | Ngày làm việc | Theo luật |

Quy tắc chung:
- **BR-NP-01**: Ngày lễ, ngày OFF / nghỉ tuần theo lịch của NV **không tính** vào số ngày nghỉ của loại "đếm ngày làm việc" (*Theo luật – cần xác nhận*).
- **BR-NP-02**: `NGHI_LE` không gửi đơn. Ngày công lễ được sinh từ `NgayLe`. Nếu NV có đơn phủ ngày lễ, ngày lễ được loại khỏi số ngày của đơn.
- **BR-NP-03**: Loại có giấy tờ cho phép gửi trước và bổ sung giấy sau. Nếu thiếu giấy khi chốt công, HR được cảnh báo (*Đề xuất*, Q-4C-17).
- **BR-NP-04**: Nghỉ BHXH và không lương cộng dồn theo tháng để phát tín hiệu "≥ 14 ngày làm việc" sang biến động BHXH (PRD §7.5).

## 6. Quỹ phép năm

### 6.1 Định mức được hưởng
```
DinhMucNam(NV, năm) = DinhMucCoBan(điều kiện công việc: 12 | 14 | 16)
                    + floor(SoNamThamNien(NV, 31/12 năm đó) / 5)
```
- **BR-PN-01**: Định mức cơ bản lấy theo **chức danh / điều kiện công việc**, có thể ghi đè theo NV. Mặc định 12 (PRD §6.2; Q-4C-04).
- **BR-PN-02**: Thâm niên tính từ `NhanVien.NgayVaoLam` (*Đã xác minh* có trường), trừ các khoảng không được tính (BR-PN-03). Phần +1 ngày áp dụng từ **năm có ngày tròn 5 năm** (*Đề xuất*: tính tỷ lệ theo tháng còn lại trong năm; Q-4C-04).
- **BR-PN-03**: Thời gian **không được tính** làm việc (NĐ 145 Đ.65): nghỉ không lương vượt 1 tháng/năm, nghỉ ốm vượt 2 tháng/năm… Từ 4C hệ thống có dữ liệu đơn nghỉ để tự trừ, nhưng thời gian **trước khi go-live** cần HR nhập điều chỉnh (*Đề xuất*: bút toán `DieuChinh` + ghi chú).
- **BR-PN-04**: Năm làm chưa đủ 12 tháng: `(DinhMucCoBan + ThamNien) / 12 × SoThangDuDieuKien`. Một tháng được tính khi (ngày làm việc + ngày nghỉ hưởng lương) ≥ ½ ngày làm việc bình thường của tháng. Kết quả cả năm **làm tròn hàng đơn vị, ≥ 0,5 làm tròn lên** (NĐ 145 Đ.66).

### 6.2 Cách cấp vào sổ (*Đề xuất*, Q-4C-02)
| Đối tượng | Cách cấp | Bút toán |
|---|---|---|
| NV đã đủ 12 tháng vào 01/01 | Job **01/01** cấp toàn bộ `DinhMucNam` | `CapPhep`, `NamPhep = N`, `NgayHieuLuc = 01/01/N`, `NgayHetHan = 31/03/N+1` |
| NV năm đầu (vào giữa năm hoặc chưa đủ 12 tháng) | Job **ngày 01 hằng tháng** cấp phần của tháng trước nếu tháng đó đủ điều kiện | `CapPhep` (DinhMuc/12, lưu 2 chữ số thập phân); job cuối năm hiệu chỉnh tổng năm theo quy tắc làm tròn bằng `DieuChinh` |
| Tròn 5 năm trong năm | Job 01/01 đã tính theo BR-PN-02 | – |
| Đổi điều kiện công việc giữa năm | HR chạy lại tính định mức cho NV | `DieuChinh` ± chênh lệch |

> Phương án thay thế: tích lũy theo tháng cho **mọi** NV (công bằng khi nghỉ việc, nhưng NV không xin nghỉ dài đầu năm được). Khuyến nghị cách lai ở bảng trên.

### 6.3 Thứ tự trừ & số dư
- **BR-PN-05**: Khi trừ phép, trừ **phép tồn năm trước** (còn hạn **tại ngày nghỉ**) trước, rồi mới đến phép năm hiện tại (PRD §6.2). Một đơn có thể sinh **nhiều bút toán `Tru`** theo từng `NamPhep`.
- **BR-PN-06**: Phép tồn chỉ dùng cho **ngày nghỉ ≤ 31/03** (xét theo ngày nghỉ, không theo ngày gửi). Đơn vắt qua 31/03 thì phần sau 31/03 trừ quỹ năm hiện tại.
- **BR-PN-07**: `Khả dụng = Σ bút toán của quỹ (cả TamGiu)`. `Chờ duyệt = Σ TamGiu chưa được hoàn`. Không cho số dư khả dụng âm, trừ khi được ứng phép (Q-4C-06).

Ví dụ: NV vào làm 15/03/2022, nhóm 12 ngày, nhóm BO.
- Năm 2026: thâm niên chưa đủ 5 năm ⇒ 12 ngày.
- Năm 2027: tròn 5 năm vào 15/03/2027 ⇒ +1. Theo đề xuất tỷ lệ là 1 × 9/12 = 0,75; làm tròn ⇒ 13 ngày (nếu chọn áp dụng đủ năm thì cũng là 13).
- Cuối 2026 còn 4 ngày ⇒ ngày 01/01/2027 có: phép tồn 2026 = 4 (hạn 31/03/2027) và phép 2027 = 13.
- Đơn nghỉ 30/03–02/04/2027 (4 ngày làm việc): 30–31/03 trừ 2 ngày tồn; 01–02/04 trừ 2 ngày phép 2027. Ngày 01/04 job hủy 2 ngày tồn còn lại.

## 7. Chuyển số dư sang năm mới

```mermaid
flowchart LR
  A[01/01/N: job cấp phép năm N] --> B[Số dư năm N-1 còn lại = phép tồn, hạn 31/03/N]
  B --> C[01/01–31/03: trừ tồn trước]
  C --> D[01/04/N: job hủy phép tồn N-1 còn lại]
  D --> E[Bút toán HuyPhepTon, không quy đổi tiền]
```

- **BR-CN-01**: Không cần bút toán "chuyển". Phép tồn = số dư của `NamPhep = N-1`, `NgayHetHan = 31/03/N` (*Đã xác minh*: `SoDuNghi.NamPhep`, `NgayHetHan`). Cách này giữ sổ cái minh bạch.
- **BR-CN-02**: Job 01/04 ghi `HuyPhepTon = −(số dư còn lại của NamPhep N-1)` cho từng NV (PRD §11.1 #5). Job chạy lặp được (idempotent): chỉ hủy khi số dư > 0 và chưa có bút toán hủy cùng năm. *(v0.13, 2026-12-24: **thay thế** – không tự hủy, phép tồn còn lại quy đổi tiền khi HR chốt tồn; xem [ky-phep-nam.md](ky-phep-nam.md))*
- **BR-CN-03**: Đơn **đã duyệt hoặc đang chờ** có ngày nghỉ ≤ 31/03 trừ vào tồn thì được giữ nguyên. Nếu đơn bị hủy sau 31/03, phần hoàn lại là phép tồn đã hết hạn ⇒ hoàn rồi hủy ngay (bút toán `HoanLai` + `HuyPhepTon`), không làm sống lại phép tồn. *(v0.13: **thay thế** – xem [ky-phep-nam.md](ky-phep-nam.md) §4.2)*
- **BR-CN-04**: Đơn vắt qua năm (VD 29/12/N → 05/01/N+1): ngày thuộc năm N trừ quỹ N; ngày thuộc tháng 01/N+1 trừ quỹ N (sẽ thành tồn, còn hạn) trước, sau đó trừ quỹ N+1. Nếu quỹ N+1 **chưa được cấp** lúc gửi, chỉ chấp nhận khi quỹ N đủ, ngược lại báo NV tách đơn (*Đề xuất*, Q-4C-07).
- **BR-CN-05**: Chính sách thỏa thuận **nghỉ gộp tối đa 3 năm** (Đ.113.4) xung đột với hủy 31/03. Nếu được duyệt ngoại lệ thì gia hạn `NgayHetHan` theo NV bằng bút toán điều chỉnh (Q-4C-05).
- **BR-CN-06 (nghỉ việc)**: Khi QĐ thôi việc được áp dụng (M2/M3 đã có):
  - Định mức năm được tính lại theo tỷ lệ tháng đến ngày nghỉ.
  - `Còn được thanh toán = định mức tỷ lệ + tồn còn hạn − đã dùng`.
  - Bút toán `ThanhToanNghiViec` ghi số ngày âm, chuyển sang M5 tính tiền (PRD §7.2).
  - Nếu đã nghỉ **vượt** định mức tỷ lệ thì xử lý theo Q-4C-06.

## 8. Đơn nghỉ & luồng duyệt

### 8.1 Máy trạng thái (dùng `TrangThaiDon` – *Đã xác minh*)
```mermaid
stateDiagram-v2
    [*] --> ChoDuyet: Gửi (TamGiu số dư)
    ChoDuyet --> TBPDaDuyet: Duyệt cấp 1
    ChoDuyet --> TuChoi: Từ chối (HoanTamGiu)
    ChoDuyet --> DaHuy: NV hủy (HoanTamGiu)
    TBPDaDuyet --> DaDuyet: Không cần cấp 2 (HoanTamGiu + Tru)
    TBPDaDuyet --> ChoGMDuyet: CanDuyetCap2
    ChoGMDuyet --> DaDuyet: Duyệt cấp 2 (HoanTamGiu + Tru)
    ChoGMDuyet --> TuChoi: Từ chối (HoanTamGiu)
    DaDuyet --> DaHuy: Hủy trước kỳ chốt (HoanLai)
```
> `TBPDaDuyet` là trạng thái **trung gian tức thời** khi không cần cấp 2: hệ thống chuyển thẳng sang `DaDuyet` trong cùng giao dịch, lịch sử vẫn ghi 2 bước.

### 8.2 Quy tắc
- **BR-DN-01 – Tính số ngày**: hệ thống tự tính (NV không nhập tay) từ lịch của NV theo BR-NP-01.
  - BO: T2–T6, trừ `NgayLe`.
  - Xoay ca: ngày **có ca** trên lịch đã công bố (4A). Nếu ngày nghỉ chưa có lịch thì dự kiến theo mẫu xoay vòng; khi lịch công bố mà số ngày thay đổi, hệ thống tính lại và **điều chỉnh bút toán** (*Đề xuất*, Q-4C-03).
- **BR-DN-02 – Đơn vị**: phép năm theo **½ ngày** (buổi sáng / chiều, hoặc nửa đầu / nửa sau ca); nghỉ bù theo **giờ** (`DonNghiPhep.SoGio` – *Đã xác minh* có cột). Ca gãy: ½ ngày = một đoạn ca (Q-4C-03).
- **BR-DN-03 – Số dư**: chặn khi vượt số dư khả dụng của quỹ (phép năm, nghỉ bù); loại có giới hạn sự kiện thì kiểm theo giới hạn.
- **BR-DN-04 – Trùng lặp**: chặn đơn nghỉ chồng ngày với đơn nghỉ khác (trạng thái ≠ `TuChoi` / `DaHuy`) của cùng NV. Cảnh báo nếu chồng phiếu OT.
- **BR-DN-05 – Kỳ chốt**: không gửi / duyệt / hủy đơn có ngày thuộc kỳ công đã chốt (PRD §6.3). Gửi **hồi tố** (ngày đã qua) được phép trong kỳ chưa chốt (ốm đột xuất), cần lý do (*Đề xuất*).
- **BR-DN-06 – Cấp 2** (`DonTu.CanDuyetCap2` – *Đã xác minh*): nghỉ liên tục > **5 ngày** (PRD) hoặc nghỉ không lương > ngưỡng (tham số) ⇒ GM / HR duyệt (Q-4C-09).
- **BR-DN-07 – Không tự duyệt**: người duyệt ≠ người gửi. Đơn của **TBP** chuyển lên HR (cấp 1) / GM (Q-4C-08). Trưởng bộ phận vắng thì HR duyệt thay (đã có `DON.DUYET` T).
- **BR-DN-08 – Hủy**:
  - NV hủy khi `ChoDuyet`.
  - Đơn `DaDuyet` mà **chưa tới ngày nghỉ**: NV hủy và TBP xác nhận (*Đề xuất* tối giản: NV tự hủy, TBP nhận thông báo).
  - Đã bắt đầu nghỉ: chỉ HR / TBP hủy hoặc rút ngắn (tách đơn), có lý do.
  - Đơn thuộc kỳ đã chốt: chặn (Q-4C-15).
- **BR-DN-09 – Lịch**: đơn được duyệt ⇒ lịch / ngày công của các ngày đó mang trạng thái `NghiPhep` / `NghiBu` (PRD §5.5). Phân ca vào ngày đã duyệt nghỉ bị chặn (PRD §5.4 ⛔). Phần này 4A/4B đọc từ 4C.
- **BR-DN-10 – Định biên**: cảnh báo (không chặn) khi đơn làm bộ phận dưới định biên ca (4A `DinhBien`).
- **BR-DN-11 – Lịch sử**: mọi bước ghi `LichSuDuyet` (*Đã xác minh*) gồm ý kiến / lý do; từ chối bắt buộc lý do.

## 9. Tăng ca (OT)

### 9.1 Lập & duyệt phiếu
- **BR-OT-01**: Phiếu OT do **TBP lập cho NV** (mặc định) hoặc NV tự đăng ký (Q-4C-10). Gồm ngày, giờ từ–đến (cho phép qua đêm), lý do, hình thức bù (`HinhThucBuOT` – *Đã xác minh*).
- **BR-OT-02**: OT **chỉ được công nhận khi có phiếu đã duyệt** (PRD §5.5). Phiếu nên duyệt **trước** khi làm. Phiếu **sau** (sự cố đột xuất) được phép trong N ngày và trước khi chốt công (*Đề xuất* N = 3, Q-4C-10).
- **BR-OT-03 – Giờ được công nhận** = phần giao giữa khoảng trên phiếu và giờ làm thực tế (4B), **ngoài** giờ ca chuẩn. Giờ dư không có phiếu chỉ hiển thị, không trả (PRD §5.5).

### 9.2 Xác định giờ OT theo nhóm lao động
| Nhóm | Ngày làm việc | Ngày nghỉ hằng tuần | Ngày lễ |
|---|---|---|---|
| BO | Giờ ngoài khung 8h ca HC (T2–T6) | T7, CN: mọi giờ làm là OT nghỉ tuần | Mọi giờ làm là OT lễ |
| Xoay ca | Giờ vượt **độ dài ca được phân** trong ngày (PRD §6.4) | Ngày **OFF theo lịch**: mọi giờ làm là OT nghỉ tuần | **Mọi giờ làm ngày lễ là OT lễ, kể cả trong ca được phân** (*Theo luật – cần xác nhận*; Q-4C-11) |

### 9.3 Phân đoạn ca qua đêm (*Đề xuất*, Q-4C-11)
PRD §5.1 quy ước "ca qua nửa đêm thuộc **ngày bắt đầu**". Quy ước này hợp lý cho **lịch và ngày công**, nhưng nếu áp cho **hệ số OT** thì sai khi ca vắt sang ngày lễ hoặc ngày nghỉ tuần (ví dụ 6 ở §9.5).

**Khuyến nghị**:
- Phiếu OT vẫn gắn `NgayOT` = ngày bắt đầu (lịch, báo cáo).
- Engine **chia khoảng thời gian thành các đoạn** tại mốc **00:00** (đổi loại ngày theo ngày lịch thực) và **22:00 / 06:00** (đêm).
- Mỗi đoạn lấy *loại ngày* của ngày lịch chứa nó (với NV xoay ca, ngày nghỉ tuần theo lịch của NV) và cờ *đêm*.
- Kết quả lưu thành **chi tiết phân đoạn** (§14) để M5 nhân hệ số, không tính lại.

### 9.4 Hệ số (tham số có ngày hiệu lực – *Theo luật – cần xác nhận*)
| Đoạn | Công thức hệ số trên lương giờ (L) | Ví dụ giá trị |
|---|---|---|
| OT ngày thường, ban ngày | 150% | 150% |
| OT ngày nghỉ tuần, ban ngày | 200% | 200% |
| OT ngày lễ, ban ngày | 300% (+ lương ngày lễ, đã nằm trong lương tháng) | 300% |
| OT ban đêm | `H_OT + 30% + 20% × H_ngày` với `H_ngày` = hệ số giờ ban ngày **của chính ngày đó**: 100% nếu ngày thường và ban ngày không OT · 150% nếu ngày thường và ban ngày có OT · 200% ngày nghỉ tuần · 300% ngày lễ | 200% · 210% · 270% · 390% |
| Làm đêm trong giờ chuẩn (không OT) | +30% – **phụ cấp đêm**, lấy từ ngày công (4B / M5), không qua phiếu OT | 30% |

> Sai lệch PRD §6.4: dòng "OT ban đêm = hệ số OT + 30% + 20% × đơn giá giờ ngày" thiếu phần 20% nhân theo hệ số ban ngày của ngày đó. Đề xuất sửa PRD v0.12 theo bảng trên.

**Đơn giá giờ (L)**: PRD §7.2 dùng `LuongCoBan / NgayCongChuan / 8`. Theo NĐ 145 Đ.55, căn cứ là lương **thực trả theo công việc** (mức lương + phụ cấp lương + khoản bổ sung) ⇒ có thể phải gồm **lương hiệu quả** và phụ cấp có tính chất lương. Đây là quyết định của M5 nhưng ảnh hưởng nghĩa vụ pháp lý ⇒ **Q-4C-12 (High)**. 4C chỉ xuất **giờ đã phân loại**, không xuất tiền.

### 9.5 Ví dụ tính tay (giả định L = 40.000 ₫/giờ)
| # | Tình huống | Phân đoạn | Hệ số | Giờ × hệ số | Tiền |
|---|---|---|---|---|---|
| 1 | BO, thứ Ba thường, OT 18:00–21:00 | 3h ngày thường | 150% | 4,5L | 180.000 |
| 2 | BO, thứ Bảy, 08:00–12:00 | 4h nghỉ tuần | 200% | 8L | 320.000 |
| 3 | Xoay ca, ca 14–22 rồi OT 22:00–24:00 (ngày thường, ban ngày không OT) | 2h đêm ngày thường | 150+30+20×100 = 200% | 4L | 160.000 |
| 4 | BO, thứ Tư, OT 19:00–23:00 | 3h ngày (19–22) + 1h đêm (22–23, ban ngày **có** OT) | 150% ; 150+30+20×150 = 210% | 4,5L + 2,1L = 6,6L | 264.000 |
| 5 | Xoay ca, ngày OFF D (thứ Sáu), ca đêm 22:00 D → 06:00 D+1 (D+1 là ngày làm việc) | **A (khuyến nghị)**: 2h đêm nghỉ tuần + 6h đêm ngày thường | 270% ; 200% | 5,4L + 12L = 17,4L | 696.000 |
|   |   | B (theo ngày bắt đầu): 8h đêm nghỉ tuần | 270% | 21,6L | 864.000 |
| 6 | Xoay ca, ca đêm **được phân** 22:00 ngày 31/12/2026 (thứ Năm) → 06:00 01/01/2027 (Tết DL) | A: 22–24 trong giờ chuẩn ngày thường ⇒ chỉ phụ cấp đêm 30%; 00–06 = 6h **OT lễ đêm** | 390% | 23,4L (+ phụ cấp đêm 2h) | 936.000 |
|   |   | B: cả ca thuộc 31/12 ⇒ không có OT lễ | – | 0 | **thiệt NLĐ ⇒ không chấp nhận** |
| 7 | Xoay ca, ca sáng 06–14 ngày 30/4 | 8h OT lễ | 300% | 24L | 960.000 |
|   | – nếu chọn nghỉ bù (PRD §6.5) | 8h vào quỹ nghỉ bù + **trả phần chênh** 200% (NĐ 145 Đ.55) | 200% | 16L | 640.000 + 8h nghỉ bù |
| 8 | BO, thứ Tư, OT 18:00–23:00 (5h) | Vượt **50% giờ bình thường/ngày** (> 4h với ngày 8h) | – | **Chặn** (BR-OT-06) | – |

### 9.6 Trần & cảnh báo
- **BR-OT-04**: ≤ 40h/tháng, ≤ 200h/năm (PRD #3). Phiếu làm vượt ⇒ **chặn**. Từ **80%** trần ⇒ cảnh báo, phiếu bắt buộc cấp 2 (PRD §6.4).
  - Sai lệch PRD: §6.3 vẽ "OT > 40h/tháng ⇒ GM duyệt" trong khi §6.4 nói vượt trần thì chặn. Đề xuất thống nhất **chặn**; GM duyệt chỉ cho khoảng 80–100%.
- **BR-OT-05**: Trần tính trên **giờ phiếu đã duyệt + chờ duyệt** (dự kiến), khi chốt công thì theo **giờ được công nhận**.
- **BR-OT-06**: Theo ngày:
  - Ngày làm việc: OT ≤ 50% giờ bình thường của ngày (ca 8h ⇒ ≤ 4h) và tổng ≤ 12h.
  - Ngày nghỉ tuần / lễ: tổng ≤ 12h.
  - Nghỉ giữa hai ca ≥ 12h (PRD §5.4) – kiểm tra cùng 4A.
- **BR-OT-07 – Rủi ro lễ Tết**: theo §9.2, NV xoay ca làm 5 ngày Tết AL × 8h = **40h**, đã chạm trần tháng chỉ với ca được phân ⇒ không thể OT thêm. Cần HR / pháp chế xác nhận giờ làm ngày lễ trong ca được phân **có tính vào trần OT không** (**Q-4C-11, High**).

## 10. Nghỉ bù

### 10.1 Nguồn cộng quỹ (quỹ đơn vị giờ – *Đã xác minh* `LoaiQuyNghi.NghiBu`)
| Nguồn | Điều kiện | Số giờ cộng | Phần trả tiền |
|---|---|---|---|
| Phiếu OT chọn `NghiBu` | Phiếu duyệt **và** giờ được công nhận sau chốt công (*Đề xuất*: ghi `TamGiu` khi duyệt, chuyển `QuyDoiOT` khi chốt; Q-4C-13) | giờ công nhận × hệ số quy đổi (mặc định **1:1**, PRD §6.5) | **Phần chênh** (50% / 100% / 200% + đêm) – NĐ 145 Đ.55 (Q-4C-14) |
| Làm ngày lễ (xoay ca) | Cấu hình cho phép nghỉ bù lễ (PRD §6.5) | 1 ngày = giờ của ca | Phần chênh 200% |
| Ngày nghỉ tuần trùng ngày lễ (Đ.111) | BO: tự nghỉ bù vào ngày làm việc kế tiếp (lịch HC 4A tự dời). Xoay ca: ngày OFF trùng lễ ⇒ cộng **1 ngày nghỉ bù** (*Đề xuất*; Q-4C-16) | giờ ca chuẩn (8h) | – |
| Điều chỉnh HR | Có lý do | ± | – |

### 10.2 Sử dụng & hết hạn
- **BR-NB-01**: Đơn `NGHI_BU` theo **giờ**, trừ theo **FIFO hạn dùng**: bút toán sắp hết hạn trừ trước, một đơn có thể trừ nhiều nguồn.
- **BR-NB-02**: Hạn dùng = ngày cộng + tham số `NGHI_BU_HAN_THANG` (mặc định 3 tháng, PRD §6.5). Dùng theo **ngày nghỉ** ≤ hạn.
- **BR-NB-03**: Job hằng ngày: phần còn lại của bút toán hết hạn ⇒ `ChuyenTienHetHan` (−giờ). Kỳ lương kế tiếp trả **phần 100% còn lại** (phần chênh đã trả khi quy đổi), theo loại OT gốc của nguồn – M5.
- **BR-NB-04**: Nghỉ việc còn quỹ ⇒ `ThanhToanNghiViec` (PRD §6.5, §7.2).
- **BR-NB-05**: Hủy phiếu OT đã quy đổi khi giờ nghỉ bù **chưa dùng** ⇒ đảo bút toán (`ButToanGocId`). Nếu đã dùng ⇒ chặn hủy, HR điều chỉnh.

## 11. Số dư & self-service

| Màn hình / khối | Người xem | Nội dung |
|---|---|---|
| "Số dư nghỉ của tôi" | NV | Phép năm: định mức / đã dùng / chờ duyệt / còn lại, tách **tồn năm trước** (hạn 31/03); nghỉ bù: còn lại theo từng hạn; lịch sử bút toán |
| Thẻ cá nhân Dashboard | NV | Phép còn lại, nghỉ bù còn lại + giờ sắp hết hạn ≤ 30 ngày (PRD §2.3) |
| Đơn của tôi | NV | Đơn nghỉ, phiếu OT kèm trạng thái |
| Hàng chờ duyệt Dashboard | TBP, HR, GM | Đơn nghỉ, phiếu OT chờ đúng cấp, sắp theo ngày bắt đầu; duyệt nhanh (PRD §2.3) |
| Số dư NV | TBP (B), HR (T) | Bảng NV × quỹ; lọc NV sắp mất phép tồn (tháng 2–3), nghỉ bù sắp hết hạn |
| Báo cáo giờ OT | TBP, HR, GM, Kế toán | Giờ theo loại / đêm theo NV, bộ phận, tháng; % trần tháng / năm |

## 12. Dữ liệu trao đổi với đợt / module khác

| Với | 4C **cần nhận** | 4C **cung cấp** |
|---|---|---|
| 4A – Ca & lịch | Độ dài / đoạn giờ ca (`Ca`, `CaDoanGio`); lịch NV theo ngày (`LichLamViec`, gồm OFF); nhóm lao động; `NgayLe`; định biên | Ngày NV nghỉ đã duyệt (chặn phân ca); tín hiệu ngày nghỉ tuần trùng lễ cho BO (dời lịch HC) |
| 4B – Chấm công | Giờ vào / ra thực tế theo ngày công (`NgayCong`) | Trạng thái ngày `NghiPhep` / `NghiBu`; phiếu OT duyệt để tính giờ OT công nhận |
| 4C – Bảng công | – | Tổng công phép, nghỉ bù, lễ, việc riêng, không lương, BHXH; giờ OT theo loại × đêm (PRD §5.6) |
| M3 – Hợp đồng | `NgayVaoLam`, chức danh / điều kiện công việc, `luongApDungTheoNgay` (cho M5), QĐ thôi việc (ngày nghỉ) | – |
| M5 – Lương | – | Giờ OT phân đoạn; giờ nghỉ bù quy đổi (phần chênh); giờ nghỉ bù hết hạn; số ngày phép / giờ bù thanh toán khi nghỉ việc |
| M6 / §7.5 – BHXH | – | Tín hiệu tháng có ≥ 14 ngày không lương / ốm / thai sản ⇒ biến động tạm dừng / tăng lại; liên kết đơn nghỉ với `HoSoHuongCheDo` (*Đã xác minh* có `DonTuId`) |

## 13. Danh sách chức năng → yêu cầu → API dự kiến → màn hình

API ghi **Planned**, lấy tên theo PRD §9.2 / ROADMAP; tên mới đánh dấu *(đề xuất)*.

| Mã FR | Chức năng | BR chính | API dự kiến (Planned) | Màn hình |
|---|---|---|---|---|
| FR-NP-01 | Danh mục loại nghỉ cấu hình | §5 | `danhSachLoaiNghi`, `capNhatLoaiNghi` *(đề xuất)* | Cấu hình › Loại nghỉ |
| FR-NP-02 | Gửi đơn nghỉ (tính số ngày, kiểm số dư, trùng, kỳ chốt) | BR-DN-01…05 | `guiDonNghiPhep`, `tinhSoNgayNghi` *(đề xuất – xem trước)* | Trang gửi đơn |
| FR-NP-03 | Duyệt / từ chối cấp 1 – 2 | BR-DN-06, 07, 11 | `duyetDon`, `tuChoiDon`, `donChoDuyet` | Hộp đơn chờ duyệt, hàng chờ Dashboard |
| FR-NP-04 | Hủy / rút ngắn đơn | BR-DN-08, BR-CN-03 | `huyDon` | Chi tiết đơn |
| FR-NP-05 | Danh sách đơn, đơn của tôi | – | `danhSachDonNghi`, `donCuaToi` *(đề xuất)* | Danh sách, Đơn của tôi |
| FR-PN-01 | Định mức phép theo chức danh / NV | BR-PN-01…04 | `capNhatDinhMucPhep` *(đề xuất)* | Cấu hình |
| FR-PN-02 | Job cấp phép năm & tích lũy năm đầu | §6.2 | `capPhepNam` (job + chạy tay) | Theo dõi job |
| FR-PN-03 | Job hủy phép tồn 01/04 | BR-CN-02 | job | – |
| FR-PN-04 | Điều chỉnh số dư thủ công | BR-PN-03 | `dieuChinhSoDuNghi` *(đề xuất)* | Số dư NV |
| FR-PN-05 | Chốt phép khi nghỉ việc | BR-CN-06, BR-NB-04 | hook trong `apDungQuyetDinh` (thôi việc) | – |
| FR-PN-06 | Số dư & sổ bút toán | BR-PN-07 | `soDuNghiCuaToi`, `soDuNghiNhanVien` | Số dư của tôi / NV |
| FR-OT-01 | Lập / đăng ký phiếu OT | BR-OT-01, 02 | `taoPhieuOT` | Phiếu OT |
| FR-OT-02 | Phân đoạn & phân loại OT | §9.2–9.4 | (nội bộ, trả trong `PhieuOT.phanDoan`) | Chi tiết phiếu |
| FR-OT-03 | Kiểm trần ngày / tháng / năm, cảnh báo 80% | BR-OT-04…07 | `kiemTraTranOT` *(đề xuất)* | Form phiếu (thanh trần) |
| FR-OT-04 | Duyệt phiếu OT | BR-DN-07 | `duyetDon`, `tuChoiDon` | Hàng chờ |
| FR-OT-05 | Đối chiếu giờ thực tế | BR-OT-03 | (khi chốt công – lát cắt bảng công) | Bảng công |
| FR-OT-06 | Báo cáo giờ OT | – | `danhSachPhieuOT`, `baoCaoGioOT` *(đề xuất)* | Báo cáo |
| FR-NB-01 | Chọn trả tiền / nghỉ bù | §10.1 | trong `taoPhieuOT` / `quyDoiOTSangNghiBu` | Form phiếu |
| FR-NB-02 | Ghi quỹ nghỉ bù (OT, lễ, lễ trùng nghỉ tuần) | §10.1 | `quyDoiOTSangNghiBu`, job | – |
| FR-NB-03 | Đơn nghỉ bù theo giờ | BR-NB-01, 02 | `guiDonNghiPhep` (loại `NGHI_BU`) | Trang gửi đơn |
| FR-NB-04 | Job hết hạn nghỉ bù | BR-NB-03 | job | – |

## 14. Thay đổi dữ liệu dự kiến (*Đề xuất* – chưa migration)

| Đối tượng | Thay đổi | Lý do |
|---|---|---|
| `LoaiNghiPhep` (mới) | Mã, tên, nhóm (`LoaiNghi`), trả lương, quỹ trừ, đơn vị tối thiểu, giới hạn / sự kiện, đếm ngày (làm việc / lịch), cần giấy tờ, cần cấp 2 > N ngày, thứ tự, đang dùng | §5, Q-4C-01 |
| `DonNghiPhep` | + `LoaiNghiPhepId`; + `BuoiBatDau` / `BuoiKetThuc` (cả ngày / ½ đầu / ½ sau); + `ChiTietNgay` (bảng con ngày × số lượng, để tính lại khi lịch đổi và tách theo kỳ / năm) | BR-DN-01, 02, BR-CN-04 |
| `PhieuOT` | Giữ các cột hiện có; + bảng con **`PhieuOTPhanDoan`** (từ–đến, ngày lịch, loại ngày, cờ đêm, có OT ban ngày, số giờ, `HeSo` snapshot); + `GioCongNhan` | §9.3, 9.4 |
| `SoDuNghi` | Đủ cột (*Đã xác minh*). Bổ sung index chống trùng job (`NhanVienId, LoaiQuy, LoaiButToan, NamPhep` cho `CapPhep` / `HuyPhepTon`); FK nguồn nghỉ bù → `PhieuOT` qua `DonTuId` ✔ | BR-CN-02 |
| `DinhMucPhep` (mới) hoặc cột trên `ChucDanh` | Định mức cơ bản 12 / 14 / 16, ghi đè theo NV | BR-PN-01 |
| `ThamSoHeThong` | `PHEP_NAM_CO_BAN`, `PHEP_THAM_NIEN_SO_NAM` (5), `PHEP_TON_HAN` (31/03), `NGHI_BU_HAN_THANG` (3), `NGHI_BU_HE_SO_QUY_DOI` (1), `OT_TRAN_THANG` (40), `OT_TRAN_NAM` (200), `OT_TRAN_NGAY_TY_LE` (50%), `OT_TRAN_NGAY_GIO` (12), `OT_CANH_BAO_TY_LE` (80%), `OT_HE_SO_*`, `OT_DEM_TU` / `DEN`, `DON_CAP2_SO_NGAY` (5), `OT_PHIEU_SAU_SO_NGAY` (3) | §6, §9, §10 |
| `DanhSachQuyen` | + `PHEP.QUAN_LY` (và có thể `OT.TAO`) | Q-4C-20 |
| Dashboard | + loại hàng chờ đơn nghỉ / phiếu OT (enum `LoaiYeuCauDuyet` đang tới 11) | §11 |

## 15. Tiêu chí nghiệm thu (rút gọn) & tình huống kiểm thử nghiệp vụ

1. NV đủ năm nhận 12 ngày ngày 01/01. NV tròn 5 năm nhận định mức đúng theo Q-4C-04. NV vào 15/07 nhận phép tích lũy theo tháng, cuối năm làm tròn theo NĐ 145 Đ.66.
2. Đơn nghỉ trừ phép tồn trước. Đơn vắt 31/03 tách đúng quỹ. Ngày 01/04 phép tồn còn lại bị hủy; chạy job lần 2 không hủy thêm.
3. Gửi → từ chối / hủy hoàn đúng số dư. Duyệt → `Tru` đúng `NamPhep`. Số dư không âm.
4. Đơn > 5 ngày đi qua cấp 2. TBP không tự duyệt đơn của mình. Đơn thuộc kỳ đã chốt bị chặn.
5. Đơn phủ ngày lễ / OFF chỉ tính ngày làm việc. Nghỉ ½ ngày trừ 0,5.
6. 8 ví dụ OT ở §9.5 cho ra đúng giờ × hệ số (kiểm thử đơn vị engine phân đoạn), gồm ca 22:00 31/12 → 06:00 01/01.
7. Phiếu làm OT vượt 40h/tháng bị chặn; ≥ 80% bắt buộc GM; 5h OT trong ngày làm việc 8h bị chặn.
8. Phiếu chọn nghỉ bù cộng đúng giờ, hạn = +3 tháng. Đơn nghỉ bù trừ FIFO. Hết hạn sinh `ChuyenTienHetHan`.
9. NV nghỉ việc: số ngày phép / giờ bù cần thanh toán đúng (đầu vào M5).
10. Tháng có 14 ngày không lương phát tín hiệu tạm dừng BHXH (kiểm thử tích hợp với §7.5).
11. TBP chỉ thấy đơn / số dư bộ phận; NV chỉ thấy của mình; i18n vi / en / fr cho mọi nhãn & mã thông báo.

## 16. Rủi ro

| Rủi ro | Mức | Giảm thiểu |
|---|---|---|
| Đơn giá OT chỉ dựa lương cơ bản thấp hơn căn cứ luật (NĐ 145 Đ.55) | **High** | Q-4C-12; tham số hóa thành phần đơn giá ở M5 |
| Quy đổi nghỉ bù 1:1 không trả phần chênh ⇒ vi phạm | **High** | Q-4C-14; phần chênh luôn trả tiền |
| Giờ làm ngày lễ trong ca được phân tính vào trần ⇒ chạm trần dịp Tết, vận hành 24/7 bị chặn | **High** | Q-4C-11; ý kiến pháp chế, có thể cấu hình |
| Lịch xoay ca chưa công bố khi NV gửi đơn xa ⇒ số ngày sai | Medium | Tính dự kiến + điều chỉnh khi công bố (BR-DN-01) |
| Ca qua đêm phân loại sai hệ số | Medium | Engine phân đoạn + bộ test §9.5 |
| Job chạy trùng / lỗi giữa chừng làm sai sổ | Medium | Idempotent + transaction theo NV + log job |
| Dữ liệu phép trước go-live (tồn, thâm niên bị trừ) | Medium | Màn hình / Excel nhập số dư đầu kỳ (bút toán `DieuChinh`) – Q-4C-19 |
| Luật thay đổi (danh mục nghỉ, hệ số, trần) | Low | Bảng cấu hình + tham số có ngày hiệu lực |

## 17. Câu hỏi cần chốt (Q-4C)

| ID | Câu hỏi | Mức | Đề xuất BA | Ảnh hưởng |
|---|---|---|---|---|
| Q-4C-01 | Loại nghỉ: bảng cấu hình (đề xuất) hay giữ enum cứng 7 giá trị? Có thêm nghỉ chính sách riêng (sinh nhật…)? | Medium | Bảng `LoaiNghiPhep`, giữ enum làm nhóm | DB, UI cấu hình |
| Q-4C-02 | Cách cấp phép: đủ năm cấp 01/01 + năm đầu tích lũy tháng (đề xuất), hay tích lũy tháng cho mọi NV? | High | Lai như §6.2 | Job, số dư |
| Q-4C-03 | Đơn vị & cách đếm: phép ½ ngày, bù theo giờ; ca gãy ½ = một đoạn; việc riêng (3 ngày kết hôn…) đếm **ngày làm việc** hay **ngày lịch**? Xoay ca chưa có lịch thì dự kiến theo mẫu? | High | ½ ngày / giờ; việc riêng theo ngày làm việc; dự kiến theo mẫu + điều chỉnh | Engine tính ngày |
| Q-4C-04 | Định mức 14 / 16 ngày áp cho chức danh nào? Thâm niên tính từ `NgayVaoLam` (gồm thử việc)? +1 ngày năm tròn 5 năm: cả năm hay tỷ lệ tháng? | High | Theo chức danh; từ ngày vào làm gồm thử việc; tỷ lệ tháng | Định mức |
| Q-4C-05 | Có áp dụng thỏa thuận **nghỉ gộp tối đa 3 năm** (Đ.113.4) như ngoại lệ, hay mọi phép tồn đều hủy 31/03 (PRD #5)? | Medium | Giữ hủy 31/03, ngoại lệ do HR gia hạn từng NV | BR-CN-05 |
| Q-4C-06 | Cho **ứng phép** (số dư âm) không? NV nghỉ việc đã nghỉ vượt định mức tỷ lệ: trừ lương hay bỏ qua? | Medium | Không ứng phép; nghỉ việc vượt ⇒ không trừ lương (tránh tranh chấp) – cần pháp chế | Kiểm số dư, M5 |
| Q-4C-07 | Đơn có ngày thuộc năm sau khi quỹ năm sau chưa cấp: chặn phần vượt hay cấp sớm quỹ năm sau (job 01/12)? | Low | Chặn, NV tách đơn | BR-CN-04 |
| Q-4C-08 | HR có được **lập đơn hộ** NV (hiện HR không có `DON.TAO`)? Đơn của TBP do ai duyệt cấp 1 (HR hay GM)? | Medium | HR lập hộ được (thêm `DON.TAO` T cho HR); đơn TBP ⇒ HR duyệt, > 5 ngày ⇒ GM | Quyền, luồng |
| Q-4C-09 | Ngưỡng cấp 2: nghỉ > 5 ngày (PRD) áp mọi loại hay chỉ phép năm / không lương? Nghỉ BHXH có cần cấp 2? | Medium | Áp phép năm + không lương; BHXH chỉ cấp 1 | `CanDuyetCap2` |
| Q-4C-10 | NV có tự đăng ký OT không, hay chỉ TBP lập? Phiếu OT **sau** sự kiện tối đa mấy ngày? | Medium | TBP lập là chính, NV đăng ký được; phiếu sau ≤ 3 ngày & trước chốt | Quyền `OT.TAO`, BR-OT-02 |
| Q-4C-11 | (a) Ca qua đêm: phân loại hệ số theo **đoạn thực tế qua 00:00** (đề xuất A) thay vì cả ca theo ngày bắt đầu? (b) Giờ NV xoay ca làm **trong ca được phân vào ngày lễ**: tự công nhận OT lễ không cần phiếu, và **có tính vào trần** 40h/200h không? | **High** | (a) A; (b) tự công nhận, xin ý kiến pháp chế về trần | Engine, trần, vận hành Tết |
| Q-4C-12 | Đơn giá giờ OT gồm **lương hiệu quả / phụ cấp** (NĐ 145 Đ.55) hay chỉ lương cơ bản (PRD §7.2)? | **High** | Theo luật: lương thực trả theo công việc; chốt ở M5 nhưng ghi nhận từ nay | M5, chi phí |
| Q-4C-13 | Quỹ nghỉ bù cộng khi phiếu **duyệt** hay khi **chốt công** (giờ thực tế)? | Medium | Tạm giữ khi duyệt, chính thức khi chốt | Số dư, sử dụng sớm |
| Q-4C-14 | Khi chọn nghỉ bù, công ty **trả phần chênh** (50% / 100% / 200% + đêm) như NĐ 145 Đ.55? (PRD §6.5 hiện chỉ quy đổi 1:1) | **High** | Có – phần chênh luôn trả tiền | M5, PRD §6.5 |
| Q-4C-15 | Hủy đơn đã duyệt: NV tự hủy trước ngày nghỉ (đề xuất) hay cần TBP duyệt hủy? Sau khi đã nghỉ: chỉ HR? | Low | NV tự hủy trước ngày nghỉ; sau đó TBP / HR | Luồng |
| Q-4C-16 | Xoay ca có ngày OFF trùng ngày lễ: cộng 1 ngày nghỉ bù (đề xuất) hay TBP tự xếp ngày nghỉ thay thế trong lịch? Hạn dùng? | Medium | Cộng quỹ nghỉ bù 8h, hạn như nghỉ bù | §10.1 |
| Q-4C-17 | Giấy tờ (giấy ốm, ĐKKH, khai sinh) có **bắt buộc tải lên** không, hạn bổ sung? | Low | Không bắt buộc khi gửi; cảnh báo khi chốt công | Upload, BR-NP-03 |
| Q-4C-18 | Hệ số quy đổi nghỉ bù khác 1:1 (VD OT 200% ⇒ 2h nghỉ)? Hạn nghỉ bù 3 tháng? | Low | 1:1, 3 tháng (PRD) | Tham số |
| Q-4C-19 | Số dư đầu kỳ khi go-live (phép tồn, phép năm đã dùng, nghỉ bù): nhập Excel hay nhập tay? Ngày chốt số dư? | Medium | Import Excel một lần ⇒ bút toán `DieuChinh` | Go-live |
| Q-4C-20 | Thêm quyền `PHEP.QUAN_LY` (cấu hình, điều chỉnh số dư) cho HR? | Low | Có | Quyền, menu |
| Q-4C-21 | Danh mục `NgayLe` 2027 (Tết AL, ngày hoán đổi theo thông báo) do HR nhập ở 4A – có cần ngày "nghỉ có hưởng lương" do công ty quyết định thêm (VD 24/12)? | Low | Cho phép thêm, cờ "theo luật / theo công ty" | 4A, hệ số 300%? |
| Q-4C-22 | Thống nhất PRD §6.3 ("OT > 40h ⇒ GM duyệt") với §6.4 ("vượt trần ⇒ chặn") | Low | Chặn; GM duyệt khoảng 80–100% | PRD v0.12 |

### Đề xuất cập nhật PRD v0.12 (sau khi chốt Q-4C)
- §6.1: thay bằng danh mục §5.
- §6.2: thêm BR-PN-01…07, cách cấp §6.2.
- §6.3: luồng §8.1 + BR-DN-*.
- §6.4: phân đoạn §9.3, bảng hệ số §9.4 (OT đêm), trần ngày (BR-OT-06), sửa mâu thuẫn Q-4C-22.
- §6.5: phần chênh khi nghỉ bù, nghỉ bù lễ trùng nghỉ tuần.
- §6.6: số dư / chờ duyệt / tồn.
- §1.4: bổ sung Đ.111.3, Đ.115, NĐ 145 Đ.55 / 57 / 65 / 66.
- §7.2: ghi chú đơn giá OT (Q-4C-12).
