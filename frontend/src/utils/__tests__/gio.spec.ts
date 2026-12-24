import { describe, expect, it } from 'vitest'
import { danhSachGio, gioTuPhut, phutTuGio } from '@/utils/gio'

describe('tiện ích giờ (WinTimePicker)', () => {
  it('đọc / ghi HH:mm', () => {
    expect(phutTuGio('07:45')).toBe(465)
    expect(phutTuGio('07:45:00')).toBe(465)
    expect(phutTuGio('24:00')).toBeNull()
    expect(phutTuGio('7:45')).toBeNull()
    expect(gioTuPhut(1335)).toBe('22:15')
  })

  it('bước 15 phút cả ngày = 96 mốc; giới hạn khoảng; bước sai ⇒ 15', () => {
    const ca = danhSachGio()
    expect(ca).toHaveLength(96)
    expect(ca.at(-1)).toBe('23:45')
    expect(danhSachGio(30, '21:10', '23:00')).toEqual(['21:30', '22:00', '22:30', '23:00'])
    expect(danhSachGio(7)).toHaveLength(96)
  })
})
