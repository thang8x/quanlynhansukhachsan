import { describe, expect, it } from 'vitest'
import { hauDueVaChinhNo, luaChonBoPhan, taoCayBoPhan, tongNhanVien, type BoPhanPhang } from '@/utils/cayBoPhan'

const DS: BoPhanPhang[] = [
  { id: 1, ma: 'FO', ten: 'Tiền sảnh', boPhanChaId: null, dangHoatDong: true, soNhanVienDangLam: 2 },
  { id: 2, ma: 'FO-LT', ten: 'Lễ tân', boPhanChaId: 1, dangHoatDong: true, soNhanVienDangLam: 18 },
  { id: 3, ma: 'FO-LT-A', ten: 'Ca A', boPhanChaId: 2, dangHoatDong: false, soNhanVienDangLam: 5 },
  { id: 4, ma: 'HK', ten: 'Buồng phòng', boPhanChaId: null, dangHoatDong: true, soNhanVienDangLam: 7 },
]

describe('taoCayBoPhan', () => {
  it('cộng dồn số nhân viên gồm mọi cấp con', () => {
    const [fo, hk] = taoCayBoPhan(DS)
    expect(fo?.phu).toBe(25)
    expect(fo?.children?.[0]?.phu).toBe(23)
    expect(hk?.phu).toBe(7)
    expect(hk?.children).toBeUndefined()
  })

  it('đánh dấu mờ bộ phận đã ngừng', () => {
    expect(taoCayBoPhan(DS)[0]?.children?.[0]?.children?.[0]?.mo).toBe(true)
  })

  it('cha không có trong danh sách (đang ẩn) ⇒ đưa con lên gốc, không mất nút', () => {
    const cay = taoCayBoPhan(DS.filter((b) => b.id !== 1))
    expect(cay.map((n) => n.label)).toEqual(['Lễ tân', 'Buồng phòng'])
  })
})

describe('tongNhanVien / hauDueVaChinhNo', () => {
  it('tổng gồm con', () => {
    expect(tongNhanVien(DS, 1)).toBe(25)
    expect(tongNhanVien(DS, 3)).toBe(5)
  })

  it('trả chính nó và mọi hậu duệ', () => {
    expect([...hauDueVaChinhNo(DS, 1)].sort()).toEqual([1, 2, 3])
    expect([...hauDueVaChinhNo(DS, 4)]).toEqual([4])
  })
})

describe('luaChonBoPhan', () => {
  it('nhãn theo đường dẫn cây, bỏ qua tập loại trừ, khóa bộ phận đã ngừng', () => {
    const ds = luaChonBoPhan(DS)
    expect(ds.map((l) => l.label)).toEqual(['Tiền sảnh', 'Tiền sảnh › Lễ tân', 'Tiền sảnh › Lễ tân › Ca A', 'Buồng phòng'])
    expect(ds[2]?.disabled).toBe(true)
    expect(luaChonBoPhan(DS, hauDueVaChinhNo(DS, 2)).map((l) => l.value)).toEqual([1, 4])
  })
})
