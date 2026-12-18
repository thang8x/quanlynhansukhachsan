import { describe, expect, it } from 'vitest'
import type { QuyenCuaVaiTroFieldsFragment } from '@/graphql/generated/graphql'
import { datPhamVi, datQuyen, demThayDoi, nhomTheoPhanHe, sangInputQuyen, taoBanNhap } from '@/utils/maTranQuyen'

const dong = (id: number, phanHe: string, coPhamVi: boolean, duocCap: boolean, phamVi: QuyenCuaVaiTroFieldsFragment['phamVi'] = null): QuyenCuaVaiTroFieldsFragment => ({
  duocCap,
  phamVi,
  khoaKhongGo: false,
  quyen: { id, ma: `Q${id}`, ten: `Quyền ${id}`, phanHe, coPhamVi },
})

const DS = [
  dong(1, 'Nhân sự', true, true, 'BO_PHAN'),
  dong(2, 'Hệ thống', false, true, 'TOAN_KHACH_SAN'),
  dong(3, 'Nhân sự', true, false),
]

describe('maTranQuyen', () => {
  it('gom theo phân hệ giữ thứ tự', () => {
    const nhom = nhomTheoPhanHe(DS)
    expect(nhom.map((n) => n.phanHe)).toEqual(['Nhân sự', 'Hệ thống'])
    expect(nhom[0]?.dong.map((d) => d.quyen.id)).toEqual([1, 3])
  })

  it('đếm thay đổi: bật, tắt, đổi phạm vi; quay lại như cũ thì về 0', () => {
    const goc = taoBanNhap(DS)
    expect(demThayDoi(goc, goc)).toBe(0)
    let nhap = datQuyen(goc, DS[2]!, true)
    nhap = datQuyen(nhap, DS[1]!, false)
    nhap = datPhamVi(nhap, 1, 'TOAN_KHACH_SAN')
    expect(demThayDoi(goc, nhap)).toBe(3)
    nhap = datPhamVi(datQuyen(datQuyen(nhap, DS[2]!, false), DS[1]!, true), 1, 'BO_PHAN')
    expect(demThayDoi(goc, nhap)).toBe(0)
  })

  it('bật quyền có phạm vi mặc định CA_NHAN, không phạm vi luôn TOAN_KHACH_SAN', () => {
    const nhap = datQuyen(taoBanNhap(DS), DS[2]!, true)
    expect(nhap[3]).toEqual({ duocCap: true, phamVi: 'CA_NHAN' })
    expect(sangInputQuyen(DS, nhap)).toEqual([
      { quyenId: 1, phamVi: 'BO_PHAN' },
      { quyenId: 2, phamVi: 'TOAN_KHACH_SAN' },
      { quyenId: 3, phamVi: 'CA_NHAN' },
    ])
  })
})
