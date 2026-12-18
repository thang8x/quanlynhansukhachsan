import { computed, toValue, type MaybeRefOrGetter } from 'vue'
import { useMutation, useQuery } from '@vue/apollo-composable'
import {
  CapNhatQuyenVaiTroMutation,
  CapNhatVaiTroMutation,
  DanhSachVaiTroQuery,
  MaTranQuyenQuery,
  TaoVaiTroMutation,
  XoaVaiTroMutation,
} from '@/graphql/vaiTro'
import type {
  CapNhatVaiTroInput,
  QuyenVaiTroInput,
  TaoVaiTroInput,
  VaiTroFieldsFragment,
} from '@/graphql/generated/graphql'
import type { LuaChon } from '@/types/ui'
import { moPayload } from '@/utils/loi'

/** Danh sách vai trò (dùng cho màn phân quyền, bộ lọc & gán vai trò tài khoản). */
export function useDanhSachVaiTro() {
  const { result, loading, error, refetch } = useQuery(DanhSachVaiTroQuery)
  const danhSach = computed<VaiTroFieldsFragment[]>(() => result.value?.danhSachVaiTro ?? [])
  const luaChon = computed<LuaChon<number>[]>(() =>
    danhSach.value.map((v) => ({ value: v.id, label: v.tenHienThi, moTa: v.ma })),
  )
  return { danhSach, luaChon, loading, error, refetch }
}

/** Ma trận quyền của một vai trò (`VAI_TRO.QUAN_LY`). */
export function useMaTranQuyen(vaiTroId: MaybeRefOrGetter<number | null>) {
  const { result, loading, error } = useQuery(
    MaTranQuyenQuery,
    () => ({ vaiTroId: toValue(vaiTroId) ?? 0 }),
    () => ({ enabled: toValue(vaiTroId) !== null, fetchPolicy: 'network-only' }),
  )
  const dong = computed(() => result.value?.maTranQuyen ?? [])
  return { dong, loading, error }
}

/** Ghi vai trò & quyền – ném `LoiUngDung`. */
export function useGhiVaiTro() {
  const napLai = { refetchQueries: ['DanhSachVaiTro'] }
  const tao = useMutation(TaoVaiTroMutation, napLai)
  const capNhat = useMutation(CapNhatVaiTroMutation)
  const xoa = useMutation(XoaVaiTroMutation, napLai)
  const quyen = useMutation(CapNhatQuyenVaiTroMutation, { refetchQueries: ['MaTranQuyen'] })
  const dangLuu = computed(() => [tao, capNhat, xoa, quyen].some((m) => m.loading.value))
  return {
    dangLuu,
    taoAsync: async (input: TaoVaiTroInput) => moPayload((await tao.mutate({ input }))?.data?.taoVaiTro),
    capNhatAsync: async (input: CapNhatVaiTroInput) =>
      moPayload((await capNhat.mutate({ input }))?.data?.capNhatVaiTro),
    xoaAsync: async (id: number) => moPayload((await xoa.mutate({ input: { id } }))?.data?.xoaVaiTro),
    capNhatQuyenAsync: async (vaiTroId: number, ds: QuyenVaiTroInput[]) =>
      moPayload((await quyen.mutate({ input: { vaiTroId, quyen: ds } }))?.data?.capNhatQuyenVaiTro),
  }
}
