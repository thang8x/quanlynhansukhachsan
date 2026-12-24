import { describe, expect, it } from 'vitest'
import {
  apDungGoiY, canhBaoHopDong, congThang, formHopDongRong, inputTaoHopDong, kiemTraHopDong, lamTron2, luongApDung,
  soNgayLich, tongHopLuong, type FormHopDong, type GoiYHopDong, type LoaiPhuCapGon, type TraLoaiPhuCap,
} from '@/utils/formHopDong'

const ten = (k: string) => k
const goiY: GoiYHopDong = {
  loaiGoiY: 'XAC_DINH_THOI_HAN', loaiBiKhoa: [], lyDo: [], soLanXacDinhThoiHanLienTiep: 1,
  ngayHieuLucGoiY: '2027-01-01', ngayHetHanGoiY: '2027-12-31', soNgayThuViecToiDa: 60, chucDanhId: 5, boPhanId: 2,
  luongToiThieuVung: 4_960_000, mucGioToiThieuVung: 23_800, luongCoBanGoiY: 8_000_000, luongHieuQuaGoiY: 2_000_000,
  luongDongBaoHiemGoiY: 8_000_000, phuCapGoiY: [{ loaiPhuCapId: 1, soTien: 500_000, tyLe: null }],
  nhomLaoDongGoiY: 'XOAY_CA', thoiGioLamViecGoiY: '48h/tuần', tyLeLuongThuViecToiThieu: 85,
  thoiGioLamViecBo: '40h/tuần', thoiGioLamViecXoayCa: '48h/tuần',
  hopDongHienHanh: { id: 9, soHopDong: 'HD-2026-00009', loai: 'XAC_DINH_THOI_HAN', ngayHetHan: '2026-12-31' },
}
const LOAI: Record<number, LoaiPhuCapGon> = {
  1: { id: 1, tinhBaoHiem: true, donViTinh: 'SO_TIEN', coSoTinh: null, cachTinh: 'THEO_THANG' },
  2: { id: 2, tinhBaoHiem: true, donViTinh: 'TY_LE', coSoTinh: 'LUONG_CO_BAN', cachTinh: 'THEO_THANG' },
  3: { id: 3, tinhBaoHiem: false, donViTinh: 'SO_TIEN', coSoTinh: null, cachTinh: 'THEO_NGAY_CONG' },
}
const tra: TraLoaiPhuCap = (id) => LOAI[id]
const hopLe = (): FormHopDong => apDungGoiY(formHopDongRong(7, '2026-12-23'), goiY, 9)
const thuViec = (): FormHopDong => ({
  ...hopLe(), loai: 'THU_VIEC', ngayHetHan: '2027-02-01',
  luongCoBanChinhThuc: '10000001', luongHieuQuaChinhThuc: '3333333', tyLeLuongThuViec: '85',
})
const nc = { goiY, soNgayThuViecToiDa: 60 }

describe('ngày hợp đồng', () => {
  it('cộng tháng kẹp cuối tháng; đếm ngày gồm cả hai đầu', () => {
    expect(congThang('2027-01-31', 1)).toBe('2027-02-28')
    expect(congThang('2027-01-01', 36)).toBe('2030-01-01')
    expect(soNgayLich('2027-01-01', '2027-01-01')).toBe(1)
    expect(soNgayLich('2027-01-01', '2027-03-01')).toBe(60)
  })
})

