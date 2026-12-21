import { describe, expect, it } from 'vitest'
import { dungHanhTrinh, gheTuyenDung, nhomTheoCot, sapDenHan, thaDuoc, tienDoChang } from '@/utils/tuyenDung'

const ls = (truoc: number | null, sau: number, ngay: string, deNghi: number | null = null) =>
  ({ trangThaiTruoc: truoc, trangThaiSau: sau, thoiDiem: `2026-12-${ngay}T02:00:00Z`, deNghiTuyenDungId: deNghi })

describe('dungHanhTrinh', () => {
  it('chặng trước xong, chặng hiện tại đang đi, phía sau chưa; lấy ngày đến từ lịch sử hồ sơ', () => {
    const h = dungHanhTrinh('PHONG_VAN', [ls(null, 1, '01'), ls(1, 2, '02'), ls(1, 1, '03', 9), ls(2, 3, '04')])
    expect(h.chang.map((c) => c.tinhTrang)).toEqual(['xong', 'xong', 'hienTai', 'chua', 'chua', 'chua'])
    expect(h.chang[2]!.den).toBe('2026-12-04T02:00:00Z')
    expect(h.tiLe).toBeCloseTo(0.4)
  })

  it('đã tiếp nhận ⇒ mọi chặng xong', () => {
    expect(dungHanhTrinh('DA_TIEP_NHAN').chang.every((c) => c.tinhTrang === 'xong')).toBe(true)
  })

  it('không tuyển ⇒ đánh dấu chặng dừng theo lần loại cuối, phía sau bỏ qua', () => {
    const h = dungHanhTrinh('KHONG_TUYEN', [ls(null, 1, '01'), ls(1, 3, '02'), ls(3, 7, '05')])
    expect(h.dungO).toBe('PHONG_VAN')
    expect(h.chang.map((c) => c.tinhTrang)).toEqual(['xong', 'xong', 'dung', 'boQua', 'boQua', 'boQua'])
  })

  it('không tuyển nhưng không có lịch sử (thẻ kanban) ⇒ toàn bộ bỏ qua', () => {
    const h = dungHanhTrinh('KHONG_TUYEN')
    expect(h.dungO).toBeNull()
    expect(h.chang.every((c) => c.tinhTrang === 'boQua')).toBe(true)
  })
})

describe('tienDoChang', () => {
  const rong = { phongVan: [], deNghi: [], soTruongThieu: 0 }
  it('phỏng vấn: số lịch đã xong / lịch còn hiệu lực', () => {
    const kq = tienDoChang('PHONG_VAN', { ...rong, phongVan: [{ trangThai: 'DA_HOAN_THANH' }, { trangThai: 'DA_LEN_LICH' }, { trangThai: 'DA_HUY' }] })
    expect(kq).toEqual({ tiLe: 0.5, khoa: 'phongVan', thamSo: { xong: 1, tong: 2 } })
  })
  it('đề nghị: bước theo đề nghị đang mở', () => {
    expect(tienDoChang('DE_NGHI', { ...rong, deNghi: [{ trangThai: 'DA_HUY' }, { trangThai: 'CHO_DUYET' }] })?.khoa).toBe('deNghi_CHO_DUYET')
  })
  it('nhận việc: số mục đã đủ / 9', () => {
    expect(tienDoChang('NHAN_VIEC', { ...rong, soTruongThieu: 3 })?.thamSo).toEqual({ du: 6, tong: 9 })
  })
})

describe('gheTuyenDung', () => {
  it('đã có → sắp có → trống, không vượt số lượng', () => {
    expect(gheTuyenDung(4, 1, 3)).toEqual(['daCo', 'sapCo', 'sapCo', 'trong'])
    expect(gheTuyenDung(2, 2, 5)).toEqual(['daCo', 'daCo'])
  })
})

describe('kanban', () => {
  it('chỉ thả vào cột backend cho phép, không thả vào chính cột của mình', () => {
    const the = { trangThai: 'MOI' as const, chuyenSangDuoc: ['SANG_LOC', 'KHONG_TUYEN'] as const }
    expect(thaDuoc(the, 'SANG_LOC')).toBe(true)
    expect(thaDuoc(the, 'NHAN_VIEC')).toBe(false)
    expect(thaDuoc(the, 'MOI')).toBe(false)
  })
  it('nhóm hồ sơ theo trạng thái', () => {
    const nhom = nhomTheoCot([{ id: 1, trangThai: 'MOI' as const }, { id: 2, trangThai: 'KHONG_TUYEN' as const }])
    expect(nhom.MOI.map((x) => x.id)).toEqual([1])
    expect(nhom.KHONG_TUYEN).toHaveLength(1)
    expect(nhom.DE_NGHI).toEqual([])
  })
})

describe('sapDenHan', () => {
  it('cảnh báo khi còn thiếu và trong 7 ngày', () => {
    expect(sapDenHan('2026-12-25', '2026-12-20', 1)).toBe(true)
    expect(sapDenHan('2027-01-25', '2026-12-20', 1)).toBe(false)
    expect(sapDenHan('2026-12-25', '2026-12-20', 0)).toBe(false)
  })
})
