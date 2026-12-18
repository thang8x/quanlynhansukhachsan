import { ApolloError } from '@apollo/client/core'

/** Lỗi nghiệp vụ trong trường `loi` của payload mutation (`LoiNghiepVu { ma message }`). */
export interface LoiNghiepVu {
  ma: string
  message: string
}

/** Mã lỗi phía client (không đến từ backend). */
export const MA_LOI_KET_NOI = 'LOI_KET_NOI'
export const MA_LOI_KHONG_XAC_DINH = 'LOI_KHONG_XAC_DINH'

/** Thông điệp UI ghi đè theo mã; mã không có ở đây dùng `message` backend trả về. */
const THONG_DIEP_THEO_MA: Readonly<Record<string, string>> = {
  [MA_LOI_KET_NOI]: 'Không thể kết nối tới máy chủ. Vui lòng kiểm tra mạng và thử lại.',
  [MA_LOI_KHONG_XAC_DINH]: 'Đã xảy ra lỗi không xác định. Vui lòng thử lại.',
  AUTH_NOT_AUTHENTICATED: 'Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.',
  AUTH_NOT_AUTHORIZED: 'Bạn không có quyền thực hiện thao tác này.',
  // Module 0 – docs/module-0/01-phan-tich-ux.md §8
  DANG_NHAP_THAT_BAI: 'Tên đăng nhập hoặc mật khẩu không đúng.',
  TAI_KHOAN_BI_KHOA:
    'Tài khoản tạm khóa do đăng nhập sai nhiều lần. Vui lòng thử lại sau hoặc liên hệ phòng Nhân sự.',
  REFRESH_TOKEN_KHONG_HOP_LE: 'Phiên đăng nhập đã hết hạn, vui lòng đăng nhập lại.',
  MAT_KHAU_CU_KHONG_DUNG: 'Mật khẩu hiện tại không đúng.',
  MAT_KHAU_MOI_TRUNG_CU: 'Mật khẩu mới phải khác mật khẩu hiện tại.',
  // MAT_KHAU_KHONG_DAT_YEU_CAU: giữ thông điệp backend – liệt kê đúng điều kiện còn thiếu.

  // Module 2 – docs/module-2/04-thiet-ke-api.md §10 (đợt 2A: chung, danh mục, tổ chức, tệp).
  // DU_LIEU_KHONG_HOP_LE: giữ thông điệp backend – nêu đúng trường sai.
  KHONG_DU_QUYEN: 'Bạn không có quyền với dữ liệu này.',
  DU_LIEU_DA_THAY_DOI: 'Dữ liệu vừa được người khác cập nhật. Vui lòng tải lại.',
  CHUYEN_TRANG_THAI_KHONG_HOP_LE: 'Thao tác không thực hiện được ở trạng thái hiện tại.',
  LOAI_DANH_MUC_KHONG_CHO_THEM: 'Loại danh mục này không cho thêm mục.',
  MA_DANH_MUC_DA_TON_TAI: 'Mã đã tồn tại trong danh mục.',
  TINH_THANH_THIEU_DON_VI_SAP_NHAP: 'Chọn đơn vị hành chính tiếp nhận sau sáp nhập.',
  MA_TINH_THANH_DA_TON_TAI: 'Mã tỉnh/thành đã được đơn vị khác sử dụng.',
  MA_BO_PHAN_DA_TON_TAI: 'Mã bộ phận đã tồn tại.',
  BO_PHAN_VONG_LAP: 'Không thể chọn bộ phận con làm bộ phận cha.',
  BO_PHAN_CHA_NGUNG: 'Bộ phận cha đã ngừng hoạt động.',
  BO_PHAN_DA_NGUNG: 'Bộ phận đã ngừng hoạt động.',
  BO_PHAN_CON_NHAN_VIEN: 'Bộ phận còn nhân viên đang làm.',
  BO_PHAN_CON_BO_PHAN_CON: 'Bộ phận còn bộ phận con đang hoạt động.',
  MA_CHUC_DANH_DA_TON_TAI: 'Mã chức danh đã tồn tại.',
  CHUC_DANH_KHONG_THUOC_BO_PHAN: 'Chức danh không thuộc bộ phận đã chọn.',
  KHUNG_LUONG_KHONG_HOP_LE: 'Lương tối thiểu phải ≤ lương tối đa.',
  BAC_DA_TON_TAI: 'Bậc đã tồn tại.',
  MA_CAP_BAC_DA_TON_TAI: 'Mã cấp bậc đã tồn tại.',
  TEP_SAI_DINH_DANG: 'Định dạng tệp không được hỗ trợ.',
  TEP_VUOT_DUNG_LUONG: 'Tệp vượt dung lượng cho phép.',
  TEP_KHONG_TON_TAI: 'Tệp không tồn tại hoặc đã bị xóa.',

  // Đợt 2B – hồ sơ nhân viên (04 §10).
  CCCD_DA_TON_TAI: 'Số CCCD đã thuộc hồ sơ nhân viên khác.',
  MA_SO_THUE_DA_TON_TAI: 'Mã số thuế đã thuộc hồ sơ nhân viên khác.',
  MA_SO_BHXH_DA_TON_TAI: 'Mã số BHXH đã thuộc hồ sơ nhân viên khác.',
  // CHUA_DU_TUOI_LAO_DONG, NOI_SINH_BAT_BUOC, KHOANG_NGAY_KHONG_HOP_LE: giữ thông điệp backend – nêu ngưỡng / trường cụ thể.
  TRUONG_CONG_VIEC_DOI_QUA_QUYET_DINH: 'Đổi bộ phận, chức danh, cấp bậc phải lập quyết định điều chuyển.',
  TRUONG_KHONG_DUOC_TU_SUA: 'Bạn không thể tự sửa trường này – vui lòng đề nghị phòng Nhân sự.',
  NGUOI_PHU_THUOC_DA_DANG_KY: 'Người phụ thuộc đã đăng ký thuế – chỉ có thể kết thúc giảm trừ.',
  DANH_MUC_SAI_LOAI: 'Giá trị danh mục đã chọn không hợp lệ hoặc đã ngừng sử dụng.',
  CHUA_LIEN_KET_HO_SO: 'Tài khoản chưa liên kết hồ sơ nhân viên – liên hệ phòng Nhân sự.',

  // Đợt 2C – tài khoản & phân quyền (04 §10).
  TEN_DANG_NHAP_DA_TON_TAI: 'Tên đăng nhập đã được sử dụng.',
  NHAN_VIEN_DA_CO_TAI_KHOAN: 'Nhân viên này đã có tài khoản khác.',
  NHAN_VIEN_DA_NGHI_VIEC: 'Nhân viên đã nghỉ việc – không thể liên kết hoặc mở khóa tài khoản.',
  KHONG_THE_TU_KHOA: 'Bạn không thể tự khóa tài khoản của mình.',
  KHONG_THE_GO_QUYEN_QUAN_TRI: 'Không thể gỡ quyền quản trị cuối cùng của hệ thống.',
  VAI_TRO_HE_THONG_KHONG_XOA_DUOC: 'Vai trò hệ thống không thể xóa.',
  PHAM_VI_KHONG_HOP_LE: 'Phạm vi dữ liệu không hợp lệ với quyền này.',
  VAI_TRO_DANG_DUOC_GAN: 'Vai trò đang được gán cho tài khoản – hãy gỡ trước khi xóa.',
  MA_VAI_TRO_DA_TON_TAI: 'Mã vai trò đã tồn tại.',
  TAI_KHOAN_KHONG_TON_TAI: 'Tài khoản không tồn tại hoặc đã bị xóa.',
  VAI_TRO_KHONG_TON_TAI: 'Vai trò không tồn tại hoặc đã bị xóa.',
}