describe('apDungGoiY / inputTaoHopDong', () => {
  it('điền loại, ngày, nhóm, thời giờ, lương, phụ cấp theo gợi ý và gửi số', () => {
    const f = hopLe()
    expect(f).toMatchObject({
      loai: 'XAC_DINH_THOI_HAN', hopDongTruocId: 9, ngayHetHan: '2027-12-31', chucDanhId: 5, luongCoBan: '8000000',
      nhomLaoDong: 'XOAY_CA', thoiGioLamViec: '48h/tuần', tyLeLuongThuViec: '85', luongCoBanChinhThuc: '8000000',
    })
    const input = inputTaoHopDong(f, tra)
    expect(input).toMatchObject({
      nhanVienId: 7, nhomLaoDong: 'XOAY_CA', luongCoBan: 8_000_000, luongHieuQua: 2_000_000,
      tyLeLuongThuViec: null, luongCoBanChinhThuc: null, luongHieuQuaChinhThuc: null,
    })
    expect(input.phuCap).toEqual([{ loaiPhuCapId: 1, soTien: 500_000, tyLe: null }])
  })
  it('HĐ không xác định thời hạn không gửi ngày hết hạn', () => {
    expect(inputTaoHopDong({ ...hopLe(), loai: 'KHONG_XAC_DINH_THOI_HAN' }, tra).ngayHetHan).toBeNull()
  })
  it('thử việc: lương = chính thức × tỷ lệ, làm tròn 2 số lẻ (Q4); phụ cấp tỷ lệ gửi tyLe', () => {
    expect(lamTron2(8_500_000.845)).toBe(8_500_000.85)
    expect(luongApDung(thuViec())).toEqual({ coBan: 8_500_000.85, hieuQua: 2_833_333.05 })
    const input = inputTaoHopDong({ ...thuViec(), phuCap: [{ loaiPhuCapId: 2, giaTri: '30' }] }, tra)
    expect(input).toMatchObject({
      luongCoBan: 8_500_000.85, luongHieuQua: 2_833_333.05, tyLeLuongThuViec: 85,
      luongCoBanChinhThuc: 10_000_001, luongHieuQuaChinhThuc: 3_333_333,
    })
    expect(input.phuCap).toEqual([{ loaiPhuCapId: 2, soTien: null, tyLe: 30 }])
  })
})

