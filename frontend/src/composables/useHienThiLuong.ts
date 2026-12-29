import { useI18n } from 'vue-i18n'
import { dinhDangSo, dinhDangTien } from '@/utils/dinhDang'

/** Tỷ lệ lương lưu theo thang 0–100 ("8" = 8 %), khác `dinhDangPhanTram` (thang 0–1). */
export const phanTram = (so: number) => `${dinhDangSo(so)}%`

/**
 * Hiển thị tên khoản / tham số lương theo ngôn ngữ (module-6/05 §6): khoản hệ thống và tham số dịch theo mã,
 * khoản người dùng tạo giữ `ten` từ DB. Giá trị tham số định dạng theo `kieu`.
 */
export function useHienThiLuong() {
  const { t, te } = useI18n()

  const tenKhoan = (ma: string, ten: string) => (te(`luong.khoan.${ma}`) ? t(`luong.khoan.${ma}`) : ten)
  const tenThamSo = (ma: string, ten: string) => (te(`luong.thamSoTen.${ma}`) ? t(`luong.thamSoTen.${ma}`) : ten)

  function giaTriThamSo(kieu: string, giaTri: string | null | undefined): string {
    if (giaTri == null || giaTri === '') return t('chung.khongCo')
    const so = Number(giaTri)
    switch (kieu) {
      case 'TIEN': return Number.isFinite(so) ? dinhDangTien(so) : giaTri
      case 'PHAN_TRAM': return Number.isFinite(so) ? phanTram(so) : giaTri
      case 'SO': case 'SO_NGUYEN': return Number.isFinite(so) ? dinhDangSo(so) : giaTri
      case 'BOOL': return t(giaTri === 'true' ? 'luong.coKhong.co' : 'luong.coKhong.khong')
      case 'LUA_CHON': return te(`luong.hinhThucSvc.${giaTri}`) ? t(`luong.hinhThucSvc.${giaTri}`) : giaTri
      default: return giaTri
    }
  }

  return { tenKhoan, tenThamSo, giaTriThamSo }
}
