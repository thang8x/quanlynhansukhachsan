import { describe, expect, it } from 'vitest'
import {
  caChoNhom, caHienThi, caHopNhom, danhSachNgay, diChuyen, ganBanNhap, huongTuPhim, khoaO, khoangThang, mucNangNhat, sangInput, thangKe, thuTrongTuan, tuanCuaThang,
  vung,
} from '@/utils/luoiLich'

/** TC-FE-04/05 (module-5/07 §2.6) – logic lưới lịch. */
describe('khoảng thời gian', () => {
  it('khoảng tháng, tháng kế, danh sách ngày', () => {
    expect(khoangThang('2027-02')).toEqual({ tu: '2027-02-01', den: '2027-02-28' })
    expect(khoangThang('2028-02').den).toBe('2028-02-29')
    expect(thangKe('2027-01', -1)).toBe('2026-12')
    expect(thangKe('2026-12', 1)).toBe('2027-01')
    expect(danhSachNgay('2027-01-30', '2027-02-02')).toEqual(['2027-01-30', '2027-01-31', '2027-02-01', '2027-02-02'])
    expect(thuTrongTuan('2027-01-03')).toBe(0) // CN
  })
})

describe('bản nháp', () => {
  it('gán ca, xóa ca, trùng dữ liệu đã lưu thì bỏ khỏi bản nháp', () => {
    let b = ganBanNhap({}, [{ nhanVienId: 1, ngay: '2027-01-01', caDaLuu: 5 }, { nhanVienId: 2, ngay: '2027-01-01', caDaLuu: null }], 7)
    expect(b).toEqual({ [khoaO(1, '2027-01-01')]: 7, [khoaO(2, '2027-01-01')]: 7 })
    b = ganBanNhap(b, [{ nhanVienId: 1, ngay: '2027-01-01', caDaLuu: 5 }], 5)
    expect(Object.keys(b)).toEqual([khoaO(2, '2027-01-01')])
    b = ganBanNhap(b, [{ nhanVienId: 3, ngay: '2027-01-02', caDaLuu: 4 }], null)
    expect(caHienThi(b, 3, '2027-01-02', 4)).toBeNull()
    expect(caHienThi(b, 9, '2027-01-02', 4)).toBe(4)
    expect(sangInput(b)).toContainEqual({ nhanVienId: 3, ngay: '2027-01-02', caId: null })
  })

  it('mức vi phạm nặng nhất', () => {
    expect(mucNangNhat([])).toBeNull()
    expect(mucNangNhat([{ muc: 'CANH_BAO' }])).toBe('CANH_BAO')
    expect(mucNangNhat([{ muc: 'CANH_BAO' }, { muc: 'CHAN' }])).toBe('CHAN')
  })
})

describe('chọn vùng & bàn phím', () => {
  it('vùng chữ nhật hai chiều', () => {
    expect(vung({ hang: 1, cot: 2 }, { hang: 0, cot: 1 })).toHaveLength(4)
  })
  it('di chuyển chặn biên', () => {
    expect(diChuyen({ hang: 0, cot: 0 }, 'len', 3, 5)).toEqual({ hang: 0, cot: 0 })
    expect(diChuyen({ hang: 2, cot: 4 }, 'phai', 3, 5)).toEqual({ hang: 2, cot: 4 })
    expect(diChuyen({ hang: 1, cot: 1 }, 'xuong', 3, 5)).toEqual({ hang: 2, cot: 1 })
    expect(huongTuPhim('ArrowLeft')).toBe('trai')
    expect(huongTuPhim('Enter')).toBeNull()
  })
})

describe('lưới tháng', () => {
  it('tháng 1/2027 bắt đầu thứ Sáu: tuần đầu có 4 ô trống, đủ 5 tuần', () => {
    const tuan = tuanCuaThang('2027-01')
    expect(tuan).toHaveLength(5)
    expect(tuan[0]).toEqual([null, null, null, null, '2027-01-01', '2027-01-02', '2027-01-03'])
    expect(tuan[4]![6]).toBe('2027-01-31')
  })
})

describe('caHopNhom / caChoNhom (RB-12, D-M5-16)', () => {
  const hc = { id: 1, laCaNghi: false, laCaHanhChinh: true }
  const off = { id: 2, laCaNghi: true, laCaHanhChinh: false }
  const sang = { id: 3, laCaNghi: false, laCaHanhChinh: false }

  it('BO chỉ HC hoặc OFF, ngày lễ chỉ OFF', () => {
    expect(caHopNhom(hc, 'BO')).toBe(true)
    expect(caHopNhom(off, 'BO')).toBe(true)
    expect(caHopNhom(sang, 'BO')).toBe(false)
    expect(caHopNhom(hc, 'BO', true)).toBe(false)
  })

  it('xoay ca không nhận HC', () => {
    expect(caHopNhom(hc, 'XOAY_CA')).toBe(false)
    expect(caHopNhom(sang, 'XOAY_CA')).toBe(true)
  })

  it('vùng chọn lẫn hai nhóm chỉ còn ca nghỉ; vùng rỗng giữ nguyên', () => {
    const ds = [hc, off, sang]
    expect(caChoNhom(ds, ['BO', 'XOAY_CA']).map((c) => c.id)).toEqual([2])
    expect(caChoNhom(ds, ['BO']).map((c) => c.id)).toEqual([1, 2])
    expect(caChoNhom(ds, []).map((c) => c.id)).toEqual([1, 2, 3])
  })
})
