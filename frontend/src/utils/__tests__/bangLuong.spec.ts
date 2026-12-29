import { describe, expect, it } from 'vitest'
import { giayTuMs, gomCanhBao, tachKhoan, tyTrong } from '@/utils/bangLuong'

describe('bangLuong – tiện ích hiển thị (6B)', () => {
  it('tách khoản theo loại, giữ thứ tự và cộng tổng', () => {
    const kq = tachKhoan([
      { ma: 'LUONG_TG', loai: 'THU_NHAP' as const, soTien: 9_000_000 },
      { ma: 'BHXH', loai: 'KHAU_TRU' as const, soTien: 800_000 },
      { ma: 'OT', loai: 'THU_NHAP' as const, soTien: 500_000 },
    ])
    expect(kq.thuNhap.map((k) => k.ma)).toEqual(['LUONG_TG', 'OT'])
    expect(kq.khauTru.map((k) => k.ma)).toEqual(['BHXH'])
    expect(kq.tongThuNhap).toBe(9_500_000)
    expect(kq.tongKhauTru).toBe(800_000)
  })

  it('tỷ trọng kẹp 0–1 và an toàn khi tổng ≤ 0', () => {
    expect(tyTrong(25, 100)).toBe(0.25)
    expect(tyTrong(5, 0)).toBe(0)
    expect(tyTrong(-5, 100)).toBe(0)
    expect(tyTrong(150, 100)).toBe(1)
  })

  it('gom cảnh báo theo mã, CHAN lên trước', () => {
    const kq = gomCanhBao([
      { ma: 'THIEU_TAI_KHOAN', muc: 'CANH_BAO' as const },
      { ma: 'THIEU_BANG_CONG', muc: 'CHAN' as const },
      { ma: 'THIEU_TAI_KHOAN', muc: 'CANH_BAO' as const },
    ])
    expect(kq.map((x) => [x.dau.ma, x.soLuong])).toEqual([['THIEU_BANG_CONG', 1], ['THIEU_TAI_KHOAN', 2]])
  })

  it('đổi ms sang giây một số lẻ', () => {
    expect(giayTuMs(1234)).toBe(1.2)
    expect(giayTuMs(-5)).toBe(0)
  })
})
