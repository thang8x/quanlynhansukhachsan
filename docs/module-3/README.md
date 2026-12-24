# Module 3 – Hợp đồng lao động

> PRD: [§4](../PRD.md#4-phân-hệ-2--hợp-đồng-lao-động) (v0.7 – 2026-12-23: lương thỏa thuận, đề xuất tăng lương) · Phân tích đợt 3B: [analyze/](analyze/README.md) · Lộ trình: [ROADMAP M3](../ROADMAP.md#m3--hợp-đồng-lao-động) · Kế thừa: [Module 2](../module-2/README.md)
> Trạng thái: **phân tích – thiết kế** (2026-12-21) · Chưa viết code. Tiến độ: [TIEN_DO.md](TIEN_DO.md)

Module 3 quản lý **vòng đời hợp đồng lao động và phụ lục** – từ lập, trình duyệt, **in trình ký theo mẫu Word**, xác nhận đã ký, hiệu lực, tới hết hạn / chấm dứt – và cung cấp **lương & phụ cấp áp dụng tại một ngày bất kỳ** làm nền dữ liệu cho tính lương (M5) và BHXH.

## 1. Bộ tài liệu (theo quy trình CLAUDE.md)

| # | Tài liệu | Giai đoạn | Nội dung |
|---|---|---|---|
| 1 | [01-dac-ta-yeu-cau.md](01-dac-ta-yeu-cau.md) | Phân tích yêu cầu | Tác nhân, use case, yêu cầu chức năng (FR), quy tắc nghiệp vụ (BR), từ điển dữ liệu form, NFR |
| 2 | [02-thiet-ke-nghiep-vu.md](02-thiet-ke-nghiep-vu.md) | Thiết kế nghiệp vụ | Máy trạng thái, luồng xử lý, sơ đồ trình tự, ngoại lệ |
| 3 | [03-thiet-ke-csdl.md](03-thiet-ke-csdl.md) | Thiết kế BE – dữ liệu | Delta CSDL, seed, view, kế hoạch migration |
| 4 | [04-thiet-ke-api.md](04-thiet-ke-api.md) | Thiết kế BE – API | SDL GraphQL, endpoint tệp, trường trộn mẫu, mã lỗi |
| 5 | [05-thiet-ke-giao-dien.md](05-thiet-ke-giao-dien.md) | Thiết kế FE | Sitemap, quy tắc trang / drawer, wireframe, i18n & mã thông báo |
| 6 | [06-ke-hoach-trien-khai.md](06-ke-hoach-trien-khai.md) | Kế hoạch | WBS theo đợt 3A–3F, phụ thuộc, ước lượng, cổng chất lượng |
| 7 | [07-ke-hoach-kiem-thu.md](07-ke-hoach-kiem-thu.md) | Kiểm thử | Test case ↔ FR, E2E Playwright, UAT |
| – | [TIEN_DO.md](TIEN_DO.md) | Theo dõi | Trạng thái task, nhật ký, nợ kỹ thuật |

## 2. Phạm vi

| Lát cắt | Nội dung | Đợt |
|---|---|---|
| 3.1 | Danh mục phụ cấp (`LoaiPhuCap`), thông tin đơn vị, người ký đại diện, tham số hợp đồng | 3A |
| 3.2 | Hợp đồng: lập, sửa nháp, trình duyệt, GM duyệt / trả lại, hủy | 3B |
| 3.3 | **Mẫu văn bản (.docx) có trường trộn** cho HĐ & phụ lục; **in trình ký**; xác nhận đã ký (bản scan); kích hoạt | 3C |
| 3.4 | Phụ lục hợp đồng (lương, phụ cấp, chức danh); **lương áp dụng theo ngày**; tích hợp QĐ (`THAY_DOI_LUONG`, bổ nhiệm/miễn nhiệm, thôi việc) và tuyển dụng (HĐ thử việc nháp khi tiếp nhận) | 3D |
| 3.5 | Job hết hạn / tự kích hoạt, cảnh báo & Dashboard, biến động BHXH tăng / điều chỉnh / giảm | 3E |
| 3.6 | Seed dữ liệu mẫu, E2E, UAT | 3F |

**Ngoài phạm vi M3**
- Ký số / hợp đồng điện tử (chỉ in ký giấy + lưu bản scan) – backlog.
- Tính lương, bảng lương (M5); chấm công, ca (M4) – M3 chỉ cung cấp dữ liệu lương áp dụng.
- Kê khai BHXH (tạo hồ sơ D02-LT) – M3 chỉ sinh biến động `ChoKeKhai`; kê khai ở lát cắt BHXH.
- Soạn mẫu trực tiếp trên web (đã chốt dùng Word).

## 3. Quyết định thiết kế

| Mã | Quyết định | Lý do |
|---|---|---|
| D1 | Enum `TrangThaiHopDong` **chỉ nối cuối**: giữ `Nhap 1, HieuLuc 2, HetHan 3, ChamDut 4`, thêm `ChoDuyet 5, ChoKy 6, DaKy 7, DaHuy 8` | Unique "1 HĐ hiệu lực/NV" và CHECK đang dùng `TrangThai = 2`; đánh số lại làm hỏng dữ liệu |
| D2 | HĐ chỉ **hiệu lực khi đã ký và ngày hiệu lực ≤ hôm nay**; ký trước ngày hiệu lực ⇒ `DaKy`, job sáng sớm tự kích hoạt | Đúng pháp lý; cùng mẫu job áp dụng QĐ của M2 |
| D3 | Luồng ký: **Lập → trình GM duyệt online → in bản trình ký → ký giấy → HR tải bản scan & xác nhận → hiệu lực** (chốt 2026-12-21) | GM kiểm soát lương trước khi in; bản giấy vẫn là bản pháp lý |
| D4 | Mẫu là **tệp Word .docx do HR tải lên**, trường trộn dạng `{{TenTruong}}`, bảng lặp `{{#PhuCap}}…{{/PhuCap}}` (chốt 2026-12-21). Trộn bằng **OpenXML SDK** trên server, chuẩn hóa run bị Word tách trước khi thay | HR giữ nguyên định dạng văn bản pháp lý quen thuộc; không cần Office trên server |
| D5 | Xuất **.docx** (luôn có) và **.pdf** (khi máy chủ cấu hình bộ chuyển đổi – LibreOffice headless). Không có ⇒ chỉ .docx | PDF từ .docx trong .NET thuần không đáng tin; tách rủi ro hạ tầng khỏi nghiệp vụ |
| D6 | Mẫu **có phiên bản**; mỗi lần in ghi `LichSuInVanBan` (mẫu + phiên bản + người ký + băm tệp); in lại cùng phiên bản ra văn bản giống hệt | Đối chiếu được bản đã trình ký; sửa mẫu không ảnh hưởng HĐ đã in |
| D7 | Bản in trình ký có **số HĐ, lần in, mã tra cứu** ở chân trang | Nhận diện bản cũ khi in lại sau khi sửa |
| D8 | **Người ký đại diện cấu hình được** (họ tên, chức vụ, giấy ủy quyền, hiệu lực), một người mặc định = GM (chốt 2026-12-21) | GM vắng / ủy quyền; mẫu tự điền đúng người ký |
| D9 | Phụ lục dùng chung khung trạng thái / in / ký với HĐ. Phụ lục **sinh từ QĐ** đã được GM ký ⇒ bỏ bước duyệt, vào thẳng `ChoKy` | Không duyệt hai lần cùng một thay đổi |
| D10 | Lương & phụ cấp tại ngày D = HĐ hiệu lực + phụ lục **đã hiệu lực** mới nhất có `NgayHieuLuc ≤ D`; truy vấn qua view `vw_LuongApDung` (quy tắc 5 CLAUDE.md) | Dùng lại cho M5 (tách ngày khi tăng lương giữa tháng) |
| D11 | **Giao diện**: thêm / sửa = **trang riêng** (khuôn `FormHoSoView` của M2: form trái + khung "trước khi lưu" phải, hỏi khi rời trang); **drawer chỉ để xem tóm tắt**; xóa / hủy / trả lại = `WinDialog` (yêu cầu người dùng 2026-12-21) | Form HĐ dài, có pháp lý – cần không gian và tránh mất dữ liệu |
| D12 | Quyền mới `HOP_DONG.DUYET` (49 – GM), `MAU_VAN_BAN.QUAN_LY` (50 – Admin, HR), `HOP_DONG.XEM_LUONG` (51 – Admin, HR, KT, GM, NV cá nhân); dùng lại `HOP_DONG.XEM` (có phạm vi), `HOP_DONG.QUAN_LY` | Tách người lập / người duyệt; mẫu là cấu hình pháp lý; hệ thống chưa có quyền xem lương mà TBP đang có `HOP_DONG.XEM` bộ phận |
| D13 | Mọi quy tắc pháp lý (thời hạn thử việc, ≤ 36 tháng, 2 lần XĐTH, 85%, lương tối thiểu vùng) **đọc tham số có ngày hiệu lực**, riêng thời hạn thử việc dùng lại `ThoiHanThuViec` (luật) | Không hard-code (skill `coding-conventions`) |

## 4. Trình tự triển khai

```mermaid
flowchart LR
    A0[3A Nền tảng<br/>phụ cấp, người ký,<br/>đơn vị, tham số] --> B0[3B Vòng đời HĐ<br/>& duyệt]
    B0 --> C0[3C Mẫu văn bản,<br/>in trình ký, xác nhận ký]
    C0 --> D0[3D Phụ lục, lương áp dụng,<br/>tích hợp QĐ & tuyển dụng]
    D0 --> E0[3E Job, cảnh báo,<br/>Dashboard, BHXH]
    E0 --> F0[3F Seed, E2E, UAT]
```

| Đợt | Task | Kết quả nghiệm thu |
|---|---|---|
| 3A | B3A.1–B3A.3 · F3A.1–F3A.2 | Danh mục phụ cấp, người ký, thông tin đơn vị, tham số chạy được |
| 3B | B3B.1–B3B.4 · F3B.1–F3B.3 | Lập HĐ → GM duyệt / trả lại; danh sách, chi tiết, tab HĐ trong hồ sơ NV |
| 3C | B3C.1–B3C.4 · F3C.1–F3C.3 | Tải mẫu .docx, in trình ký ra .docx/.pdf đúng dữ liệu, xác nhận đã ký → hiệu lực |
| 3D | B3D.1–B3D.4 · F3D.1–F3D.2 | Phụ lục trọn vòng đời; `luongApDungTheoNgay` đúng; QĐ thay đổi lương sinh phụ lục; tiếp nhận sinh HĐ thử việc nháp |
| 3E | B3E.1–B3E.3 · F3E.1 | Job hết hạn / tự kích hoạt; Dashboard cảnh báo HĐ thật; biến động BHXH sinh đúng |
| 3F | B3F.1 · T3F.1–T3F.2 | 100% NV mẫu có HĐ hiệu lực; E2E xanh; UAT ký |

## 5. Ma trận truy vết (tóm tắt)

| Lát cắt | FR | Thiết kế | Task | TC |
|---|---|---|---|---|
| 3.1 | FR-PC-01…03, FR-DV-01, FR-KY-01…02 | 02 §1, 03 §3.4–3.5, §4, §6 | B3A.*, F3A.1 | TC-PC-*, TC-KY-*, TC-DV-01 |
| 3.2 | FR-HD-01…09, 13…18, FR-CN-01, FR-TH-04 | 02 §2–3 | B3B.*, F3B.* | TC-HD-01…12, 17…21, TC-CN-01, E2E-31/32/36/37 |
| 3.3 | FR-MAU-01…07, FR-IN-01…06, FR-HD-10…12 | 02 §4–6 | B3C.*, F3C.*, D3C.1 | TC-MAU-*, TC-IN-*, TC-HD-13…16, E2E-33/34 |
| 3.4 | FR-PL-01…08, FR-LG-01…02, FR-TH-01…03 | 02 §7–8, §11–12 | B3D.*, F3D.* | TC-PL-*, TC-LG-*, TC-TH-*, E2E-35 |
| 3.5 | FR-CB-01…04, FR-BH-01…03 | 02 §9–10 | B3E.*, F3E.1 | TC-CB-*, TC-BH-* |
| 3.6 | (toàn bộ) | 07 §4–6 | B3F.1, T3F.* | E2E-31…38, UAT |

## 6. Definition of Done – Module 3
- [ ] Mọi FR mức **M** có test tương ứng xanh (U/I) và kịch bản E2E chính xanh.
- [ ] `dotnet build`, `dotnet test`, `npm run build`, `npm test` sạch; `schema.graphql`, `database/schema.sql` cập nhật.
- [ ] HR tải ít nhất 1 mẫu HĐ thử việc, 1 mẫu XĐTH, 1 mẫu KXĐTH, 1 mẫu phụ lục; in trình ký ra văn bản đúng dữ liệu.
- [ ] 100% NV mẫu có HĐ hiệu lực; `luongApDungTheoNgay` đúng với dữ liệu có ≥ 2 phụ lục.
- [ ] Không form thêm / sửa nào dùng drawer (rà theo D11).
- [ ] UAT với HR ký biên bản ([07 §6](07-ke-hoach-kiem-thu.md#6-checklist-uat-cho-hr)); câu hỏi PRD §11.2 #15–#20 được trả lời (#14 đã chốt 2026-12-23).

## 7. Rủi ro & cách xử lý

| Rủi ro | Ảnh hưởng | Xử lý |
|---|---|---|
| Word tách `{{TenTruong}}` thành nhiều run (gõ dở, sửa chính tả) | Trường không được thay | Chuẩn hóa đoạn trước khi trộn (gộp text các run trong đoạn có `{{`); kiểm tra mẫu khi tải lên, liệt kê trường không nhận diện được |
| Máy chủ không có bộ chuyển PDF | Không in PDF | D5 – luôn có .docx; cấu hình `InVanBan:BoChuyenPdf`; ghi rõ trên màn hình in |
| Mẫu pháp lý do HR soạn sai nội dung luật | HĐ vô hiệu một phần | Ngoài phạm vi hệ thống – checklist UAT yêu cầu pháp chế rà mẫu; phiên bản giúp truy vết |
| HR chưa chốt vùng lương tối thiểu, định dạng số HĐ | Kiểm tra lương đóng BH sai | Tham số có giá trị mặc định (Vùng I, `HD-<năm>-NNNNN`), sửa trên màn hình cấu hình |
| Dữ liệu HĐ cũ nhập tay trước go-live | Không có bản scan / mẫu | Cho phép "Nhập HĐ đã ký" (bỏ qua duyệt & in, bắt buộc scan) – FR-HD-10 |
| Chồng chéo với QĐ M2 (QĐ điều chuyển đổi chức danh nhưng chưa có phụ lục) | Lương / chức danh lệch HĐ | FR-TH-01: áp dụng QĐ có thay đổi lương / chức danh sinh phụ lục `ChoKy` tự động |
