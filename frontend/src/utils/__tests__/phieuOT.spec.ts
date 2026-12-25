import { describe, expect, it } from 'vitest'
import {
  duDeXemTruocOT, formPhieuOTRong, kiemTraPhieuOT, quaDem, sangInputTaoOT, sangInputXemTruocOT, soGioKhoang, SO_NV_TOI_DA,
  themNhanVien,
} from '@/utils/formPhieuOT'
import {
  bienTheTran, catPhanDoan, heSoPhanTram, khoangGio, khoangThucTe, laCanhBaoOT, phanTramThanh, tongPhanDoan, trangThaiPhieu,
} from '@/utils/phieuOT'

const ten = (k: string) => k

describe('formPhieuOT', () => {
  it('nhận biết qua đêm và tính độ dài khoảng', () => {
    expect(quaDem('22:00', '06:00')).toBe(true)
    expect(quaDem('18:00', '20:30')).toBe(false)
    expect(quaDem('08:00', '08:00')).toBe(true)
    expect(soGioKhoang('22:00', '06:00')).toBe(8)
    expect(soGioKhoang('18:00', '20:30')).toBe(2.5)
    expect(soGioKhoang('08:00', '08:00')).toBe(0)
    expect(soGioKhoang('', '08:00')).toBe(0)
  })

  it('kiểm tra bắt buộc và E7012', () => {
    const f = formPhieuOTRong('2027-03-09')
    const loi = kiemTraPhieuOT(f, ten, { canNhanVien: true })
    expect(Object.keys(loi).sort()).toEqual(['gioBatDau', 'gioKetThuc', 'nhanVienIds'])
    const ngan = { ...f, nhanVienIds: [1], gioBatDau: '18:00', gioKetThuc: '18:15' }
    expect(kiemTraPhieuOT(ngan, ten, { canNhanVien: true }).gioKetThuc?.ma).toBe('E7012')
    expect(kiemTraPhieuOT({ ...ngan, gioKetThuc: '18:30' }, ten, { canNhanVien: true })).toEqual({})
    expect(kiemTraPhieuOT({ ...ngan, nhanVienIds: [], gioKetThuc: '20:00' }, ten, { canNhanVien: false })).toEqual({})
  })

  it('đủ dữ liệu xem trước và chuyển input', () => {
    const f = { ...formPhieuOTRong('2027-03-09', [3, 4]), gioBatDau: '22:00', gioKetThuc: '06:00', lyDo: '  Tiệc  ' }
    expect(duDeXemTruocOT(f)).toBe(true)
    expect(duDeXemTruocOT({ ...f, nhanVienIds: [] })).toBe(false)
    expect(sangInputXemTruocOT(f)).toEqual({
      nhanVienIds: [3, 4], ngayOT: '2027-03-09', gioBatDau: '22:00:00', gioKetThuc: '06:00:00', laLamLeTrongCa: false,
    })
    expect(sangInputTaoOT(f)).toMatchObject({ hinhThucBu: 'TRA_TIEN', lyDo: 'Tiệc' })
    expect(sangInputTaoOT({ ...f, lyDo: ' ' }).lyDo).toBeNull()
  })

  it('thêm NV bỏ trùng và giới hạn số lượng', () => {
    expect(themNhanVien([1, 2], 2)).toEqual([1, 2])
    expect(themNhanVien([1], 2)).toEqual([1, 2])
    const day = Array.from({ length: SO_NV_TOI_DA }, (_, i) => i + 1)
    expect(themNhanVien(day, 999)).toHaveLength(SO_NV_TOI_DA)
  })
})

describe('phieuOT', () => {
  it('màu và độ rộng thanh trần', () => {
    expect(bienTheTran(20, 40)).toBe('neutral')
    expect(bienTheTran(32, 40)).toBe('warning')
    expect(bienTheTran(40, 40)).toBe('warning')
    expect(bienTheTran(41, 40)).toBe('danger')
    expect(phanTramThanh(50, 40)).toBe(100)
    expect(phanTramThanh(10, 0)).toBe(0)
  })

  it('tổng phân đoạn và hệ số', () => {
    const t = tongPhanDoan([{ soGio: 2, heSo: 2.1, laDem: true }, { soGio: 6, heSo: 3.9, laDem: true }, { soGio: 1, heSo: 1.5, laDem: false }])
    expect(t).toEqual({ soGio: 9, soGioDem: 8, gioQuyDoi: 29.1 })
    expect(heSoPhanTram(2.1)).toBe(210)
  })

  it('trạng thái phiếu và mã cảnh báo', () => {
    expect(trangThaiPhieu({ trangThai: 'DA_DUYET', daXacNhanGio: false }).bienThe).toBe('info')
    expect(trangThaiPhieu({ trangThai: 'DA_DUYET', daXacNhanGio: true }).khoa).toBe('tangCa.trangThai.daXacNhan')
    expect(trangThaiPhieu({ trangThai: 'CHO_DUYET', daXacNhanGio: false }).khoa).toBe('donTu.trangThai.CHO_DUYET')
    expect(laCanhBaoOT('W7001')).toBe(true)
    expect(laCanhBaoOT('W7002')).toBe(false)
  })
})

describe('xác nhận giờ', () => {
  const iso = (y: number, m: number, d: number, h: number) => new Date(y, m - 1, d, h, 0, 0).toISOString()
  const bd = iso(2027, 3, 12, 22)
  const kt = iso(2027, 3, 13, 6)

  it('dựng khoảng thực tế qua đêm và chặn ngoài khoảng', () => {
    const k = khoangThucTe(bd, kt, '23:00', '05:00')
    expect(k).toEqual({ tu: new Date(2027, 2, 12, 23).getTime(), den: new Date(2027, 2, 13, 5).getTime() })
    expect(khoangThucTe(bd, kt, '00:30', '04:00')?.tu).toBe(new Date(2027, 2, 13, 0, 30).getTime())
    expect(khoangThucTe(bd, kt, '22:00', '07:00')).toBeNull()
    expect(khoangThucTe(bd, kt, 'xx', '05:00')).toBeNull()
  })

  it('cắt phân đoạn theo khoảng thực tế', () => {
    const doan = [
      { tuLuc: bd, denLuc: iso(2027, 3, 13, 0), ngayLich: '2027-03-12', loaiNgay: 'NGAY_THUONG' as const, laDem: true, soGio: 2, heSo: 2.1 },
      { tuLuc: iso(2027, 3, 13, 0), denLuc: kt, ngayLich: '2027-03-13', loaiNgay: 'NGAY_NGHI_TUAN' as const, laDem: true, soGio: 6, heSo: 2.7 },
    ]
    const k = khoangThucTe(bd, kt, '23:00', '03:00')!
    const cat = catPhanDoan(doan, k.tu, k.den)
    expect(cat.map((d) => d.soGio)).toEqual([1, 3])
    expect(cat[1]!.heSo).toBe(2.7)
    expect(catPhanDoan(doan, k.tu, k.tu)).toEqual([])
  })
})

describe('khoangGio', () => {
  it('đánh dấu qua ngày', () => {
    const iso = (d: number, h: number) => new Date(2027, 2, d, h).toISOString()
    expect(khoangGio(iso(12, 22), iso(13, 6))).toBe('22:00–06:00 (+1)')
    expect(khoangGio(iso(12, 18), iso(12, 20))).toBe('18:00–20:00')
  })
})
