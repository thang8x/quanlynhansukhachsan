import { describe, expect, it } from 'vitest'
import {
  formPhuLucRong, inputTaoPhuLuc, khoangLuongApDung, kiemTraPhuLuc, luongSauPhuLuc, ngayTruoc,
} from '@/utils/formPhuLuc'
import type { TraLoaiPhuCap } from '@/utils/formHopDong'

const traLoai: TraLoaiPhuCap = (id) => ({
  id, tinhBaoHiem: false, donViTinh: id === 2 ? 'TY_LE' : 'SO_TIEN', coSoTinh: id === 2 ? 'LUONG_CO_BAN' : null, cachTinh: 'THEO_THANG',
})
const ten = (k: string) => k

describe('formPhuLuc', () => {
  it('không có thay đổi ⇒ E6021', () => {
    expect(kiemTraPhuLuc(formPhuLucRong('2027-01-01'), ten, traLoai).chung?.ma).toBe('E6021')
  })

  it('lương cơ bản 0 bị chặn, phụ cấp 0 được (bỏ phụ cấp)', () => {
    const f = { ...formPhuLucRong('2027-01-01'), luongCoBanMoi: '0', phuCap: [{ loaiPhuCapId: 1, giaTri: '0' }] }
    const loi = kiemTraPhuLuc(f, ten, traLoai)
    expect(loi.luongCoBanMoi?.ma).toBe('E6033')
    expect(loi.phuCap).toBeUndefined()
    expect(loi.chung).toBeUndefined()
  })

  it('phụ cấp trùng loại ⇒ E6036', () => {
    const f = { ...formPhuLucRong('2027-01-01'), phuCap: [{ loaiPhuCapId: 1, giaTri: '1' }, { loaiPhuCapId: 1, giaTri: '2' }] }
    expect(kiemTraPhuLuc(f, ten, traLoai).phuCap?.ma).toBe('E6036')
  })

  it('ô trống giữ mức đang áp dụng; thỏa thuận = CB + HQ', () => {
    const f = { ...formPhuLucRong('2027-01-01'), luongCoBanMoi: '12.000.000' }
    expect(luongSauPhuLuc(f, { luongCoBan: 9_000_000, luongHieuQua: 1_000_000, luongDongBaoHiem: 9_000_000 }))
      .toEqual({ coBan: 12_000_000, hieuQua: 1_000_000, thoaThuan: 13_000_000, baoHiem: 9_000_000 })
  })

  it('input: ô trống ⇒ null, phụ cấp theo đơn vị tính', () => {
    const f = {
      ...formPhuLucRong('2027-01-01'), luongHieuQuaMoi: '2.000.000', noiDung: '  ',
      phuCap: [{ loaiPhuCapId: 1, giaTri: '500.000' }, { loaiPhuCapId: 2, giaTri: '5,5' }],
    }
    expect(inputTaoPhuLuc(f, traLoai, 7)).toEqual({
      hopDongId: 7, ngayKy: '2027-01-01', ngayHieuLuc: '2027-01-01', luongCoBanMoi: null, luongHieuQuaMoi: 2_000_000,
      luongDongBaoHiemMoi: null, noiDung: null,
      phuCap: [{ loaiPhuCapId: 1, soTien: 500_000, tyLe: null }, { loaiPhuCapId: 2, soTien: null, tyLe: 5.5 }],
    })
  })

  it('ngày trước qua tháng / năm', () => {
    expect(ngayTruoc('2027-01-01')).toBe('2026-12-31')
    expect(ngayTruoc('2028-03-01')).toBe('2028-02-29')
  })
})

describe('khoangLuongApDung', () => {
  it('HĐ dài ⇒ 365 ngày gần nhất tới hôm nay', () => {
    expect(khoangLuongApDung({ ngayHieuLuc: '2020-01-01', ngayHetHan: null }, '2026-12-17'))
      .toEqual({ tuNgay: '2025-12-17', denNgay: '2026-12-17' })
  })
  it('HĐ ngắn đã chấm dứt ⇒ trọn thời hạn tới ngày chấm dứt', () => {
    expect(khoangLuongApDung({ ngayHieuLuc: '2026-03-01', ngayHetHan: '2027-02-28', ngayChamDut: '2026-06-30' }, '2026-12-17'))
      .toEqual({ tuNgay: '2026-03-01', denNgay: '2026-06-30' })
  })
  it('HĐ chưa bắt đầu ⇒ null', () => {
    expect(khoangLuongApDung({ ngayHieuLuc: '2027-01-01' }, '2026-12-17')).toBeNull()
  })
})
