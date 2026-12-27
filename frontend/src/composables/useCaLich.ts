import { computed, toValue, type MaybeRefOrGetter } from 'vue'
import { useMutation, useQuery } from '@vue/apollo-composable'
import {
  CapNhatCaMutation,
  CapNhatKipMutation,
  CapNhatMauXoayVongMutation,
  DanhSachCaQuery,
  DanhSachDinhBienQuery,
  DanhSachKipQuery,
  DanhSachMauXoayVongQuery,
  GanKipNhanVienMutation,
  LuuDinhBienMutation,
  NgungCaMutation,
  NhanVienXoayCaQuery,
  TaoCaMutation,
  TaoKipMutation,
  TaoMauXoayVongMutation,
} from '@/graphql/caLich'
import type {
  CaFieldsFragment,
  CapNhatCaInput,
  CapNhatKipInput,
  CapNhatMauXoayVongInput,
  DongDinhBienInput,
  KipFieldsFragment,
  MauXoayVongFieldsFragment,
  TaoCaInput,
  TaoKipInput,
  TaoMauXoayVongInput,
} from '@/graphql/generated/graphql'
import { useQuyen } from '@/composables/useQuyen'
import { useCayBoPhan } from '@/composables/useToChuc'
import { useXacThucStore } from '@/stores/useXacThucStore'
import type { LuaChon } from '@/types/ui'
import { moPayload } from '@/utils/loi'

/** Danh mục ca – đợt 5A (module-5/04 §2.1, §3): đọc danh sách + mọi thao tác ghi; lỗi nghiệp vụ ném `LoiUngDung`. */

/**
 * `canBoPhan`: chỉ gọi khi đã có bộ phận – tránh gửi trước một request `boPhanId = null` (= tất cả) rồi bị Apollo hủy
 * ngay khi bộ phận mặc định được chọn (backend nhận TaskCanceledException).
 */
export function useDanhSachCa(boPhanId: MaybeRefOrGetter<number | null> = null, baoGomNgung: MaybeRefOrGetter<boolean> = true,
  canBoPhan = false) {
  const { result, loading, error, refetch } = useQuery(DanhSachCaQuery,
    () => ({ boPhanId: toValue(boPhanId), baoGomNgung: toValue(baoGomNgung) }),
    () => ({ enabled: !canBoPhan || toValue(boPhanId) !== null, fetchPolicy: 'cache-and-network' as const }))
  const danhSach = computed<CaFieldsFragment[]>(() => result.value?.danhSachCa ?? [])
  return { danhSach, loading, error, refetch }
}

export function useMauXoayVong(boPhanId: MaybeRefOrGetter<number | null> = null) {
  const { result, loading, error, refetch } = useQuery(DanhSachMauXoayVongQuery,
    () => ({ boPhanId: toValue(boPhanId) }), { fetchPolicy: 'cache-and-network' })
  const danhSach = computed<MauXoayVongFieldsFragment[]>(() => result.value?.danhSachMauXoayVong ?? [])
  return { danhSach, loading, error, refetch }
}

/** `canBoPhan`: xem `useDanhSachCa`. */
export function useKip(boPhanId: MaybeRefOrGetter<number | null> = null, canBoPhan = false) {
  const { result, loading, error, refetch } = useQuery(DanhSachKipQuery,
    () => ({ boPhanId: toValue(boPhanId) }),
    () => ({ enabled: !canBoPhan || toValue(boPhanId) !== null, fetchPolicy: 'cache-and-network' as const }))
  const danhSach = computed<KipFieldsFragment[]>(() => result.value?.danhSachKip ?? [])
  return { danhSach, loading, error, refetch }
}

export function useDinhBien(boPhanId: MaybeRefOrGetter<number | null>, muaKinhDoanhId: MaybeRefOrGetter<number | null> = null) {
  const { result, loading, error, refetch } = useQuery(DanhSachDinhBienQuery,
    () => ({ boPhanId: toValue(boPhanId) ?? 0, muaKinhDoanhId: toValue(muaKinhDoanhId) }),
    () => ({ enabled: toValue(boPhanId) !== null, fetchPolicy: 'cache-and-network' }))
  const danhSach = computed(() => result.value?.danhSachDinhBien ?? [])
  return { danhSach, loading, error, refetch }
}

