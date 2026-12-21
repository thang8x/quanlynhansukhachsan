import { createI18n } from 'vue-i18n'
import vi, { type MessageSchema } from './locales/vi'
import en from './locales/en'
import fr from './locales/fr'

/** Ngôn ngữ hỗ trợ (CLAUDE.md – Tech Stack); mặc định tiếng Việt. */
export const DANH_SACH_NGON_NGU = ['vi', 'en', 'fr'] as const
export type NgonNgu = (typeof DANH_SACH_NGON_NGU)[number]

const KHOA_LUU = 'hotelhr.ngonNgu'

function ngonNguDaLuu(): NgonNgu {
  const giaTri = typeof localStorage === 'undefined' ? null : localStorage.getItem(KHOA_LUU)
  return (DANH_SACH_NGON_NGU as readonly string[]).includes(giaTri ?? '') ? (giaTri as NgonNgu) : 'vi'
}

export const i18n = createI18n<[MessageSchema], NgonNgu, false>({
  legacy: false,
  locale: ngonNguDaLuu(),
  fallbackLocale: 'vi',
  messages: { vi, en, fr },
})

/** Dịch ngoài component (store, utils). Trong component dùng `useI18n()`. */
export const t = i18n.global.t

export function doiNgonNgu(ngonNgu: NgonNgu): void {
  i18n.global.locale.value = ngonNgu
  localStorage.setItem(KHOA_LUU, ngonNgu)
  document.documentElement.lang = ngonNgu
}
