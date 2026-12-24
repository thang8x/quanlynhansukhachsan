import { describe, expect, it } from 'vitest'
import type { TraLoaiPhuCap } from '@/utils/formHopDong'
import { coLuong, formRong, kiemTraLuong, sangInputCapNhat, sangInputTao, type FormQuyetDinh } from '@/utils/formQuyetDinh'

/** Lương & phụ cấp mới trên QĐ (3D – sinh phụ lục khi ký). */
const traLoai: TraLoaiPhuCap = (id) => ({
  id, tinhBaoHiem: false, donViTinh: id === 2 ? 'TY_LE' : 'SO_TIEN', coSoTinh: id === 2 ? 'LUONG_CO_BAN' : null, cachTinh: 'THEO_THANG',
})
const form = (ghi: Partial<FormQuyetDinh>): FormQuyetDinh =>
  ({ ...formRong(), loai: 'THAY_DOI_LUONG', nhanVienId: 7, ngayHieuLuc: '2027-01-01', ...ghi })

describe('formQuyetDinh – lương', () => {
  it('chỉ thay đổi lương / bổ nhiệm / miễn nhiệm / điều chuyển có khối lương', () => {
    expect(['THAY_DOI_LUONG', 'BO_NHIEM', 'MIEN_NHIEM', 'DIEU_CHUYEN'].every((l) => coLuong(l as FormQuyetDinh['loai']))).toBe(true)
    expect(coLuong('THOI_VIEC')).toBe(false)
    expect(coLuong(null)).toBe(false)
  })

  it('QĐ thay đổi lương không có thay đổi ⇒ E6021; bổ nhiệm không bắt buộc', () => {
    expect(kiemTraLuong(form({}), traLoai).luong?.ma).toBe('E6021')
    expect(kiemTraLuong(form({ loai: 'BO_NHIEM' }), traLoai)).toEqual({})
  })

  it('kiểm tra số tiền và phụ cấp trùng loại', () => {
    const loi = kiemTraLuong(form({
      luongCoBanMoi: '0', luongDongBaoHiemMoi: 'abc',
      phuCap: [{ loaiPhuCapId: 1, giaTri: '100000' }, { loaiPhuCapId: 1, giaTri: '0' }],
    }), traLoai)
    expect(loi.luongCoBanMoi?.ma).toBe('E6033')
    expect(loi.luongDongBaoHiemMoi?.ma).toBe('E5102')
    expect(loi.phuCap?.ma).toBe('E6036')
    expect(loi.luong).toBeUndefined()
  })

  it('gửi lương khi xem được lương; không xem được ⇒ không gửi (backend giữ nguyên)', () => {
    const f = form({ luongCoBanMoi: '12.000.000', phuCap: [{ loaiPhuCapId: 2, giaTri: '5,5' }, { loaiPhuCapId: 1, giaTri: '0' }] })
    const coQuyen = sangInputTao(f, traLoai)
    expect(coQuyen.luongCoBanMoi).toBe(12_000_000)
    expect(coQuyen.luongHieuQuaMoi).toBeNull()
    expect(coQuyen.phuCap).toEqual([
      { loaiPhuCapId: 2, soTien: null, tyLe: 5.5 },
      { loaiPhuCapId: 1, soTien: 0, tyLe: null },
    ])
    const khongQuyen = sangInputCapNhat(f, 3, 'rv', null)
    expect('luongCoBanMoi' in khongQuyen).toBe(false)
    expect('phuCap' in khongQuyen).toBe(false)
  })

  it('loại không có lương ⇒ không gửi trường lương', () => {
    const input = sangInputTao(form({ loai: 'KHEN_THUONG', noiDung: 'x', luongCoBanMoi: '1' }), traLoai)
    expect('luongCoBanMoi' in input).toBe(false)
  })
})
