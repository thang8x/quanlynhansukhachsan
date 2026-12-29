import { describe, expect, it } from 'vitest'
import {
  docHeSo, docQuySvc, formBienDongRong, formKhoanLuongRong, heSoHopLe, inputSuaKhoanLuong, inputTaoKhoanLuong, kiemTraBienDong,
  kiemTraBieuThue, kiemTraGiaTriThamSo, kiemTraKhoanLuong, sangGiaTriThamSo, sangInputBacThue, sangInputBienDong, tachCotDan,
} from '@/utils/formLuong'
import type { KhoanLuongFieldsFragment } from '@/graphql/generated/graphql'

const ten = (k: string) => k

describe('form khoản lương (FR-CH-01)', () => {
  it('tạo mới: bắt buộc mã, tên; mã đúng mẫu A-Z0-9_', () => {
    const loi = kiemTraKhoanLuong({ ...formKhoanLuongRong(), thuTuHienThi: 'x' }, false, ten)
    expect(loi.ma?.ma).toBe('E0010')
    expect(loi.ten?.ma).toBe('E0010')
    expect(loi.thuTuHienThi?.ma).toBe('E5102')
    expect(kiemTraKhoanLuong({ ...formKhoanLuongRong(), ma: 'phu-cap', ten: 'A' }, false, ten).ma?.ma).toBe('E9003')
    expect(kiemTraKhoanLuong({ ...formKhoanLuongRong(), ma: 'phu_cap_tet', ten: 'A' }, false, ten)).toEqual({})
  })

  it('sửa: bỏ qua mã; tên quá 200 ký tự → E9009', () => {
    const loi = kiemTraKhoanLuong({ ...formKhoanLuongRong(), ten: 'a'.repeat(201) }, true, ten)
    expect(loi.ma).toBeUndefined()
    expect(loi.ten).toEqual({ ma: 'E9009', thamSo: { toiDa: 200 } })
  })

  it('khoản khấu trừ luôn gửi chiuThue = false, mã viết hoa', () => {
    const f = { ...formKhoanLuongRong(), ma: ' phu_cap_tet ', ten: ' Tết ', loai: 'KHAU_TRU' as const, chiuThue: true }
    expect(inputTaoKhoanLuong(f)).toEqual({
      ma: 'PHU_CAP_TET', loai: 'KHAU_TRU', ten: 'Tết', chiuThue: false, tinhBaoHiem: false, thuTuHienThi: 100,
    })
    const x = { id: 7, rowVersion: 'rv' } as KhoanLuongFieldsFragment
    expect(inputSuaKhoanLuong({ ...formKhoanLuongRong(), ten: 'B' }, x)).toMatchObject({ id: 7, rowVersion: 'rv', chiuThue: true })
  })
})

describe('biểu thuế (FR-CH-02)', () => {
  const nam = [
    { thuNhapDen: '5.000.000', thueSuat: '5' }, { thuNhapDen: '10.000.000', thueSuat: '10' }, { thuNhapDen: '', thueSuat: '35' },
  ]

  it('ngày hiệu lực bắt buộc và phải là ngày 1', () => {
    expect(kiemTraBieuThue('', nam)).toBe('E0010')
    expect(kiemTraBieuThue('2027-01-15', nam)).toBe('E9005')
    expect(kiemTraBieuThue('2027-01-01', nam)).toBeNull()
  })

  it('bậc không liên tục / thuế suất sai → E9004', () => {
    expect(kiemTraBieuThue('2027-01-01', [])).toBe('E9004')
    expect(kiemTraBieuThue('2027-01-01', [{ thuNhapDen: '5', thueSuat: '5' }, { thuNhapDen: '5', thueSuat: '10' }, nam[2]!]))
      .toBe('E9004')
    expect(kiemTraBieuThue('2027-01-01', [{ thuNhapDen: '5', thueSuat: '101' }, nam[2]!])).toBe('E9004')
    expect(kiemTraBieuThue('2027-01-01', [{ thuNhapDen: '5', thueSuat: '' }, nam[2]!])).toBe('E9004')
  })

  it('nối "từ" theo "đến" bậc trước; bậc cuối không trần', () => {
    expect(sangInputBacThue(nam)).toEqual([
      { bac: 1, thuNhapTu: 0, thuNhapDen: 5_000_000, thueSuat: 5 },
      { bac: 2, thuNhapTu: 5_000_000, thuNhapDen: 10_000_000, thueSuat: 10 },
      { bac: 3, thuNhapTu: 10_000_000, thuNhapDen: null, thueSuat: 35 },
    ])
  })
})