describe('kiemTraHopDong', () => {
  it('form theo gợi ý hợp lệ', () => {
    expect(kiemTraHopDong(hopLe(), ten, nc, tra)).toEqual({})
    expect(kiemTraHopDong(thuViec(), ten, nc, tra)).toEqual({})
  })
  it('thiếu trường bắt buộc', () => {
    const loi = kiemTraHopDong(formHopDongRong(null, '2026-12-23'), ten, { goiY: null, soNgayThuViecToiDa: null }, tra)
    expect(loi.nhanVienId?.ma).toBe('E0010')
    expect(loi.ngayHetHan?.ma).toBe('E0010')
    expect(loi.luongCoBan?.ma).toBe('E0010')
    expect(loi.chucDanhId?.ma).toBe('E0010')
  })
  it('ngày hết hạn trước hiệu lực; XĐTH quá 36 tháng; thử việc quá hạn chức danh', () => {
    expect(kiemTraHopDong({ ...hopLe(), ngayHetHan: '2026-12-31' }, ten, nc, tra).ngayHetHan?.ma).toBe('E0011')
    expect(kiemTraHopDong({ ...hopLe(), ngayHetHan: '2030-01-01' }, ten, nc, tra).ngayHetHan?.ma).toBe('E6005')
    expect(kiemTraHopDong({ ...hopLe(), ngayHetHan: '2029-12-31' }, ten, nc, tra).ngayHetHan).toBeUndefined()
    expect(kiemTraHopDong({ ...thuViec(), ngayHetHan: '2027-03-02' }, ten, nc, tra).ngayHetHan).toMatchObject({ ma: 'E6003', thamSo: { n: 60 } })
  })
  it('tỷ lệ lương thử việc trong [tối thiểu, 100] (BR-32); bắt buộc lương CB chính thức', () => {
    expect(kiemTraHopDong({ ...thuViec(), tyLeLuongThuViec: '84.99' }, ten, nc, tra).tyLeLuongThuViec?.ma).toBe('E6004')
    expect(kiemTraHopDong({ ...thuViec(), tyLeLuongThuViec: '100.5' }, ten, nc, tra).tyLeLuongThuViec?.ma).toBe('E6004')
    expect(kiemTraHopDong({ ...thuViec(), tyLeLuongThuViec: '' }, ten, nc, tra).tyLeLuongThuViec?.ma).toBe('E0010')
    expect(kiemTraHopDong({ ...thuViec(), luongCoBanChinhThuc: '' }, ten, nc, tra).luongCoBanChinhThuc?.ma).toBe('E0010')
    const ncTam = { ...nc, goiY: { ...goiY, tyLeLuongThuViecToiThieu: 90 } }
    expect(kiemTraHopDong({ ...thuViec(), tyLeLuongThuViec: '88' }, ten, ncTam, tra).tyLeLuongThuViec?.ma).toBe('E6004')
  })
  it('lương đóng BH dưới tối thiểu vùng theo hình thức trả lương (BR-36)', () => {
    expect(kiemTraHopDong({ ...hopLe(), luongDongBaoHiem: '4000000' }, ten, nc, tra).luongDongBaoHiem?.ma).toBe('E6007')
    expect(kiemTraHopDong({ ...hopLe(), hinhThucTraLuong: 'THEO_GIO', luongDongBaoHiem: '30000' }, ten, nc, tra).luongDongBaoHiem).toBeUndefined()
  })
  it('loại bị khóa khi không tái ký; phụ cấp trùng loại hoặc tỷ lệ = 0', () => {
    const khoa = { goiY: { ...goiY, loaiBiKhoa: ['THU_VIEC' as const] }, soNgayThuViecToiDa: 60 }
    expect(kiemTraHopDong({ ...thuViec(), hopDongTruocId: null }, ten, khoa, tra).loai?.ma).toBe('E6035')
    const trung = { ...hopLe(), phuCap: [{ loaiPhuCapId: 1, giaTri: '1' }, { loaiPhuCapId: 1, giaTri: '2' }] }
    expect(kiemTraHopDong(trung, ten, nc, tra).phuCap?.ma).toBe('E6036')
    expect(kiemTraHopDong({ ...hopLe(), phuCap: [{ loaiPhuCapId: 2, giaTri: '0' }] }, ten, nc, tra).phuCap?.ma).toBe('E6036')
    expect(kiemTraHopDong({ ...hopLe(), phuCap: [{ loaiPhuCapId: 2, giaTri: '250' }] }, ten, nc, tra).phuCap).toBeUndefined()
  })
})

describe('tổng hợp lương & cảnh báo', () => {
  it('thỏa thuận = cơ bản + hiệu quả; tổng / tháng chỉ cộng phụ cấp khoán tháng, tỷ lệ quy ra tiền', () => {
    const f = { ...hopLe(), phuCap: [{ loaiPhuCapId: 1, giaTri: '500000' }, { loaiPhuCapId: 2, giaTri: '10' }, { loaiPhuCapId: 3, giaTri: '30000' }] }
    expect(tongHopLuong(f, tra)).toMatchObject({
      thoaThuan: 10_000_000, phuCap: 1_300_000, tong: 11_300_000, phuCapTinhBh: 1_300_000, soPhuCapKhongCoDinh: 1, chinhThuc: null,
    })
    expect(tongHopLuong(thuViec(), tra).chinhThuc).toBe(13_333_334)
  })
  it('W6002 khi lương BH > cơ bản + phụ cấp tính BH; W6008 ở lần XĐTH cuối; W6009 khi nhóm khác hồ sơ', () => {
    expect(canhBaoHopDong({ ...hopLe(), luongDongBaoHiem: '9000000' }, tra, nc).map((c) => c.ma)).toEqual(['W6002', 'W6008'])
    expect(canhBaoHopDong(hopLe(), tra, { ...nc, goiY: { ...goiY, soLanXacDinhThoiHanLienTiep: 0 } })).toEqual([])
    expect(canhBaoHopDong({ ...hopLe(), hopDongTruocId: null, nhomLaoDong: 'BO' }, tra, nc).map((c) => c.ma)).toEqual(['W6009'])
  })
})