/** NV xoay ca đang làm của bộ phận – chọn thành viên kíp. */
export function useNhanVienXoayCa(boPhanId: MaybeRefOrGetter<number | null>) {
  const { result, loading } = useQuery(NhanVienXoayCaQuery,
    () => ({ boPhanId: toValue(boPhanId) ?? 0 }), () => ({ enabled: toValue(boPhanId) !== null }))
  const danhSach = computed(() => result.value?.danhSachNhanVien?.nodes ?? [])
  return { danhSach, loading }
}

const NAP_CA = { refetchQueries: ['DanhSachCa'] }
const NAP_MAU = { refetchQueries: ['DanhSachMauXoayVong', 'DanhSachCa'] }
const NAP_KIP = { refetchQueries: ['DanhSachKip', 'DanhSachMauXoayVong'] }

/** Mọi thao tác ghi của màn Ca & mẫu xoay vòng. */
export function useGhiCaLich() {
  const taoCa = useMutation(TaoCaMutation, NAP_CA)
  const suaCa = useMutation(CapNhatCaMutation, NAP_CA)
  const ngungCa = useMutation(NgungCaMutation, NAP_CA)
  const taoMau = useMutation(TaoMauXoayVongMutation, NAP_MAU)
  const suaMau = useMutation(CapNhatMauXoayVongMutation, NAP_MAU)
  const taoKip = useMutation(TaoKipMutation, NAP_KIP)
  const suaKip = useMutation(CapNhatKipMutation, NAP_KIP)
  const ganKip = useMutation(GanKipNhanVienMutation, NAP_KIP)
  const dinhBien = useMutation(LuuDinhBienMutation, { refetchQueries: ['DanhSachDinhBien', 'DanhSachCa'] })

  const tatCa = [taoCa, suaCa, ngungCa, taoMau, suaMau, taoKip, suaKip, ganKip, dinhBien]
  const dangLuu = computed(() => tatCa.some((m) => m.loading.value))

  return {
    dangLuu,
    taoCaAsync: async (input: TaoCaInput) => moPayload((await taoCa.mutate({ input }))?.data?.taoCa),
    capNhatCaAsync: async (input: CapNhatCaInput) => moPayload((await suaCa.mutate({ input }))?.data?.capNhatCa),
    ngungCaAsync: async (id: number, rowVersion: string, dangHoatDong: boolean) =>
      moPayload((await ngungCa.mutate({ input: { id, rowVersion, dangHoatDong } }))?.data?.ngungCa),
    taoMauAsync: async (input: TaoMauXoayVongInput) =>
      moPayload((await taoMau.mutate({ input }))?.data?.taoMauXoayVong),
    capNhatMauAsync: async (input: CapNhatMauXoayVongInput) =>
      moPayload((await suaMau.mutate({ input }))?.data?.capNhatMauXoayVong),
    taoKipAsync: async (input: TaoKipInput) => moPayload((await taoKip.mutate({ input }))?.data?.taoKip),
    capNhatKipAsync: async (input: CapNhatKipInput) => moPayload((await suaKip.mutate({ input }))?.data?.capNhatKip),
    ganKipNhanVienAsync: async (kipId: number, nhanVienIds: number[]) =>
      moPayload((await ganKip.mutate({ input: { kipId, nhanVienIds } }))?.data?.ganKipNhanVien),
    luuDinhBienAsync: async (boPhanId: number, dong: DongDinhBienInput[], muaKinhDoanhId: number | null = null) =>
      moPayload((await dinhBien.mutate({ input: { boPhanId, dong, muaKinhDoanhId } }))?.data?.luuDinhBien),
  }
}

/**
 * Bộ phận được chọn khi thêm / sửa danh mục ca: phạm vi toàn KS ⇒ mọi bộ phận; phạm vi bộ phận ⇒ chỉ bộ phận
 * của người dùng (khớp theo tên trên hồ sơ – BE vẫn kiểm phạm vi thật). `macDinh` = bộ phận gợi ý cho form mới.
 */
export function useBoPhanCaLich(maQuyen = 'CA.QUAN_LY') {
  const { danhSach } = useCayBoPhan()
  const xacThuc = useXacThucStore()
  const { phamVi } = useQuyen()
  const toanKs = computed(() => phamVi(maQuyen) === 'TOAN_KHACH_SAN')
  const luaChon = computed<LuaChon<number>[]>(() => danhSach.value
    .filter((b) => toanKs.value || b.ten === xacThuc.nguoiDung?.tenBoPhan)
    .map((b) => ({ value: b.id, label: b.ten, moTa: b.ma })))
  const macDinh = computed<number | null>(() => (toanKs.value ? null : luaChon.value[0]?.value ?? null))
  return { luaChon, macDinh, toanKs }
}