describe('biến động lương (FR-BD-01)', () => {
  it('bắt buộc NV, khoản, số tiền', () => {
    const loi = kiemTraBienDong(formBienDongRong(), null, ten)
    expect(Object.keys(loi).sort()).toEqual(['khoanLuongId', 'nhanVienId', 'soTien'])
  })

  it('số tiền > 0, nguyên, ≤ 1 tỷ → E9014', () => {
    const f = { ...formBienDongRong(), nhanVienId: 1, khoanLuongId: 2 }
    expect(kiemTraBienDong({ ...f, soTien: '0' }, 'THUONG', ten).soTien?.ma).toBe('E9014')
    expect(kiemTraBienDong({ ...f, soTien: '1,5' }, 'THUONG', ten).soTien).toBeUndefined() // "1,5" = 15 (dấu nghìn)
    expect(kiemTraBienDong({ ...f, soTien: '-5' }, 'THUONG', ten).soTien?.ma).toBe('E9014')
    expect(kiemTraBienDong({ ...f, soTien: '1.000.000.001' }, 'THUONG', ten).soTien?.ma).toBe('E9014')
    expect(kiemTraBienDong({ ...f, soTien: '1.000.000' }, 'THUONG', ten)).toEqual({})
  })

  it('truy thu/truy lĩnh bắt buộc kỳ gốc (E9013); ghi chú tối đa 500', () => {
    const f = { ...formBienDongRong(), nhanVienId: 1, khoanLuongId: 2, soTien: '100' }
    expect(kiemTraBienDong(f, 'TRUY_THU', ten).kyGocId?.ma).toBe('E9013')
    expect(kiemTraBienDong({ ...f, ghiChu: 'x'.repeat(501) }, 'THUONG', ten).ghiChu?.ma).toBe('E9009')
  })

  it('chuyển input: bỏ kỳ gốc khi khoản không cần; ghi chú rỗng → null; kèm id khi sửa', () => {
    const f = { ...formBienDongRong(), nhanVienId: 1, khoanLuongId: 2, soTien: '1.000.000', kyGocId: 9, ghiChu: ' ' }
    expect(sangInputBienDong(f, 5, 'THUONG')).toEqual({
      id: null, rowVersion: null, kyLuongId: 5, nhanVienId: 1, khoanLuongId: 2, soTien: 1_000_000, kyGocId: null, ghiChu: null,
    })
    expect(sangInputBienDong(f, 5, 'TRUY_LINH', { id: 3, rowVersion: 'rv' })).toMatchObject({ id: 3, rowVersion: 'rv', kyGocId: 9 })
  })
})

describe('quỹ service charge (FR-BD-05, E9028)', () => {
  it('trống = 0, nhận 0 và số nguyên có nhóm nghìn đến 100 tỷ', () => {
    expect(docQuySvc('')).toBe(0)
    expect(docQuySvc('0')).toBe(0)
    expect(docQuySvc('120.000.000')).toBe(120_000_000)
    expect(docQuySvc('100.000.000.000')).toBe(100_000_000_000)
  })
  it('từ chối âm, chữ, vượt 100 tỷ', () => {
    expect(docQuySvc('-5')).toBeNull()
    expect(docQuySvc('abc')).toBeNull()
    expect(docQuySvc('100.000.000.001')).toBeNull()
  })
})

describe('hệ số hiệu quả (FR-BD-06)', () => {
  it('0–2, bước 0,05', () => {
    expect([0, 0.05, 1, 1.25, 2].every(heSoHopLe)).toBe(true)
    expect([-0.05, 2.05, 1.03, Number.NaN].some(heSoHopLe)).toBe(false)
  })

  it('đọc "1,25" / "1.25"; sai → null', () => {
    expect(docHeSo('1,25')).toBe(1.25)
    expect(docHeSo('1.25')).toBe(1.25)
    expect(docHeSo('1.33')).toBeNull()
    expect(docHeSo('abc')).toBeNull()
  })

  it('tách cột dán từ Excel, bỏ dòng trống cuối, lấy cột đầu', () => {
    expect(tachCotDan('1\r\n1,1\tx\n\n')).toEqual(['1', '1,1'])
  })
})

describe('giá trị tham số (FR-CH-03)', () => {
  it('kiểm theo kiểu và giới hạn', () => {
    expect(kiemTraGiaTriThamSo('BOOL', 'true', null, null)).toBe(true)
    expect(kiemTraGiaTriThamSo('BOOL', 'co', null, null)).toBe(false)
    expect(kiemTraGiaTriThamSo('LUA_CHON', '', null, null)).toBe(false)
    expect(kiemTraGiaTriThamSo('TIEN', '6.200.000', 0, null)).toBe(true)
    expect(kiemTraGiaTriThamSo('PHAN_TRAM', '8,5', 0, 100)).toBe(true)
    expect(kiemTraGiaTriThamSo('PHAN_TRAM', '120', 0, 100)).toBe(false)
  })

  it('chuẩn hóa số sang invariant', () => {
    expect(sangGiaTriThamSo('TIEN', '6.200.000')).toBe('6200000')
    expect(sangGiaTriThamSo('PHAN_TRAM', '8,5')).toBe('8.5')
    expect(sangGiaTriThamSo('LUA_CHON', ' CHI_RIENG ')).toBe('CHI_RIENG')
  })
})
