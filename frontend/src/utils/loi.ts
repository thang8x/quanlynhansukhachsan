import { ApolloError } from '@apollo/client/core'
import { i18n, t } from '@/i18n'
import { MA_THONG_BAO_THEO_LOI } from '@/i18n/maThongBao'

/** Lỗi nghiệp vụ trong trường `loi` của payload mutation (`LoiNghiepVu { ma message }`). */
export interface LoiNghiepVu {
  ma: string
  message: string
  /** Chi tiết kèm lỗi (VD mã trường thiếu của `THIEU_DU_LIEU_IN`). */
  chiTiet?: readonly string[] | null
}

/** Mã lỗi phía client (không đến từ backend). */
export const MA_LOI_KET_NOI = 'LOI_KET_NOI'
export const MA_LOI_KHONG_XAC_DINH = 'LOI_KHONG_XAC_DINH'

/**
 * Thông điệp theo mã thông báo đã dịch (`i18n/maThongBao.ts`, CLAUDE.md quy tắc 6–7).
 * `THIEU_THONG_TIN_QUYET_DINH` giữ danh sách trường backend nêu. Mã chưa ánh xạ ⇒ `message` backend.
 */
export function thongDiepTheoMa(
  ma: string, message: string, chiTiet?: readonly string[] | null,
): { maThongBao?: string; noiDung: string } {
  if (ma === 'THIEU_DU_LIEU_IN' && chiTiet?.length)
    return { maThongBao: 'E6027', noiDung: t('thongBao.E6027', { chiTiet: chiTiet.join(', ') }) }
  if (ma === 'THIEU_THONG_TIN_QUYET_DINH')
    return { maThongBao: 'E4008', noiDung: t('thongBao.E4008', { chiTiet: message.replace(/^Còn thiếu:\s*/, '') }) }
  if (ma === 'THIEU_THONG_TIN_TIEP_NHAN') return { maThongBao: 'E5014', noiDung: t('thongBao.E5014', { chiTiet: dichTruongTiepNhan(message) }) }
  if (ma === 'KY_DON_TU_CON_VIEC_DO')
    return { maThongBao: 'E7021', noiDung: t('thongBao.E7021', { cho: chiTiet?.[0] ?? '?', xn: chiTiet?.[1] ?? '?' }) }
  const maThongBao = MA_THONG_BAO_THEO_LOI[ma]
  if (!maThongBao) return { noiDung: message || t('thongBao.E0002') }
  return { maThongBao, noiDung: t(`thongBao.${maThongBao}` as never, { chiTiet: chiTiet?.join(', ') ?? '' }) }
}

/** Lỗi đã chuẩn hóa để UI chỉ cần đọc `ma` + `message`. */
export class LoiUngDung extends Error {
  readonly ma: string
  /** Mã thông báo FE (E/W + 4 số) khi đã ánh xạ; undefined = dùng nguyên message backend. */
  readonly maThongBao?: string
  /** Chi tiết backend gửi kèm (`LoiNghiepVu.chiTiet`) – rỗng khi không có. */
  readonly chiTiet: readonly string[]

  constructor(ma: string, message: string, chiTiet?: readonly string[] | null) {
    const { maThongBao, noiDung } = thongDiepTheoMa(ma, message, chiTiet)
    super(noiDung)
    this.name = 'LoiUngDung'
    this.ma = ma
    this.maThongBao = maThongBao
    this.chiTiet = chiTiet ?? []
  }
}

/** Payload theo mutation conventions của HotChocolate: `{ ketQua, loi }`. */
interface PayloadNghiepVu<T> {
  ketQua?: T | null
  loi?: ReadonlyArray<Partial<LoiNghiepVu> | { __typename?: string }> | null
}

function laLoiNghiepVu(giaTri: unknown): giaTri is LoiNghiepVu {
  return typeof giaTri === 'object' && giaTri !== null && 'ma' in giaTri && 'message' in giaTri
}

/**
 * Mở payload mutation: trả `ketQua` nếu thành công, ngược lại ném `LoiUngDung` của lỗi đầu tiên.
 * Dùng: `const ketQua = moPayload(data?.dangNhap)`.
 */
export function moPayload<T>(payload: PayloadNghiepVu<T> | null | undefined): T {
  const loiDauTien = payload?.loi?.find(laLoiNghiepVu)
  if (loiDauTien) throw new LoiUngDung(loiDauTien.ma, loiDauTien.message, loiDauTien.chiTiet)
  if (payload?.ketQua == null) throw new LoiUngDung(MA_LOI_KHONG_XAC_DINH, '')
  return payload.ketQua
}

/** Chuẩn hóa mọi loại lỗi (Apollo, mạng, nghiệp vụ) về `LoiUngDung`. */
export function chuanHoaLoi(loi: unknown): LoiUngDung {
  if (loi instanceof LoiUngDung) return loi

  if (loi instanceof ApolloError) {
    const loiGraphQL = loi.graphQLErrors[0]
    if (loiGraphQL) {
      const ma = typeof loiGraphQL.extensions?.code === 'string' ? loiGraphQL.extensions.code : MA_LOI_KHONG_XAC_DINH
      return new LoiUngDung(ma, loiGraphQL.message)
    }
    if (loi.networkError) return new LoiUngDung(MA_LOI_KET_NOI, loi.networkError.message)
  }

  if (loi instanceof TypeError) return new LoiUngDung(MA_LOI_KET_NOI, loi.message)
  return new LoiUngDung(MA_LOI_KHONG_XAC_DINH, loi instanceof Error ? loi.message : '')
}

/** Backend liệt kê mã trường thiếu (`SO_CCCD, DAN_TOC`) ⇒ dịch từng mã theo `tuyenDung.truongTiepNhan.*` (quy tắc 7). */
export function dichTruongTiepNhan(message: string): string {
  const ma = message.match(/[A-Z][A-Z_]+[A-Z]/g) ?? []
  const khoa = (m: string) => `tuyenDung.truongTiepNhan.${m}`
  return ma.map((m) => (i18n.global.te(khoa(m)) ? t(khoa(m) as never) : m)).join(', ')
}
