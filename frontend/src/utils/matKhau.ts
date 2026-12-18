/**
 * Quy tắc mật khẩu phía client – PHẢN CHIẾU chính sách Identity ở backend (Infrastructure/DependencyInjection.cs:
 * ≥ 8 ký tự, có hoa/thường/số). Backend là nguồn quyết định cuối: vi phạm vẫn trả MAT_KHAU_KHONG_DAT_YEU_CAU
 * kèm danh sách điều kiện còn thiếu. Dùng CHUNG cho checklist realtime và schema zod khi gửi.
 */
export const DO_DAI_MAT_KHAU_TOI_THIEU = 8

export interface QuyTacMatKhau {
  ma: string
  nhan: string
  dat: (matKhauMoi: string, matKhauCu: string) => boolean
}

export const QUY_TAC_MAT_KHAU: readonly QuyTacMatKhau[] = [
  { ma: 'do-dai', nhan: `Ít nhất ${DO_DAI_MAT_KHAU_TOI_THIEU} ký tự`, dat: (m) => m.length >= DO_DAI_MAT_KHAU_TOI_THIEU },
  { ma: 'hoa', nhan: 'Có chữ hoa', dat: (m) => /\p{Lu}/u.test(m) },
  { ma: 'thuong', nhan: 'Có chữ thường', dat: (m) => /\p{Ll}/u.test(m) },
  { ma: 'so', nhan: 'Có chữ số', dat: (m) => /\d/.test(m) },
  { ma: 'khac-cu', nhan: 'Khác mật khẩu hiện tại', dat: (m, c) => m.length > 0 && m !== c },
]

/** Mã lỗi backend → trường form hiển thị lỗi. */
export const TRUONG_THEO_MA_LOI: Readonly<Record<string, 'matKhauCu' | 'matKhauMoi'>> = {
  MAT_KHAU_CU_KHONG_DUNG: 'matKhauCu',
  MAT_KHAU_KHONG_DAT_YEU_CAU: 'matKhauMoi',
  MAT_KHAU_MOI_TRUNG_CU: 'matKhauMoi',
}
