import { describe, expect, it } from 'vitest'
import { idSapHetHan, nguonConGio, type NguonNghiBu } from '@/utils/nguonNghiBu'

const n = (butToanId: number, hanDung: string, conLai: number, donTuId: number | null = null): NguonNghiBu =>
  ({ butToanId, ngayHieuLuc: '2026-01-01', hanDung, conLai, donTuId })

describe('nguonNghiBu', () => {
  it('chỉ giữ nguồn còn giờ, sắp theo hạn tăng dần', () => {
    const ds = nguonConGio([n(1, '2026-12-01', 2), n(2, '2026-06-01', 0), n(3, '2026-03-01', 4)])
    expect(ds.map((x) => x.butToanId)).toEqual([3, 1])
  })

  it('đánh dấu các nguồn hạn sớm nhất cộng đủ tổng sắp hết hạn', () => {
    const ds = [n(1, '2027-05-01', 8), n(2, '2027-01-10', 2.5), n(3, '2027-01-05', 1.5)]
    expect([...idSapHetHan(ds, 4)].sort()).toEqual([2, 3])
  })

  it('tổng bằng 0 ⇒ không nguồn nào sắp hết hạn', () => {
    expect(idSapHetHan([n(1, '2027-01-01', 3)], 0).size).toBe(0)
  })
})
