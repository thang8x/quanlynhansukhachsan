import { describe, expect, it } from 'vitest'
import { TRANG_THAI_DANG_LAM, docBoLoc, ghiBoLoc, taoOrder, taoWhere } from '@/composables/useDanhSachNhanVien'

describe('bộ lọc danh sách NV ↔ query string', () => {
  it('mặc định: đang làm việc, không ghi lên URL', () => {
    const b = docBoLoc({})
    expect(b.trangThai).toEqual([...TRANG_THAI_DANG_LAM])
    expect(ghiBoLoc(b)).toEqual({})
  })

  it('đọc / ghi khứ hồi', () => {
    const q = { q: 'binh', boPhanId: '3', trangThai: 'DA_NGHI_VIEC', nhom: 'BO', chucDanhId: '7', loaiHinh: 'THOI_VU' }
    expect(ghiBoLoc(docBoLoc(q))).toEqual(q)
  })

  it('"tat-ca" = không lọc trạng thái; id sai bị bỏ', () => {
    const b = docBoLoc({ trangThai: 'tat-ca', boPhanId: 'abc' })
    expect(b.trangThai).toEqual([])
    expect(b.boPhanId).toBeNull()
    expect(taoWhere(b)).toBeNull()
  })

  it('taoWhere ghép AND các điều kiện', () => {
    expect(taoWhere(docBoLoc({ nhom: 'XOAY_CA' }))).toEqual({
      and: [{ trangThai: { in: [...TRANG_THAI_DANG_LAM] } }, { nhomLaoDong: { eq: 'XOAY_CA' } }],
    })
  })

  it('taoOrder theo cột bảng', () => {
    expect(taoOrder({ key: 'hoTen', direction: 'desc' })).toEqual([{ hoTen: 'DESC' }])
    expect(taoOrder({ key: 'boPhan', direction: 'asc' })).toEqual([{ boPhan: { ten: 'ASC' } }])
    expect(taoOrder(null)).toBeNull()
  })
})
