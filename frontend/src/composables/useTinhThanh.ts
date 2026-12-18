import { computed, toValue, type MaybeRefOrGetter } from 'vue'
import { useMutation, useQuery } from '@vue/apollo-composable'
import { CapNhatTinhThanhMutation, DanhSachTinhThanhQuery } from '@/graphql/danhMuc'
import type { CapNhatTinhThanhInput, LoaiDonViHanhChinh, TinhThanhFieldsFragment } from '@/graphql/generated/graphql'
import type { LuaChon } from '@/types/ui'
import { moPayload } from '@/utils/loi'

export const NHAN_LOAI_DON_VI: Readonly<Record<LoaiDonViHanhChinh, string>> = {
  TINH: 'Tỉnh',
  THANH_PHO: 'Thành phố',
}

/**
 * Danh sách tỉnh thành (cache Apollo dùng chung cho mọi form).
 * `baoGomDaSapNhap = true`: kèm 29 tên cũ đã sáp nhập (nơi sinh / quê quán – PRD §11.2 #12).
 */
export function useTinhThanh(baoGomDaSapNhap: MaybeRefOrGetter<boolean> = false) {
  const { result, loading, error, refetch } = useQuery(DanhSachTinhThanhQuery, () => ({
    baoGomDaSapNhap: toValue(baoGomDaSapNhap),
  }))
  const danhSach = computed<TinhThanhFieldsFragment[]>(() => result.value?.danhSachTinhThanh ?? [])

  /** Lựa chọn cho `WinComboBox`; tên cũ ghi chú đơn vị đã sáp nhập vào. */
  const luaChon = computed<LuaChon<number>[]>(() =>
    danhSach.value.map((t) => ({
      value: t.id,
      label: t.ten,
      moTa: t.conHieuLuc ? undefined : `Nay thuộc ${t.sapNhapVao?.ten ?? '—'}`,
    })),
  )

  return { danhSach, luaChon, loading, error, refetch }
}

export function useLuuTinhThanh() {
  const { mutate, loading } = useMutation(CapNhatTinhThanhMutation, { refetchQueries: ['DanhSachTinhThanh'] })
  return {
    dangLuu: loading,
    capNhatAsync: async (input: CapNhatTinhThanhInput) =>
      moPayload((await mutate({ input }))?.data?.capNhatTinhThanh),
  }
}
