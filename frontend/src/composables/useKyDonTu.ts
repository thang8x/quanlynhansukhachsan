import { computed, ref, toValue, type MaybeRefOrGetter } from 'vue'
import { useApolloClient, useMutation, useQuery } from '@vue/apollo-composable'
import {
  ChotKyDonTuMutation, MoKhoaKyDonTuMutation, TongHopNghiVaOTThangQuery, TrangThaiKyDonTuQuery,
  XuatTongHopNghiVaOTThangQuery,
} from '@/graphql/kyDonTu'
import { useTrangCursor } from '@/composables/useTrangCursor'
import { taiXuongTep } from '@/composables/useTepBaoMat'
import { chuanHoaLoi, moPayload } from '@/utils/loi'
import type { Ky } from '@/utils/kyDonTu'

/** Kỳ đơn từ & tổng hợp tháng (đợt 4E – module-4/05 §3.8). Lỗi nghiệp vụ ném `LoiUngDung`. */

export const KICH_THUOC_TRANG_TONG_HOP = 50

const NAP_LAI = ['TrangThaiKyDonTu', 'TongHopNghiVaOTThang']

export function useTrangThaiKyDonTu(ky: MaybeRefOrGetter<Ky>) {
  const { result, loading, error, refetch } = useQuery(TrangThaiKyDonTuQuery, () => toValue(ky),
    { fetchPolicy: 'cache-and-network' })
  const trangThai = computed(() => result.value?.trangThaiKyDonTu ?? null)
  return { trangThai, loading, error, refetch }
}

export function useTongHopThang(ky: MaybeRefOrGetter<Ky>) {
  const boPhanId = ref<number | null>(null)
  const pageInfo = computed(() => result.value?.tongHopNghiVaOTThang?.pageInfo)
  const pager = useTrangCursor([boPhanId, () => toValue(ky)], pageInfo)
  const { result, loading, error, refetch } = useQuery(TongHopNghiVaOTThangQuery, () => ({
    ...toValue(ky), boPhanId: boPhanId.value, first: KICH_THUOC_TRANG_TONG_HOP, after: pager.after.value,
  }), { fetchPolicy: 'cache-and-network' })
  const danhSach = computed(() => result.value?.tongHopNghiVaOTThang?.nodes ?? [])
  const tongSo = computed(() => result.value?.tongHopNghiVaOTThang?.totalCount ?? 0)

  const { client } = useApolloClient()
  const dangXuat = ref(false)
  async function xuatExcel(): Promise<void> {
    dangXuat.value = true
    try {
      const { data } = await client.query({
        query: XuatTongHopNghiVaOTThangQuery, fetchPolicy: 'no-cache', variables: { ...toValue(ky), boPhanId: boPhanId.value },
      })
      await taiXuongTep(data.xuatTongHopNghiVaOTThang.duongDanTai, data.xuatTongHopNghiVaOTThang.tenFile)
    } catch (e) {
      throw chuanHoaLoi(e)
    } finally {
      dangXuat.value = false
    }
  }

  return { boPhanId, danhSach, tongSo, loading, error, refetch, dangXuat, xuatExcel, ...pager }
}

export function useThaoTacKyDonTu() {
  const opts = { refetchQueries: NAP_LAI }
  const chot = useMutation(ChotKyDonTuMutation, opts)
  const moKhoa = useMutation(MoKhoaKyDonTuMutation, opts)
  const dangLuu = computed(() => chot.loading.value || moKhoa.loading.value)
  return {
    dangLuu,
    chotAsync: async (ky: Ky) => moPayload((await chot.mutate({ input: ky }))?.data?.chotKyDonTu),
    moKhoaAsync: async (ky: Ky, lyDo: string) =>
      moPayload((await moKhoa.mutate({ input: { ...ky, lyDo: lyDo.trim() || null } }))?.data?.moKhoaKyDonTu),
  }
}
