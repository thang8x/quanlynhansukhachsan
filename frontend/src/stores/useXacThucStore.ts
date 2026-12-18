import { defineStore } from 'pinia'
import { computed, ref } from 'vue'
import { apolloClient, dangKyLamMoiToken, dangKyNguonAccessToken } from '@/plugins/apollo'
import {
  DangNhapMutation,
  DangXuatMutation,
  DoiMatKhauMutation,
  LamMoiTokenMutation,
} from '@/graphql/xacThuc'
import type { KetQuaDangNhap, ThongTinNguoiDung } from '@/types/graphql'
import {
  dangGhiNho,
  docRefreshToken,
  luuRefreshToken,
  ngheSuKienPhien,
  phatSuKienPhien,
  voiKhoaLamMoi,
  xoaPhien,
} from '@/services/phienDangNhap'
import { MA_LOI_KET_NOI, chuanHoaLoi, moPayload } from '@/utils/loi'
import { THONG_DIEP } from '@/utils/thongDiep'
import { useThongBaoStore } from './useThongBaoStore'

export type TrangThaiPhien = 'chua-khoi-tao' | 'dang-khoi-tao' | 'da-dang-nhap' | 'chua-dang-nhap'

/** Làm mới trước hạn 60s; tối thiểu 5s; mất mạng thì thử lại sau 30s. */
const LAM_MOI_TRUOC_MS = 60_000
const HEN_GIO_TOI_THIEU_MS = 5_000
const THU_LAI_KHI_MAT_MANG_MS = 30_000

/**
 * Phiên đăng nhập. Access token chỉ nằm trong bộ nhớ; refresh token ở storage (services/phienDangNhap).
 * Router guard `await khoiTao()` trước mọi điều hướng; App.vue tự về /dang-nhap khi phiên kết thúc.
 */
