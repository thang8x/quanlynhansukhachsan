import { computed, ref, toValue, type MaybeRefOrGetter } from 'vue'
import { useApolloClient, useMutation, useQuery } from '@vue/apollo-composable'
import {
  CapNhatHopDongMutation,
  ChiTietHopDongQuery,
  DanhSachHopDongQuery,
  GoiYHopDongQuery,
  HopDongCuaNhanVienQuery,
  HopDongCuaToiQuery,
  TaoHopDongLaoDongMutation,
  XoaHopDongMutation,
  XuatDanhSachHopDongQuery,
} from '@/graphql/hopDong'
import {
  DuyetHopDongMutation, HuyHopDongMutation, ThuHoiHopDongMutation, TraLaiHopDongMutation, TrinhDuyetHopDongMutation,
} from '@/graphql/quyTrinhHopDong'
import type {
  CapNhatHopDongInput,
  LoaiHopDong,
  NhomLaoDong,
  TaoHopDongLaoDongInput,
  TrangThaiHopDong,
} from '@/graphql/generated/graphql'
import { useTrangCursor, useTuKhoaTre } from '@/composables/useTrangCursor'
import { locTheoTab, soTheoTab, type TabHopDong } from '@/utils/hopDong'
import { taiXuongTep } from '@/composables/useTepBaoMat'
import { chuanHoaLoi, moPayload } from '@/utils/loi'

export const KICH_THUOC_TRANG_HOP_DONG = 25
/** Mặc định của tham số HD_CANH_BAO_HET_HAN_NGAY – ngưỡng ban đầu của tab "Sắp hết hạn"; số đếm lấy từ backend. */
export const SO_NGAY_CANH_BAO_HET_HAN = 30
/** Ngưỡng chọn được trên tab "Sắp hết hạn" (05 §3.1 v0.11). */
export const DS_NGUONG_HET_HAN = [30, 60, 90] as const

/** Tải lại sau khi ghi hợp đồng (danh sách, chi tiết, tab hồ sơ NV, HĐ của tôi, hàng chờ duyệt Dashboard). */
const NAP_LAI = ['DanhSachHopDong', 'ChiTietHopDong', 'HopDongCuaNhanVien', 'HopDongCuaToi', 'DashboardHangCho', 'ChiTietNhanVien']

/** Danh sách HĐ (F3B.1 – 05 §3.1): tab trạng thái, từ khóa, loại, bộ phận; số đếm theo tab. */
export function useDanhSachHopDong() {
  const { tuKhoa, daAp } = useTuKhoaTre()
  const loai = ref<LoaiHopDong | null>(null)
  const boPhanId = ref<number | null>(null)
  const nhomLaoDong = ref<NhomLaoDong | null>(null)
  const tab = ref<TabHopDong>('tat-ca')
  const soNgayCanhBao = ref<number>(SO_NGAY_CANH_BAO_HET_HAN)

  const pageInfo = computed(() => result.value?.danhSachHopDong?.pageInfo)
  const pager = useTrangCursor([daAp, loai, boPhanId, nhomLaoDong, tab, soNgayCanhBao], pageInfo)

  const boLoc = computed(() => ({
    timKiem: daAp.value || null,
    loai: loai.value ? [loai.value] : null,
    boPhanId: boPhanId.value,
    nhomLaoDong: nhomLaoDong.value,
    ...locTheoTab(tab.value, soNgayCanhBao.value),
  }))
  const bien = computed(() => ({
    ...boLoc.value,
    first: KICH_THUOC_TRANG_HOP_DONG,
    after: pager.after.value,
  }))
  const { result, loading, error, refetch } = useQuery(DanhSachHopDongQuery, bien, { fetchPolicy: 'cache-and-network' })
  const danhSach = computed(() => result.value?.danhSachHopDong?.nodes ?? [])
  const tongSo = computed(() => result.value?.danhSachHopDong?.totalCount ?? 0)
  const dem = computed(() => {
    const d = result.value?.demHopDongTheoTrangThai
    const theoTrangThai: Partial<Record<TrangThaiHopDong, number>> = {}
    for (const x of d?.theoTrangThai ?? []) theoTrangThai[x.trangThai] = x.soLuong
    return { theoTrangThai, sapHetHan: d?.sapHetHan ?? 0 }
  })
  const soTab = (t: TabHopDong) => soTheoTab(t, dem.value.theoTrangThai, dem.value.sapHetHan)

  const { client } = useApolloClient()
  const dangXuat = ref(false)
  /** Xuất Excel đúng bộ lọc + tab đang áp (3E) – ném `LoiUngDung`. */
  async function xuatExcel(): Promise<void> {
    dangXuat.value = true
    try {
      const { data } = await client.query({ query: XuatDanhSachHopDongQuery, fetchPolicy: 'no-cache', variables: boLoc.value })
      await taiXuongTep(data.xuatDanhSachHopDong.duongDanTai, data.xuatDanhSachHopDong.tenFile)
    } catch (e) {
      throw chuanHoaLoi(e)
    } finally {
      dangXuat.value = false
    }
  }

  return {
    tuKhoa, loai, boPhanId, nhomLaoDong, tab, soNgayCanhBao, danhSach, tongSo, soTab, loading, error, refetch,
    dangXuat, xuatExcel, ...pager,
  }
}
export type DanhSachHopDong = ReturnType<typeof useDanhSachHopDong>

