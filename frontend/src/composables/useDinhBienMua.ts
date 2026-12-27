import { computed, toValue, type MaybeRefOrGetter } from 'vue'
import { useApolloClient, useMutation, useQuery } from '@vue/apollo-composable'
import {
  ApDungDeXuatDinhBienMutation,
  BaoCaoHieuChinhDinhMucQuery,
  CapNhatMuaKinhDoanhMutation,
  DanhSachMuaKinhDoanhQuery,
  DeXuatDinhBienQuery,
  DinhMucNangSuatQuery,
  ImportKeHoachCongSuatMutation,
  KeHoachCongSuatQuery,
  LuuDinhMucNangSuatMutation,
  LuuKeHoachCongSuatMutation,
  NgungMuaKinhDoanhMutation,
  TaoMuaKinhDoanhMutation,
  TepMauKeHoachCongSuatQuery,
} from '@/graphql/dinhBienMua'
import type {
  CapNhatMuaKinhDoanhInput,
  DongApDungInput,
  DongKeHoachInput,
  LuuDinhMucNangSuatInput,
  TaoMuaKinhDoanhInput,
} from '@/graphql/generated/graphql'
import { taiXuongTep } from '@/composables/useTepBaoMat'
import { moPayload } from '@/utils/loi'

/** Định biên theo mùa / tự động – đợt 5F.1 (API-DB-01..10). Lỗi nghiệp vụ ném `LoiUngDung`. */

export function useMuaKinhDoanh(baoGomNgung: MaybeRefOrGetter<boolean> = false) {
  const { result, loading, error } = useQuery(DanhSachMuaKinhDoanhQuery,
    () => ({ baoGomNgung: toValue(baoGomNgung) }), { fetchPolicy: 'cache-and-network' })
  const danhSach = computed(() => result.value?.danhSachMuaKinhDoanh ?? [])
  return { danhSach, loading, error }
}

export function useKeHoachCongSuat(tuNgay: MaybeRefOrGetter<string>, denNgay: MaybeRefOrGetter<string>) {
  const { result, loading, error } = useQuery(KeHoachCongSuatQuery,
    () => ({ tuNgay: toValue(tuNgay), denNgay: toValue(denNgay) }), { fetchPolicy: 'cache-and-network' })
  const danhSach = computed(() => result.value?.keHoachCongSuat ?? [])
  return { danhSach, loading, error }
}

export function useDinhMucNangSuat(boPhanId: MaybeRefOrGetter<number | null>) {
  const { result, loading, error } = useQuery(DinhMucNangSuatQuery,
    () => ({ boPhanId: toValue(boPhanId) ?? 0 }), () => ({ enabled: toValue(boPhanId) !== null, fetchPolicy: 'cache-and-network' }))
  const dinhMuc = computed(() => result.value?.dinhMucNangSuat ?? null)
  return { dinhMuc, loading, error }
}

/** Chỉ chạy khi `bat` = true (người dùng bấm "Tính đề xuất") – truy vấn nặng trên cả năm. */
export function useDeXuatDinhBien(boPhanId: MaybeRefOrGetter<number | null>, muaKinhDoanhId: MaybeRefOrGetter<number | null>,
  nam: MaybeRefOrGetter<number>, bat: MaybeRefOrGetter<boolean>) {
  const { result, loading, error, refetch } = useQuery(DeXuatDinhBienQuery,
    () => ({ boPhanId: toValue(boPhanId) ?? 0, muaKinhDoanhId: toValue(muaKinhDoanhId), nam: toValue(nam) }),
    () => ({ enabled: toValue(bat) && toValue(boPhanId) !== null, fetchPolicy: 'network-only' }))
  const deXuat = computed(() => result.value?.deXuatDinhBien ?? null)
  return { deXuat, loading, error, refetch }
}

export function useBaoCaoHieuChinh(boPhanId: MaybeRefOrGetter<number | null>, bat: MaybeRefOrGetter<boolean> = true) {
  const { result, loading, error } = useQuery(BaoCaoHieuChinhDinhMucQuery,
    () => ({ boPhanId: toValue(boPhanId) ?? 0 }),
    () => ({ enabled: toValue(bat) && toValue(boPhanId) !== null, fetchPolicy: 'cache-and-network' }))
  const baoCao = computed(() => result.value?.baoCaoHieuChinhDinhMuc ?? null)
  return { baoCao, loading, error }
}

/** Tải tệp mẫu import kế hoạch (link có hạn – gọi theo yêu cầu). */
export function useTaiMauKeHoach() {
  const { client } = useApolloClient()
  return async () => {
    const tep = (await client.query({ query: TepMauKeHoachCongSuatQuery, fetchPolicy: 'network-only' })).data.tepMauKeHoachCongSuat
    await taiXuongTep(tep.duongDanTai, tep.tenFile)
  }
}

const NAP_MUA = { refetchQueries: ['DanhSachMuaKinhDoanh'] }
const NAP_KH = { refetchQueries: ['KeHoachCongSuat'] }

export function useGhiDinhBienMua() {
  const tao = useMutation(TaoMuaKinhDoanhMutation, NAP_MUA)
  const sua = useMutation(CapNhatMuaKinhDoanhMutation, NAP_MUA)
  const ngung = useMutation(NgungMuaKinhDoanhMutation, NAP_MUA)
  const luuKh = useMutation(LuuKeHoachCongSuatMutation, NAP_KH)
  const imp = useMutation(ImportKeHoachCongSuatMutation, NAP_KH)
  const dinhMuc = useMutation(LuuDinhMucNangSuatMutation, { refetchQueries: ['DinhMucNangSuat', 'BaoCaoHieuChinhDinhMuc'] })
  const apDung = useMutation(ApDungDeXuatDinhBienMutation, { refetchQueries: ['DanhSachDinhBien', 'DeXuatDinhBien'] })
  const dangLuu = computed(() => [tao, sua, ngung, luuKh, imp, dinhMuc, apDung].some((m) => m.loading.value))

  return {
    dangLuu,
    taoMuaAsync: async (input: TaoMuaKinhDoanhInput) => moPayload((await tao.mutate({ input }))?.data?.taoMuaKinhDoanh),
    capNhatMuaAsync: async (input: CapNhatMuaKinhDoanhInput) =>
      moPayload((await sua.mutate({ input }))?.data?.capNhatMuaKinhDoanh),
    ngungMuaAsync: async (id: number, rowVersion: string, moLai: boolean) =>
      moPayload((await ngung.mutate({ input: { id, rowVersion, moLai } }))?.data?.ngungMuaKinhDoanh),
    luuKeHoachAsync: async (dong: DongKeHoachInput[]) =>
      moPayload((await luuKh.mutate({ input: { dong } }))?.data?.luuKeHoachCongSuat),
    importKeHoachAsync: async (tep: File) => moPayload((await imp.mutate({ input: { tep } }))?.data?.importKeHoachCongSuat),
    luuDinhMucAsync: async (input: LuuDinhMucNangSuatInput) =>
      moPayload((await dinhMuc.mutate({ input }))?.data?.luuDinhMucNangSuat),
    apDungDeXuatAsync: async (boPhanId: number, muaKinhDoanhId: number | null, dong: DongApDungInput[]) =>
      moPayload((await apDung.mutate({ input: { boPhanId, muaKinhDoanhId, dong } }))?.data?.apDungDeXuatDinhBien),
  }
}
