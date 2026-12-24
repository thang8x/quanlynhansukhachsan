import { describe, expect, it } from 'vitest'
import { doiO, dsNgayTu, gomThayDoi, khoaO, loaiHienThi, oBiKhoa, type ONgay } from '@/utils/lichNghiTuan'

const o = (ngay: string, loai: ONgay['loai'], daChot = false): ONgay => ({ ngay, loai, daKhaiBao: false, daChot })

describe('lichNghiTuan', () => {
  it('dsNgayTu sinh 14 ngày liên tiếp, qua tháng', () => {
    const ds = dsNgayTu('2026-12-28')
    expect(ds).toHaveLength(14)
    expect(ds[0]).toBe('2026-12-28')
    expect(ds[4]).toBe('2027-01-01')
    expect(ds[13]).toBe('2027-01-10')
  })

  it('ô lễ, ngoài thời gian làm việc, kỳ đã chốt bị khóa', () => {
    expect(oBiKhoa(o('2026-12-24', 'LE'))).toBe(true)
    expect(oBiKhoa(o('2026-12-24', 'KHONG_THUOC_NHAN_SU'))).toBe(true)
    expect(oBiKhoa(o('2026-12-24', 'LAM_VIEC', true))).toBe(true)
    expect(oBiKhoa(o('2026-12-24', 'NGHI_TUAN'))).toBe(false)
    const tdCu = new Map<string, boolean>()
    expect(doiO(1, o('2026-12-24', 'LE'), tdCu)).toBe(tdCu)
  })

  it('bấm ô làm ⇒ nghỉ; bấm lần nữa ⇒ bỏ thay đổi', () => {
    const ngay = o('2026-12-24', 'LAM_VIEC')
    const lan1 = doiO(7, ngay, new Map())
    expect(lan1.get(khoaO(7, '2026-12-24'))).toBe(true)
    expect(loaiHienThi(7, ngay, lan1)).toBe('NGHI_TUAN')
    const lan2 = doiO(7, ngay, lan1)
    expect(lan2.size).toBe(0)
    expect(loaiHienThi(7, ngay, lan2)).toBe('LAM_VIEC')
  })

  it('bấm ô nghỉ tuần ⇒ làm (laNgayNghi = false); không sửa Map cũ', () => {
    const cu = new Map<string, boolean>()
    const moi = doiO(3, o('2026-12-27', 'NGHI_TUAN'), cu)
    expect(moi.get(khoaO(3, '2026-12-27'))).toBe(false)
    expect(cu.size).toBe(0)
  })

  it('gomThayDoi nhóm theo NV, ngày tăng dần', () => {
    const td = new Map<string, boolean>([
      [khoaO(5, '2026-12-30'), true],
      [khoaO(2, '2026-12-25'), false],
      [khoaO(5, '2026-12-24'), false],
    ])
    expect(gomThayDoi(td)).toEqual([
      { nhanVienId: 2, dsNgay: [{ ngay: '2026-12-25', laNgayNghi: false }] },
      { nhanVienId: 5, dsNgay: [{ ngay: '2026-12-24', laNgayNghi: false }, { ngay: '2026-12-30', laNgayNghi: true }] },
    ])
  })
})