/** Chi tiết HĐ; id ≤ 0 ⇒ không truy vấn (drawer chưa chọn dòng). */
export function useChiTietHopDong(id: MaybeRefOrGetter<number>) {
  const { result, loading, error, refetch } = useQuery(
    ChiTietHopDongQuery,
    () => ({ id: toValue(id) }),
    () => ({ enabled: toValue(id) > 0, fetchPolicy: 'cache-and-network' as const }),
  )
  const hopDong = computed(() => result.value?.chiTietHopDong ?? null)
  return { hopDong, loading, error, refetch }
}

/** Tab "Hợp đồng" trong hồ sơ NV (FR-HD-17). */
export function useHopDongCuaNhanVien(nhanVienId: MaybeRefOrGetter<number>, batDau: MaybeRefOrGetter<boolean> = true) {
  const { result, loading, error } = useQuery(
    HopDongCuaNhanVienQuery,
    () => ({ nhanVienId: toValue(nhanVienId) }),
    () => ({ enabled: toValue(batDau) && toValue(nhanVienId) > 0, fetchPolicy: 'cache-and-network' as const }),
  )
  const danhSach = computed(() => result.value?.hopDongCuaNhanVien ?? [])
  return { danhSach, loading, error }
}

/** "Hợp đồng của tôi" (FR-CN-01) – backend đã bỏ nháp / chờ duyệt / đã hủy. */
export function useHopDongCuaToi() {
  const { result, loading, error } = useQuery(HopDongCuaToiQuery, {}, { fetchPolicy: 'cache-and-network' })
  const danhSach = computed(() => result.value?.hopDongCuaToi ?? [])
  return { danhSach, loading, error }
}

/** Gợi ý loại / ngày / lương khi lập HĐ cho NV (FR-HD-13, 14). */
export function useGoiYHopDong(nhanVienId: MaybeRefOrGetter<number | null>, hopDongTruocId: MaybeRefOrGetter<number | null>) {
  const { result, loading, error } = useQuery(
    GoiYHopDongQuery,
    () => ({ nhanVienId: toValue(nhanVienId) ?? 0, hopDongTruocId: toValue(hopDongTruocId) }),
    () => ({ enabled: (toValue(nhanVienId) ?? 0) > 0, fetchPolicy: 'network-only' as const }),
  )
  const goiY = computed(() => result.value?.goiYHopDong ?? null)
  return { goiY, loading, error }
}

/** Ghi HĐ + quy trình duyệt – mọi hàm ném `LoiUngDung` (đã dịch theo mã thông báo) khi backend trả lỗi. */
export function useGhiHopDong() {
  const opt = { refetchQueries: NAP_LAI }
  const tao = useMutation(TaoHopDongLaoDongMutation, opt)
  const capNhat = useMutation(CapNhatHopDongMutation, opt)
  const xoa = useMutation(XoaHopDongMutation, opt)
  const trinh = useMutation(TrinhDuyetHopDongMutation, opt)
  const duyet = useMutation(DuyetHopDongMutation, opt)
  const traLai = useMutation(TraLaiHopDongMutation, opt)
  const thuHoi = useMutation(ThuHoiHopDongMutation, opt)
  const huy = useMutation(HuyHopDongMutation, opt)
  const dangLuu = computed(() => [tao, capNhat, xoa, trinh, duyet, traLai, thuHoi, huy].some((m) => m.loading.value))
  return {
    dangLuu,
    taoAsync: async (input: TaoHopDongLaoDongInput) => moPayload((await tao.mutate({ input }))?.data?.taoHopDongLaoDong),
    capNhatAsync: async (input: CapNhatHopDongInput) => moPayload((await capNhat.mutate({ input }))?.data?.capNhatHopDong),
    xoaAsync: async (id: number, rowVersion: string) =>
      moPayload((await xoa.mutate({ input: { id, rowVersion } }))?.data?.xoaHopDong),
    trinhDuyetAsync: async (id: number, rowVersion: string) =>
      moPayload((await trinh.mutate({ input: { id, rowVersion } }))?.data?.trinhDuyetHopDong),
    duyetAsync: async (id: number, rowVersion: string, yKien: string | null) =>
      moPayload((await duyet.mutate({ input: { id, rowVersion, yKien } }))?.data?.duyetHopDong),
    traLaiAsync: async (id: number, rowVersion: string, lyDo: string) =>
      moPayload((await traLai.mutate({ input: { id, rowVersion, lyDo } }))?.data?.traLaiHopDong),
    thuHoiAsync: async (id: number, rowVersion: string, lyDo: string) =>
      moPayload((await thuHoi.mutate({ input: { id, rowVersion, lyDo } }))?.data?.thuHoiHopDong),
    huyAsync: async (id: number, rowVersion: string, lyDo: string) =>
      moPayload((await huy.mutate({ input: { id, rowVersion, lyDo } }))?.data?.huyHopDong),
  }
}
