import { describe, expect, it } from 'vitest'
import vi from '@/i18n/locales/vi'
import en from '@/i18n/locales/en'
import fr from '@/i18n/locales/fr'
import { MA_THONG_BAO_THEO_LOI } from '@/i18n/maThongBao'
import { i18n } from '@/i18n'
import { thongDiepTheoMa } from '@/utils/loi'

/** Liệt kê mọi khóa lá dạng "a.b.c". */
function cacKhoa(obj: object, tienTo = ''): string[] {
  return Object.entries(obj).flatMap(([k, v]) =>
    typeof v === 'object' && v !== null ? cacKhoa(v as object, `${tienTo}${k}.`) : [`${tienTo}${k}`],
  )
}

describe('i18n – danh mục thông báo', () => {
  it('en và fr có đúng bộ khóa như vi', () => {
    const khoaVi = cacKhoa(vi).sort()
    expect(cacKhoa(en).sort()).toEqual(khoaVi)
    expect(cacKhoa(fr).sort()).toEqual(khoaVi)
  })

  it('mã thông báo đúng định dạng N/Q/E/W + 4 chữ số (CLAUDE.md quy tắc 6)', () => {
    for (const ma of Object.keys(vi.thongBao)) expect(ma).toMatch(/^[NQEW]\d{4}$/)
  })

  it('mọi mã backend được ánh xạ tới mã có trong danh mục', () => {
    for (const ma of Object.values(MA_THONG_BAO_THEO_LOI)) expect(vi.thongBao).toHaveProperty(ma)
  })
})

describe('thongDiepTheoMa', () => {
  it('dịch mã backend đã ánh xạ theo ngôn ngữ hiện tại', () => {
    i18n.global.locale.value = 'vi'
    expect(thongDiepTheoMa('SO_QUYET_DINH_DA_TON_TAI', 'x')).toEqual({ maThongBao: 'E4002', noiDung: vi.thongBao.E4002 })
    i18n.global.locale.value = 'en'
    expect(thongDiepTheoMa('SO_QUYET_DINH_DA_TON_TAI', 'x').noiDung).toBe(en.thongBao.E4002)
    i18n.global.locale.value = 'vi'
  })

  it('THIEU_THONG_TIN_QUYET_DINH giữ danh sách trường backend nêu', () => {
    const kq = thongDiepTheoMa('THIEU_THONG_TIN_QUYET_DINH', 'Còn thiếu: bộ phận mới, chức danh mới.')
    expect(kq.maThongBao).toBe('E4008')
    expect(kq.noiDung).toContain('bộ phận mới, chức danh mới.')
    expect(kq.noiDung).not.toContain('Còn thiếu')
  })

  it('mã chưa ánh xạ ⇒ dùng message backend; rỗng ⇒ E0002', () => {
    expect(thongDiepTheoMa('DU_LIEU_KHONG_HOP_LE', 'Ngày sai')).toEqual({ noiDung: 'Ngày sai' })
    expect(thongDiepTheoMa('MA_LA', '').noiDung).toBe(vi.thongBao.E0002)
  })

  it('ngôn ngữ mặc định là vi', () => {
    expect(i18n.global.fallbackLocale.value).toBe('vi')
  })
})

describe('THIEU_THONG_TIN_TIEP_NHAN', () => {
  it('dịch từng mã trường backend gửi', () => {
    i18n.global.locale.value = 'vi'
    const kq = thongDiepTheoMa('THIEU_THONG_TIN_TIEP_NHAN', 'Còn thiếu thông tin để tiếp nhận: SO_CCCD, DAN_TOC.')
    expect(kq.maThongBao).toBe('E5014')
    expect(kq.noiDung).toContain('Số CCCD, Dân tộc')
  })
})
