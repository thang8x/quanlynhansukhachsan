# 02 – Cấu trúc menu & điều hướng

> Thuộc [Module 0](README.md) · Quyết định D1, D2, D6 trong [README](README.md#3-quyết-định-thiết-kế) · Mã quyền: [DanhSachQuyen.cs](../../backend/src/HotelHR.Domain/Common/DanhSachQuyen.cs) · Ma trận seed: [VaiTroMacDinh.cs](../../backend/src/HotelHR.Infrastructure/Data/Seed/VaiTroMacDinh.cs)

## 1. Nguyên tắc
1. **Quyền quyết định "thấy gì", nhóm giao diện quyết định "bố cục ra sao".** Menu và route guard chỉ đọc `quyen` (mã + phạm vi) và `nhanVienId`; `nhomGiaoDien` chỉ dùng cho Dashboard và vài mục quản trị thuần UI.
2. **Một nguồn sự thật**: `frontend/src/config/menu.ts`. Sidebar, ô tìm kiếm, khối *Lối tắt* của Dashboard và `meta.dieuKien` của route đều sinh từ registry này.
3. **Thêm phân hệ = sửa 1 dòng**: khi milestone hoàn thành, đổi `trangThai: 'sap-co'` → `'san-sang'` và trỏ `routeName` tới view thật.
4. Menu FE chỉ là **lớp hiển thị**; BE vẫn kiểm tra policy theo mã quyền + lọc phạm vi trên từng query/mutation.

## 2. Mô hình dữ liệu registry

```ts
// frontend/src/config/menu.ts (thiết kế)
import type { PhamViDuLieu, NhomGiaoDien } from '@/graphql/generated/graphql'
import type { IconComponent } from '@/types/ui'

/** Điều kiện truy cập – dùng chung cho menu và route guard. */
export interface DieuKienTruyCap {
  /** Cần có ÍT NHẤT MỘT mã quyền trong danh sách (OR). Bỏ trống = chỉ cần đăng nhập. */
  quyen?: string[]
  /** Phạm vi tối thiểu của quyền thỏa mãn: CA_NHAN < BO_PHAN < TOAN_KHACH_SAN. */
  phamViToiThieu?: PhamViDuLieu
  /** Giới hạn theo nhóm giao diện (chỉ dùng cho mục quản trị thuần UI). */
  nhom?: NhomGiaoDien[]
  /** Tài khoản phải liên kết hồ sơ nhân viên (nhóm "Cá nhân"). */
  canNhanVien?: boolean
}

export interface MucMenu {
  ma: string                 // khóa duy nhất, vd 'nhan-su.nhan-vien'
  ten: string                // nhãn hiển thị
  icon: IconComponent        // lucide-vue-next
  routeName: string          // tên route
  duongDan: string           // path – để sinh route "Sắp có" tự động
  dieuKien: DieuKienTruyCap
  trangThai: 'san-sang' | 'sap-co'
  moc?: 'M2' | 'M3' | 'M4' | 'M5' | 'M6'   // bắt buộc khi 'sap-co'
  loiTat?: boolean           // hiện ở khối Lối tắt của Dashboard
  tuKhoa?: string[]          // từ khóa tìm kiếm bổ sung (không dấu)
  demBadge?: 'donChoDuyet'   // nguồn số đếm (từ M4)
}

export interface NhomMenu {
  ma: string
  ten?: string               // nhóm "Tổng quan" không có tiêu đề
  viTri: 'tren' | 'chan'     // 'chan' = cụm cuối sidebar (Hệ thống)
  muc: MucMenu[]
}
```

Hàm dùng chung (`composables/useQuyen.ts`):
- `thoaMan(dieuKien): boolean` – dùng cho sidebar, lối tắt và `router.beforeEach`.
- Quy tắc so phạm vi: lấy phạm vi **rộng nhất** của các quyền trong `dieuKien.quyen` mà người dùng có, so với `phamViToiThieu`.

## 3. Bảng menu đầy đủ (M0 → M6)

Ký hiệu phạm vi: `≥B` = tối thiểu `BO_PHAN`; `=T` = phải `TOAN_KHACH_SAN`; trống = mọi phạm vi.

### Tổng quan (không tiêu đề nhóm)
| Mục | Route / path | Icon | Quyền | Phạm vi | Mốc | Lối tắt |
|---|---|---|---|---|---|---|
| Tổng quan | `tong-quan` `/` | `LayoutDashboard` | `DASHBOARD.XEM` | | **M0 ✅** | |

### Cá nhân (`canNhanVien: true`)
| Mục | Route / path | Icon | Quyền | Phạm vi | Mốc | Lối tắt |
|---|---|---|---|---|---|---|
| Hồ sơ của tôi | `ca-nhan.ho-so` `/ca-nhan/ho-so` | `UserRound` | `NHAN_VIEN.XEM` | | M2 | |
| Lịch phỏng vấn của tôi | `ca-nhan.phong-van` `/ca-nhan/phong-van` | `CalendarCheck` | – (chỉ hiện khi là người phỏng vấn, [module-2/05](../module-2/05-thiet-ke-giao-dien.md)) | | M2 | |
| Lịch của tôi | `ca-nhan.lich` `/ca-nhan/lich` | `CalendarDays` | `LICH.XEM` | | M4 | ✓ |
| Công của tôi | `ca-nhan.cham-cong` `/ca-nhan/cham-cong` | `Clock` | `CHAM_CONG.XEM` | | M4 | |
| Đơn của tôi | `ca-nhan.don` `/ca-nhan/don` | `FilePen` | `DON.TAO` | | M4 | ✓ (*Gửi đơn*) |
| Phiếu lương | `ca-nhan.phieu-luong` `/ca-nhan/phieu-luong` | `Wallet` | `PHIEU_LUONG.XEM` | | M5 | ✓ |

### Nhân sự
| Mục | Route / path | Icon | Quyền | Phạm vi | Mốc | Lối tắt |
|---|---|---|---|---|---|---|
| Nhân viên | `nhan-su.nhan-vien` `/nhan-su/nhan-vien` | `Users` | `NHAN_VIEN.XEM` | ≥B | M2 | ✓ (*+ Nhân viên*, cần `NHAN_VIEN.TAO`) |
| Tổ chức | `nhan-su.to-chuc` `/nhan-su/to-chuc` | `Network` | `TO_CHUC.XEM` | | M2 | |
| Quyết định nhân sự | `nhan-su.quyet-dinh` `/nhan-su/quyet-dinh` | `Stamp` | `QUYET_DINH.XEM` | ≥B | M2 | |
| Tuyển dụng | `nhan-su.tuyen-dung` `/nhan-su/tuyen-dung` | `UserPlus` | `TUYEN_DUNG.XEM` | ≥B | M2 | |
| Hợp đồng | `nhan-su.hop-dong` `/nhan-su/hop-dong` | `FileSignature` | `HOP_DONG.XEM` | ≥B | M3 | |

### Ca & chấm công
| Mục | Route / path | Icon | Quyền | Phạm vi | Mốc | Lối tắt |
|---|---|---|---|---|---|---|
| Ca & mẫu xoay vòng | `ca-lich.ca` `/ca-lich/ca` | `Repeat` | `CA.XEM` | ≥B | M4 | |
| Lịch phân ca | `ca-lich.lich` `/ca-lich/lich` | `CalendarRange` | `LICH.XEM` | ≥B | M4 | ✓ |
| Chấm công | `cham-cong.ngay` `/cham-cong` | `Fingerprint` | `CHAM_CONG.XEM` | ≥B | M4 | |
| Bảng công | `cham-cong.bang-cong` `/cham-cong/bang-cong` | `Sheet` | `BANG_CONG.XEM` | | M4 | |

### Đơn từ
| Mục | Route / path | Icon | Quyền | Phạm vi | Mốc | Lối tắt |
|---|---|---|---|---|---|---|
| Duyệt đơn | `don-tu.duyet` `/don-tu/duyet` | `Inbox` | `DON.DUYET` hoặc `DON.DUYET_CAP2` | | M4 | ✓ — badge `donChoDuyet` |

### Lương & phúc lợi
| Mục | Route / path | Icon | Quyền | Phạm vi | Mốc | Lối tắt |
|---|---|---|---|---|---|---|
| Bảng lương | `luong.bang-luong` `/luong/bang-luong` | `Banknote` | `BANG_LUONG.XEM` | | M5 | ✓ |
| Bảo hiểm xã hội | `bao-hiem` `/bao-hiem` | `ShieldCheck` | `BAO_HIEM.XEM` | =T | M6 | |
| Thuế TNCN | `thue` `/thue` | `Receipt` | `THUE.XEM` | =T | M6 | |
| Hồ sơ kê khai | `ke-khai` `/ke-khai` | `FolderArchive` | `BAO_HIEM.QUAN_LY` hoặc `THUE.QUAN_LY` | | M6 | |

### Hệ thống (`viTri: 'chan'` – cụm cuối sidebar, ngăn bằng đường kẻ)
| Mục | Route / path | Icon | Quyền / điều kiện | Phạm vi | Mốc |
|---|---|---|---|---|---|
| Tài khoản người dùng | `he-thong.tai-khoan` `/he-thong/tai-khoan` | `UserCog` | `TAI_KHOAN.XEM` | | M2 |
| Vai trò & phân quyền | `he-thong.vai-tro` `/he-thong/vai-tro` | `KeyRound` | `VAI_TRO.QUAN_LY` | | M2 |
| Danh mục dùng chung | `he-thong.danh-muc` `/he-thong/danh-muc` | `ListTree` | `DANH_MUC.QUAN_LY` | | M2 |
| Cấu hình tham số | `he-thong.cau-hinh` `/he-thong/cau-hinh` | `SlidersHorizontal` | `CAU_HINH.XEM` | | M5 |
| Thông tin hệ thống | `he-thong.thong-tin` `/he-thong/thong-tin` | `Info` | `nhom: [QUAN_TRI]` | | **M0 ✅** |

> *Danh mục dùng chung* yêu cầu `DANH_MUC.QUAN_LY` (không phải `.XEM`) vì mọi vai trò đều có `DANH_MUC.XEM` để đọc combobox – không nên thấy màn hình quản trị danh mục.

### Route ngoài menu
| Route | Path | Layout | Điều kiện |
|---|---|---|---|
| `dang-nhap` | `/dang-nhap` | Trống | Công khai; đã đăng nhập → về `/` |
| `doi-mat-khau` | `/doi-mat-khau` | Trống (bắt buộc) / AppLayout (tự nguyện) | Đã đăng nhập |
| `khong-co-quyen` | `/403` | AppLayout | Đã đăng nhập |
| `khong-tim-thay` | `/:duongDan(.*)*` | Có sẵn `KhongTimThayView` | Công khai |
| `thu-vien-giao-dien` | `/thu-vien-giao-dien` | Trống | Chỉ dev (đã có) |

## 4. Quy tắc hiển thị
| Quy tắc | Chi tiết |
|---|---|
| Lọc theo quyền | Mục không thỏa `dieuKien` **không render** (kể cả khi "Sắp có"). |
| Nhóm rỗng | Không còn mục nào → ẩn cả tiêu đề nhóm. |
| Mục "Sắp có" | Chữ màu `--text-secondary`, badge nhỏ *"Sắp có"* (variant `neutral`), tooltip "Chức năng sẽ có ở giai đoạn {moc}". Vẫn bấm được → `SapCoView` (giới thiệu chức năng) để người dùng biết lộ trình. Không xuất hiện ở *Lối tắt*. |
| Nhóm toàn "Sắp có" | Thu gọn mặc định (mũi tên ›), nhớ trạng thái trong `localStorage`. Biến `VITE_AN_MUC_SAP_CO=true` ẩn hẳn (dùng khi demo cho khách). |
| Active | Mục khớp `route.name` hoặc là tiền tố của route con → nền `--subtle-fill-secondary` + **vạch 3×16px accent** bên trái (skill `win11-fluent-ui`), `aria-current="page"`. |
| Badge đếm | `demBadge` (từ M4): số đơn chờ, tối đa "99+", nền accent. |
| Tìm kiếm | Ô trên cùng sidebar; lọc theo `ten` + `tuKhoa` dùng `chuanHoaTimKiem` (bỏ dấu) có sẵn trong [useDataTable.ts](../../frontend/src/composables/useDataTable.ts); kết quả phẳng (bỏ nhóm), highlight phần khớp; `Ctrl+K` hoặc `/` để focus; Esc xóa. |
| Chân sidebar | Avatar chữ cái đầu + họ tên + vai trò → mở flyout tài khoản (Đổi mật khẩu · Giao diện · Đăng xuất). Ở chế độ icon 48px chỉ còn avatar. |
| Thứ tự | Theo thứ tự khai báo trong registry; nhóm `chan` luôn ở cuối. |

## 5. Ma trận kiểm chứng vai trò × menu
Theo ma trận seed; ✅ thấy (có thể là "Sắp có"), – không thấy. Cột *Cá nhân* giả định tài khoản **có liên kết hồ sơ nhân viên**.

| Mục | Admin | HR | TBP | Kế toán | GM | Nhân viên |
|---|---|---|---|---|---|---|
| Tổng quan | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ |
| Cá nhân › Hồ sơ / Lịch / Công | (không liên kết NV) | ✅ | ✅ | ✅ | ✅ | ✅ |
| Cá nhân › Đơn của tôi (`DON.TAO`) | – | – | ✅ | – | – | ✅ |
| Cá nhân › Phiếu lương (`PHIEU_LUONG.XEM`) | – | ✅ | – | ✅ | ✅ | ✅ |
| Nhân viên · Tổ chức · Hợp đồng · Ca · Lịch · Chấm công | ✅ | ✅ | ✅ | ✅ | ✅ | – |
| Quyết định nhân sự | ✅ | ✅ | ✅ | – | ✅ | – |
| Bảng công | – | ✅ | ✅ | ✅ | ✅ | – |
| Duyệt đơn | – | ✅ | ✅ | – | ✅ | – |
| Bảng lương · BHXH · Thuế | – | ✅ | – | ✅ | ✅ | – |
| Hồ sơ kê khai | – | ✅ | – | ✅ | – | – |
| Tài khoản · Danh mục | ✅ | ✅ | – | – | – | – |
| Vai trò & phân quyền | ✅ | – | – | – | – | – |
| Cấu hình tham số | ✅ | ✅ | – | ✅ | ✅ | – |
| Thông tin hệ thống | ✅ | ✅ | – | – | – | – |

**Khuyến nghị vận hành** (ghi vào PRD §2.4): mọi tài khoản của người là nhân viên khách sạn nên có **vai trò `NhanVien`** cộng thêm vai trò quản lý (vd. TBP = `TruongBoPhan` + `NhanVien`). Gộp quyền (phạm vi rộng nhất) đảm bảo TBP vẫn xem được phiếu lương của chính mình – ma trận ở trên cho thấy vai trò `TruongBoPhan` đơn lẻ **không** có `PHIEU_LUONG.XEM`.

## 6. Mở rộng ở các milestone sau
1. Tạo view thật + route con trong `AppLayout`.
2. Trong registry: `trangThai: 'san-sang'`, bỏ `moc`, đặt `routeName` khớp route mới (route "Sắp có" tự sinh sẽ không tạo nữa).
3. Thêm test (Vitest, khi có) cho `thoaMan()` với mục mới nếu điều kiện phức tạp.
4. Cập nhật bảng ở mục 3 và ma trận mục 5 của tài liệu này.
