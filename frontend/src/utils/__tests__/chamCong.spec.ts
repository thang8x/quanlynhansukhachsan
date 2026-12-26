import { describe, expect, it } from 'vitest'
import {
  BIEN_THE_TRANG_THAI, gioTheoNgayCong, kiemTraGioVaoRa, ngayKe, phutSangGio, sangUtc, tachThang, THU_TU_TRANG_THAI,
} from '@/utils/chamCong'

describe('chamCong', () => {
  it('sangUtc ghép giờ địa phương và sang ngày sau khi giờ ra ≤ giờ vào', () => {
    expect(sangUtc('2026-12-14', '06:00')).toBe(new Date(2026, 11, 14, 6, 0).toISOString())
    expect(sangUtc('2026-12-14', '06:00', '22:00')).toBe(new Date(2026, 11, 15, 6, 0).toISOString())
    expect(sangUtc('2026-12-14', '23:00', '22:00')).toBe(new Date(2026, 11, 14, 23, 0).toISOString())
    expect(sangUtc('2026-12-14', '14:00', '')).toBe(new Date(2026, 11, 14, 14, 0).toISOString())
  })

  it('kiemTraGioVaoRa trả mã thông báo', () => {
    expect(kiemTraGioVaoRa('', '', 'x')).toBe('E8026')
    expect(kiemTraGioVaoRa('06:00', '', ' ')).toBe('E7026')
    expect(kiemTraGioVaoRa('', '14:00', 'Quên quét')).toBeNull()
  })

  it('phutSangGio và tachThang', () => {
    expect(phutSangGio(0)).toBe('')
    expect(phutSangGio(65)).toBe('1:05')
    expect(tachThang('2026-12')).toEqual({ nam: 2026, thang: 12 })
  })

  it('ngayKe qua tháng / năm', () => {
    expect(ngayKe('2026-12-31', 1)).toBe('2027-01-01')
    expect(ngayKe('2026-03-01', -1)).toBe('2026-02-28')
    expect(ngayKe('2026-12-26', -30)).toBe('2026-11-26')
  })

  it('gioTheoNgayCong thêm hậu tố khi sang ngày sau, null ⇒ —', () => {
    expect(gioTheoNgayCong(null, '2026-12-14')).toBe('—')
    expect(gioTheoNgayCong(new Date(2026, 11, 14, 6, 5).toISOString(), '2026-12-14')).toBe('06:05')
    expect(gioTheoNgayCong(new Date(2026, 11, 15, 6, 0).toISOString(), '2026-12-14', '+1')).toBe('06:00 +1')
  })

  it('mọi trạng thái đều có màu và thứ tự', () => {
    expect(THU_TU_TRANG_THAI).toHaveLength(Object.keys(BIEN_THE_TRANG_THAI).length)
  })
})
