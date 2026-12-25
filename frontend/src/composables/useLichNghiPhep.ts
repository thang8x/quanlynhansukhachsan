import { computed, toValue, type MaybeRefOrGetter } from 'vue'
import { useQuery } from '@vue/apollo-composable'
import { LichNghiPhepQuery } from '@/graphql/donNghi'
import type { LichNghiPhepQuery as KetQuaLich, TrangThaiDon } from '@/graphql/generated/graphql'
import { useTrangCursor } from '@/composables/useTrangCursor'

/** Lịch nghỉ phép (đợt 4C – module-4/05 §3.11): hàng NV theo trang 50, tổng người nghỉ / ngày, ngày lễ. */

export const KICH_THUOC_TRANG_LICH = 50

export interface BoLocLich {
  tuNgay: string
  denNgay: string
  boPhanId: number | null
  loaiNghiPhepIds: number[]
  trangThai: TrangThaiDon[] | null
  timKiem: string
  chiCuaToi: boolean
}

type HangKetQua = NonNullable<NonNullable<KetQuaLich['lichNghiPhep']['hang']>['nodes']>[number]
export type HangLich = NonNullable<HangKetQua>
export type DonTrenLich = HangLich['don'][number]

export function useLichNghiPhep(boLoc: MaybeRefOrGetter<BoLocLich>) {
  const pageInfo = computed(() => result.value?.lichNghiPhep.hang?.pageInfo)
  const pager = useTrangCursor([() => JSON.stringify(toValue(boLoc))], pageInfo)
  const { result, loading, error, refetch } = useQuery(LichNghiPhepQuery, () => {
    const b = toValue(boLoc)
    return {
      tuNgay: b.tuNgay, denNgay: b.denNgay, boPhanId: b.boPhanId, loaiNghiPhepIds: b.loaiNghiPhepIds.length ? b.loaiNghiPhepIds : null,
      trangThai: b.trangThai, timKiem: b.timKiem || null, chiCuaToi: b.chiCuaToi || null,
      first: KICH_THUOC_TRANG_LICH, after: pager.after.value,
    }
  }, { fetchPolicy: 'cache-and-network' })

  const hang = computed<HangLich[]>(() => (result.value?.lichNghiPhep.hang?.nodes ?? []).filter((h): h is HangLich => h != null))
  const tongSo = computed(() => result.value?.lichNghiPhep.hang?.totalCount ?? 0)
  const tongTheoNgay = computed(() => new Map((result.value?.lichNghiPhep.tongNghiTheoNgay ?? []).map((x) => [x.ngay, x])))
  const ngayLe = computed(() => new Map((result.value?.lichNghiPhep.ngayLe ?? []).map((x) => [x.ngay, x.ten])))
  return { hang, tongSo, tongTheoNgay, ngayLe, loading, error, refetch, ...pager }
}
