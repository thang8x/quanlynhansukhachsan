import { describe, expect, it } from 'vitest'
import { chenhLech, khoangHopLe, sapCongBang, tongThieu } from '../phanCaTuDong'

const ds = [
  { nhanVienId: 1, soCaDem: 2, soNgayCuoiTuan: 4, tongGio: 160 },
  { nhanVienId: 2, soCaDem: 5, soNgayCuoiTuan: 3, tongGio: 168.5 },
  { nhanVienId: 3, soCaDem: 5, soNgayCuoiTuan: 5, tongGio: 152 },
]

describe('phanCaTuDong', () => {
  it('chênh lệch max − min, rỗng ⇒ 0', () => {
    expect(chenhLech(ds)).toEqual({ dem: 3, cuoiTuan: 2, gio: 16.5 })
    expect(chenhLech([])).toEqual({ dem: 0, cuoiTuan: 0, gio: 0 })
  })
  it('sắp người gánh ca đêm / cuối tuần nhiều nhất lên đầu', () => {
    expect(sapCongBang(ds).map((x) => x.nhanVienId)).toEqual([3, 2, 1])
  })
  it('tổng thiếu bỏ qua ô đã đủ', () => {
    expect(tongThieu([{ can: 3, co: 1 }, { can: 2, co: 2 }, { can: 1, co: 3 }])).toBe(2)
  })
  it('khoảng ngày hợp lệ', () => {
    expect(khoangHopLe('2026-01-01', '2026-01-31')).toBe(true)
    expect(khoangHopLe('2026-02-01', '2026-01-31')).toBe(false)
    expect(khoangHopLe('', '2026-01-31')).toBe(false)
  })
})
