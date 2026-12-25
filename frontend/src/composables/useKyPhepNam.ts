import { computed, ref, toValue, type MaybeRefOrGetter } from 'vue'
import { useApolloClient, useMutation, useQuery } from '@vue/apollo-composable'
import {
  CapNhatHanTonKyPhepMutation,
  ChotNamPhepMutation,
  ChotTonPhepMutation,
  DanhSachKyLuongMoQuery,
  DanhSachKyPhepNamQuery,
  MoLaiKyPhepMutation,
  XemTruocChotKyPhepQuery,
  XuatXemTruocChotKyPhepQuery,
} from '@/graphql/soDuNghi'
import type { BuocChotKyPhep, KyPhepNamFieldsFragment } from '@/graphql/generated/graphql'
import { useTrangCursor, useTuKhoaTre } from '@/composables/useTrangCursor'
import { taiXuongTep } from '@/composables/useTepBaoMat'
import { chuanHoaLoi, moPayload } from '@/utils/loi'

/** Kỳ phép năm (đợt 4B – module-4/05 §3.10, §3.12; v0.13). Lỗi nghiệp vụ ném `LoiUngDung`. */

export const KICH_THUOC_TRANG_CHOT = 50

const NAP_LAI = ['DanhSachKyPhepNam', 'XemTruocChotKyPhep', 'DanhSachSoDuNghi', 'SoButToanNghi', 'DashboardCanhBaoKyPhep']

export function useDanhSachKyPhepNam() {
  const { result, loading, error, refetch } = useQuery(DanhSachKyPhepNamQuery, null, { fetchPolicy: 'cache-and-network' })
  const danhSach = computed<KyPhepNamFieldsFragment[]>(() => result.value?.danhSachKyPhepNam ?? [])
  return { danhSach, loading, error, refetch }
}

/** Kỳ lương đang mở – nơi nhận quy đổi tiền phép tồn khi chốt tồn. */
export function useKyLuongMo(batDau: MaybeRefOrGetter<boolean> = true) {
  const { result, loading, error } = useQuery(DanhSachKyLuongMoQuery, null,
    () => ({ enabled: toValue(batDau), fetchPolicy: 'cache-and-network' as const }))
  const danhSach = computed(() => result.value?.danhSachKyLuongMo ?? [])
  return { danhSach, loading, error }
}

/** Bảng xem trước chốt năm / chốt tồn (phân trang) + tổng cộng + xuất Excel. */
export function useXemTruocChot(nam: MaybeRefOrGetter<number>, buoc: MaybeRefOrGetter<BuocChotKyPhep>) {
  const { tuKhoa, daAp } = useTuKhoaTre()
  const boPhanId = ref<number | null>(null)
  const chiGiaHanRieng = ref(false)
  const pageInfo = computed(() => result.value?.xemTruocChotKyPhep?.dong?.pageInfo)
  const pager = useTrangCursor([daAp, boPhanId, chiGiaHanRieng, () => toValue(nam), () => toValue(buoc)], pageInfo)
  const { result, loading, error, refetch } = useQuery(
    XemTruocChotKyPhepQuery,
    () => ({
      nam: toValue(nam), buoc: toValue(buoc), boPhanId: boPhanId.value, timKiem: daAp.value || null,
      chiGiaHanRieng: chiGiaHanRieng.value || null, first: KICH_THUOC_TRANG_CHOT, after: pager.after.value,
    }),
    () => ({ enabled: toValue(nam) > 0, fetchPolicy: 'cache-and-network' as const }),
  )
  const tongCong = computed(() => result.value?.xemTruocChotKyPhep?.tongCong ?? null)
  const danhSach = computed(() => result.value?.xemTruocChotKyPhep?.dong?.nodes ?? [])
  const tongSo = computed(() => result.value?.xemTruocChotKyPhep?.dong?.totalCount ?? 0)

  const { client } = useApolloClient()
  const dangXuat = ref(false)
  async function xuatExcel(): Promise<void> {
    dangXuat.value = true
    try {
      const { data } = await client.query({
        query: XuatXemTruocChotKyPhepQuery, fetchPolicy: 'no-cache', variables: { nam: toValue(nam), buoc: toValue(buoc) },
      })
      await taiXuongTep(data.xuatXemTruocChotKyPhep.duongDanTai, data.xuatXemTruocChotKyPhep.tenFile)
    } catch (e) {
      throw chuanHoaLoi(e)
    } finally {
      dangXuat.value = false
    }
  }

  return {
    tuKhoa, boPhanId, chiGiaHanRieng, tongCong, danhSach, tongSo, loading, error, refetch, dangXuat, xuatExcel, ...pager,
  }
}

/** Chốt năm, chốt tồn, mở lại, sửa hạn tồn. */
export function useGhiKyPhep() {
  const opt = { refetchQueries: NAP_LAI }
  const chotNam = useMutation(ChotNamPhepMutation, opt)
  const chotTon = useMutation(ChotTonPhepMutation, opt)
  const moLai = useMutation(MoLaiKyPhepMutation, opt)
  const hanTon = useMutation(CapNhatHanTonKyPhepMutation, opt)
  const dangLuu = computed(() => [chotNam, chotTon, moLai, hanTon].some((m) => m.loading.value))
  return {
    dangLuu,
    chotNamAsync: async (nam: number, rowVersion: string) =>
      moPayload((await chotNam.mutate({ input: { nam, rowVersion } }))?.data?.chotNamPhep),
    chotTonAsync: async (nam: number, rowVersion: string, kyLuongId: number) =>
      moPayload((await chotTon.mutate({ input: { nam, rowVersion, kyLuongId } }))?.data?.chotTonPhep),
    moLaiAsync: async (nam: number, rowVersion: string, lyDo: string) =>
      moPayload((await moLai.mutate({ input: { nam, rowVersion, lyDo } }))?.data?.moLaiKyPhep),
    capNhatHanTonAsync: async (nam: number, rowVersion: string, hanTonMoi: string) =>
      moPayload((await hanTon.mutate({ input: { nam, rowVersion, hanTon: hanTonMoi } }))?.data?.capNhatHanTonKyPhep),
  }
}
