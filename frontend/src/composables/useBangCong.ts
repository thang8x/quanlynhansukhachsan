import { computed, ref, toValue, type MaybeRefOrGetter } from 'vue'
import { useApolloClient, useMutation, useQuery } from '@vue/apollo-composable'
import {
  BangCongThangQuery, ChotBangCongMutation, DoiSoatBangCongQuery, MoKhoaBangCongMutation, TongHopBangCongMutation,
  TrangThaiBangCongQuery, XacNhanBangCongBoPhanMutation, XuatBangCongThangQuery, XuatDoiSoatBangCongQuery,
} from '@/graphql/bangCong'
import { useTrangCursor } from '@/composables/useTrangCursor'
import { taiXuongTep } from '@/composables/useTepBaoMat'
import { chuanHoaLoi, moPayload } from '@/utils/loi'
import type { Ky } from '@/utils/kyDonTu'

/** Bảng công tháng – đợt 5D (module-5/04 §2.4, §6). Lỗi nghiệp vụ ném `LoiUngDung`. */

export const KICH_THUOC_TRANG_BANG_CONG = 50

const NAP_LAI = ['TrangThaiBangCong', 'BangCongThang', 'DoiSoatBangCong', 'TrangThaiKyDonTu', 'DashboardHangCho']

export function useTrangThaiBangCong(ky: MaybeRefOrGetter<Ky>) {
  const { result, loading, error, refetch } = useQuery(TrangThaiBangCongQuery, () => toValue(ky), { fetchPolicy: 'cache-and-network' })
  const trangThai = computed(() => result.value?.trangThaiBangCong ?? null)
  return { trangThai, loading, error, refetch }
}

export interface BoLocBangCong {
  boPhanId: number | null
  timKiem: string
  chiCoCanhBao: boolean
}

export function useBangCongThang(ky: MaybeRefOrGetter<Ky>, boLoc: MaybeRefOrGetter<BoLocBangCong>) {
  const pageInfo = computed(() => result.value?.bangCongThang?.pageInfo)
  const pager = useTrangCursor([() => toValue(ky), () => toValue(boLoc)], pageInfo)
  const { result, loading, error, refetch } = useQuery(BangCongThangQuery, () => {
    const b = toValue(boLoc)
    return {
      ...toValue(ky), boPhanId: b.boPhanId, timKiem: b.timKiem || null, chiCoCanhBao: b.chiCoCanhBao || null,
      first: KICH_THUOC_TRANG_BANG_CONG, after: pager.after.value,
    }
  }, { fetchPolicy: 'cache-and-network' })
  const danhSach = computed(() => result.value?.bangCongThang?.nodes ?? [])
  const tongSo = computed(() => result.value?.bangCongThang?.totalCount ?? 0)
  return { danhSach, tongSo, loading, error, refetch, ...pager }
}

export function useDoiSoatBangCong(ky: MaybeRefOrGetter<Ky>, boPhanId: MaybeRefOrGetter<number | null>,
  chiChan: MaybeRefOrGetter<boolean>, bat: MaybeRefOrGetter<boolean>) {
  const pageInfo = computed(() => result.value?.doiSoatBangCong?.dong?.pageInfo)
  const pager = useTrangCursor([() => toValue(ky), () => toValue(boPhanId), () => toValue(chiChan)], pageInfo)
  const { result, loading, error, refetch } = useQuery(DoiSoatBangCongQuery, () => ({
    ...toValue(ky), boPhanId: toValue(boPhanId), chiChan: toValue(chiChan) || null,
    first: KICH_THUOC_TRANG_BANG_CONG, after: pager.after.value,
  }), () => ({ enabled: toValue(bat), fetchPolicy: 'cache-and-network' as const }))
  const tongTheoMa = computed(() => result.value?.doiSoatBangCong?.tongTheoMa ?? [])
  const danhSach = computed(() => result.value?.doiSoatBangCong?.dong?.nodes ?? [])
  const tongSo = computed(() => result.value?.doiSoatBangCong?.dong?.totalCount ?? 0)
  return { tongTheoMa, danhSach, tongSo, loading, error, refetch, ...pager }
}

/** Xuất Excel bảng công / đối soát – link tải có hạn, gọi theo yêu cầu. */
export function useXuatBangCong() {
  const { client } = useApolloClient()
  const dangXuat = ref(false)
  async function xuat(loai: 'bang-cong' | 'doi-soat', ky: Ky, boPhanId: number | null): Promise<void> {
    dangXuat.value = true
    try {
      const variables = { ...ky, boPhanId }
      const tep = loai === 'bang-cong'
        ? (await client.query({ query: XuatBangCongThangQuery, variables, fetchPolicy: 'no-cache' })).data.xuatBangCongThang
        : (await client.query({ query: XuatDoiSoatBangCongQuery, variables, fetchPolicy: 'no-cache' })).data.xuatDoiSoatBangCong
      await taiXuongTep(tep.duongDanTai, tep.tenFile)
    } catch (e) {
      throw chuanHoaLoi(e)
    } finally {
      dangXuat.value = false
    }
  }
  return { dangXuat, xuat }
}

export function useThaoTacBangCong() {
  const opts = { refetchQueries: NAP_LAI }
  const tongHop = useMutation(TongHopBangCongMutation, opts)
  const xacNhan = useMutation(XacNhanBangCongBoPhanMutation, opts)
  const chot = useMutation(ChotBangCongMutation, opts)
  const moKhoa = useMutation(MoKhoaBangCongMutation, opts)
  const dangLuu = computed(() => [tongHop, xacNhan, chot, moKhoa].some((m) => m.loading.value))
  return {
    dangLuu,
    tongHopAsync: async (ky: Ky, boPhanId: number | null) =>
      moPayload((await tongHop.mutate({ input: { ...ky, boPhanId } }))?.data?.tongHopBangCong),
    xacNhanAsync: async (ky: Ky, boPhanId: number, ghiChu: string) =>
      moPayload((await xacNhan.mutate({ input: { ...ky, boPhanId, ghiChu: ghiChu.trim() || null } }))?.data?.xacNhanBangCongBoPhan),
    chotAsync: async (ky: Ky, lyDo: string, xacNhanCanhBao: boolean) =>
      moPayload((await chot.mutate({ input: { ...ky, lyDo: lyDo.trim() || null, xacNhanCanhBao } }))?.data?.chotBangCong),
    moKhoaAsync: async (ky: Ky, lyDo: string) =>
      moPayload((await moKhoa.mutate({ input: { ...ky, lyDo: lyDo.trim() } }))?.data?.moKhoaBangCong),
  }
}