/** Lỗi đã chuẩn hóa để UI chỉ cần đọc `ma` + `message`. */
export class LoiUngDung extends Error {
  readonly ma: string

  constructor(ma: string, message: string) {
    super(THONG_DIEP_THEO_MA[ma] ?? message)
    this.name = 'LoiUngDung'
    this.ma = ma
  }
}

/** Payload theo mutation conventions của HotChocolate: `{ ketQua, loi }`. */
interface PayloadNghiepVu<T> {
  ketQua?: T | null
  loi?: ReadonlyArray<Partial<LoiNghiepVu> | { __typename?: string }> | null
}

function laLoiNghiepVu(giaTri: unknown): giaTri is LoiNghiepVu {
  return typeof giaTri === 'object' && giaTri !== null && 'ma' in giaTri && 'message' in giaTri
}

/**
 * Mở payload mutation: trả `ketQua` nếu thành công, ngược lại ném `LoiUngDung` của lỗi đầu tiên.
 * Dùng: `const ketQua = moPayload(data?.dangNhap)`.
 */
export function moPayload<T>(payload: PayloadNghiepVu<T> | null | undefined): T {
  const loiDauTien = payload?.loi?.find(laLoiNghiepVu)
  if (loiDauTien) throw new LoiUngDung(loiDauTien.ma, loiDauTien.message)
  if (payload?.ketQua == null) throw new LoiUngDung(MA_LOI_KHONG_XAC_DINH, '')
  return payload.ketQua
}

/** Chuẩn hóa mọi loại lỗi (Apollo, mạng, nghiệp vụ) về `LoiUngDung`. */
export function chuanHoaLoi(loi: unknown): LoiUngDung {
  if (loi instanceof LoiUngDung) return loi

  if (loi instanceof ApolloError) {
    const loiGraphQL = loi.graphQLErrors[0]
    if (loiGraphQL) {
      const ma = typeof loiGraphQL.extensions?.code === 'string' ? loiGraphQL.extensions.code : MA_LOI_KHONG_XAC_DINH
      return new LoiUngDung(ma, loiGraphQL.message)
    }
    if (loi.networkError) return new LoiUngDung(MA_LOI_KET_NOI, loi.networkError.message)
  }

  if (loi instanceof TypeError) return new LoiUngDung(MA_LOI_KET_NOI, loi.message)
  return new LoiUngDung(MA_LOI_KHONG_XAC_DINH, loi instanceof Error ? loi.message : '')
}