export const useXacThucStore = defineStore('xacThuc', () => {
  const accessToken = ref<string | null>(null)
  const nguoiDung = ref<ThongTinNguoiDung | null>(null)
  const trangThai = ref<TrangThaiPhien>('chua-khoi-tao')
  /** Phiên hiện tại dùng localStorage (chia sẻ giữa các tab). */
  const ghiNho = ref(false)
  /** Lý do phiên vừa kết thúc: hết hạn ⇒ giữ `quayLai` để đăng nhập lại về đúng trang. */
  const lyDoKetThuc = ref<'het-han' | 'dang-xuat' | null>(null)

  const daDangNhap = computed(() => trangThai.value === 'da-dang-nhap')
  const batBuocDoiMatKhau = computed(() => nguoiDung.value?.batBuocDoiMatKhau ?? false)

  let henGio: number | undefined
  let promiseKhoiTao: Promise<void> | null = null
  let dangLamMoi: Promise<boolean> | null = null

  function datHenGio(sauMs: number): void {
    window.clearTimeout(henGio)
    henGio = window.setTimeout(() => void lamMoi(), Math.max(HEN_GIO_TOI_THIEU_MS, sauMs))
  }

  function apDungKetQua(kq: KetQuaDangNhap, coGhiNho: boolean): void {
    accessToken.value = kq.accessToken
    nguoiDung.value = kq.nguoiDung
    ghiNho.value = coGhiNho
    lyDoKetThuc.value = null
    trangThai.value = 'da-dang-nhap'
    luuRefreshToken(kq.refreshToken, coGhiNho)
    datHenGio(Date.parse(kq.accessTokenHetHanLuc) - Date.now() - LAM_MOI_TRUOC_MS)
  }

  function xoaTrangThai(): void {
    window.clearTimeout(henGio)
    accessToken.value = null
    nguoiDung.value = null
    trangThai.value = 'chua-dang-nhap'
  }

  /** Khôi phục phiên khi mở ứng dụng/F5 – chạy đúng một lần. */
  function khoiTao(): Promise<void> {
    promiseKhoiTao ??= (async () => {
      if (!docRefreshToken()) {
        trangThai.value = 'chua-dang-nhap'
        return
      }
      trangThai.value = 'dang-khoi-tao'
      if (!(await lamMoi())) trangThai.value = 'chua-dang-nhap'
    })()
    return promiseKhoiTao
  }

  async function dangNhap(tenDangNhap: string, matKhau: string, coGhiNho: boolean): Promise<void> {
    const { data } = await apolloClient.mutate({
      mutation: DangNhapMutation,
      variables: { input: { tenDangNhap, matKhau } },
    })
    await apolloClient.clearStore() // không để lộ dữ liệu cache của phiên trước
    apDungKetQua(moPayload(data?.dangNhap), coGhiNho)
  }

  /**
   * Làm mới token: single-flight trong tab + khóa giữa các tab. Trong khóa ĐỌC LẠI refresh token
   * (tab khác có thể vừa xoay) – tránh gửi token cũ khiến backend thu hồi mọi phiên.
   */
  function lamMoi(): Promise<boolean> {
    dangLamMoi ??= voiKhoaLamMoi(async () => {
      const refreshToken = docRefreshToken()
      if (!refreshToken) {
        if (daDangNhap.value) ketThucPhien(true)
        return false
      }
      const coGhiNho = dangGhiNho()
      try {
        const { data } = await apolloClient.mutate({
          mutation: LamMoiTokenMutation,
          variables: { input: { refreshToken } },
        })
        apDungKetQua(moPayload(data?.lamMoiToken), coGhiNho)
        return true
      } catch (loi) {
        const ma = chuanHoaLoi(loi).ma
        // Chẩn đoán (dev): theo dõi lỗi làm mới không tái hiện được – docs/module-0/TIEN_DO.md mục Nợ kỹ thuật.
        if (import.meta.env.DEV) console.warn('[xacThuc] Làm mới token thất bại:', ma, loi)
        if (ma === MA_LOI_KET_NOI) {
          // Mất mạng: giữ refresh token để thử lại, không đá người dùng ra.
          if (daDangNhap.value) datHenGio(THU_LAI_KHI_MAT_MANG_MS)
          return false
        }
        ketThucPhien(daDangNhap.value)
        return false
      }
    }).finally(() => {
      dangLamMoi = null
    })
    return dangLamMoi
  }

  /** Refresh token bị từ chối: xóa phiên cục bộ (không gọi server – token đã vô hiệu). */
  function ketThucPhien(baoNguoiDung: boolean): void {
    lyDoKetThuc.value = 'het-han'
    xoaPhien()
    xoaTrangThai()
    void apolloClient.clearStore()
    if (baoNguoiDung) useThongBaoStore().canhBao(THONG_DIEP.phienHetHan)
  }

  async function doiMatKhau(matKhauCu: string, matKhauMoi: string): Promise<void> {
    const { data } = await apolloClient.mutate({
      mutation: DoiMatKhauMutation,
      variables: { input: { matKhauCu, matKhauMoi } },
    })
    apDungKetQua(moPayload(data?.doiMatKhau), ghiNho.value)
  }

  async function dangXuat({ goiServer = true, phatTin = true } = {}): Promise<void> {
    const refreshToken = docRefreshToken()
    const laGhiNho = ghiNho.value
    lyDoKetThuc.value = 'dang-xuat'
    if (goiServer && refreshToken) {
      await apolloClient
        .mutate({ mutation: DangXuatMutation, variables: { input: { refreshToken } } })
        .catch(() => undefined) // đăng xuất cục bộ vẫn phải thành công khi mất mạng
    }
    xoaPhien()
    xoaTrangThai()
    await apolloClient.clearStore()
    if (phatTin) phatSuKienPhien({ loai: 'dang-xuat', ghiNho: laGhiNho })
  }

  dangKyNguonAccessToken(() => accessToken.value)
  dangKyLamMoiToken(lamMoi)
  ngheSuKienPhien((suKien) => {
    if (suKien.loai === 'dang-xuat' && suKien.ghiNho && ghiNho.value && daDangNhap.value) {
      void dangXuat({ goiServer: false, phatTin: false })
    }
  })

  return {
    accessToken,
    nguoiDung,
    trangThai,
    lyDoKetThuc,
    daDangNhap,
    batBuocDoiMatKhau,
    khoiTao,
    dangNhap,
    lamMoi,
    doiMatKhau,
    dangXuat,
  }
})
