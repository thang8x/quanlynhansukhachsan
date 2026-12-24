import { computed, toValue, type MaybeRefOrGetter } from 'vue'
import { useMutation, useQuery } from '@vue/apollo-composable'
import {
  CapNhatDinhMucPhepMutation,
  CapNhatLoaiNghiMutation,
  CapNhatNgayLeMutation,
  DanhSachDinhMucPhepQuery,
  DanhSachLoaiNghiQuery,
  DanhSachNgayLeQuery,
  KhaiBaoNgayNghiTuanMutation,
  LichNghiTuanNhanVienQuery,
  NgungLoaiNghiMutation,
  TaoLoaiNghiMutation,
  TaoNgayLeMutation,
  XoaNgayLeMutation,
} from '@/graphql/nghiPhep'
import type {
  CapNhatLoaiNghiInput,
  CapNhatNgayLeInput,
  KhaiBaoNgayNghiTuanMucInput,
  LoaiNghiPhepFieldsFragment,
  NgayLeFieldsFragment,
  TaoLoaiNghiInput,
  TaoNgayLeInput,
} from '@/graphql/generated/graphql'
import { moPayload } from '@/utils/loi'

/** Cấu hình nghỉ phép (đợt 4A): đọc danh sách + mọi thao tác ghi; lỗi nghiệp vụ ném `LoiUngDung`. */

export function useLoaiNghi(baoGomNgung: MaybeRefOrGetter<boolean> = true, batDau: MaybeRefOrGetter<boolean> = true) {
  const { result, loading, error, refetch } = useQuery(
    DanhSachLoaiNghiQuery, () => ({ baoGomNgung: toValue(baoGomNgung) }), () => ({ enabled: toValue(batDau) }),
  )
  const danhSach = computed<LoaiNghiPhepFieldsFragment[]>(() => result.value?.danhSachLoaiNghi ?? [])
  return { danhSach, loading, error, refetch }
}

export function useNgayLe(nam: MaybeRefOrGetter<number>, batDau: MaybeRefOrGetter<boolean> = true) {
  const { result, loading, error, refetch } = useQuery(
    DanhSachNgayLeQuery, () => ({ nam: toValue(nam) }), () => ({ enabled: toValue(batDau) }),
  )
  const danhSach = computed<NgayLeFieldsFragment[]>(() => result.value?.danhSachNgayLe ?? [])
  return { danhSach, loading, error, refetch }
}

export function useDinhMucPhep() {
  const { result, loading, error, refetch } = useQuery(DanhSachDinhMucPhepQuery)
  const danhSach = computed(() => result.value?.danhSachDinhMucPhep ?? [])
  return { danhSach, loading, error, refetch }
}

export function useLichNghiTuan(bien: MaybeRefOrGetter<{ boPhanId: number | null; tuNgay: string; denNgay: string }>) {
  const { result, loading, error, refetch } = useQuery(LichNghiTuanNhanVienQuery, () => toValue(bien),
    { fetchPolicy: 'cache-and-network' })
  const danhSach = computed(() => result.value?.lichNghiTuanNhanVien ?? [])
  return { danhSach, loading, error, refetch }
}

const NAP_LOAI = { refetchQueries: ['DanhSachLoaiNghi'] }
const NAP_LE = { refetchQueries: ['DanhSachNgayLe'] }

/** Mọi thao tác ghi của màn Cấu hình nghỉ phép và Lịch nghỉ tuần. */
export function useGhiCauHinhNghiPhep() {
  const taoLoai = useMutation(TaoLoaiNghiMutation, NAP_LOAI)
  const suaLoai = useMutation(CapNhatLoaiNghiMutation, NAP_LOAI)
  const ngungLoai = useMutation(NgungLoaiNghiMutation, NAP_LOAI)
  const taoLe = useMutation(TaoNgayLeMutation, NAP_LE)
  const suaLe = useMutation(CapNhatNgayLeMutation, NAP_LE)
  const xoaLe = useMutation(XoaNgayLeMutation, NAP_LE)
  const dinhMuc = useMutation(CapNhatDinhMucPhepMutation, { refetchQueries: ['DanhSachDinhMucPhep'] })
  const khaiBao = useMutation(KhaiBaoNgayNghiTuanMutation, { refetchQueries: ['LichNghiTuanNhanVien'] })

  const tatCa = [taoLoai, suaLoai, ngungLoai, taoLe, suaLe, xoaLe, dinhMuc, khaiBao]
  const dangLuu = computed(() => tatCa.some((m) => m.loading.value))

  return {
    dangLuu,
    taoLoaiNghiAsync: async (input: TaoLoaiNghiInput) => moPayload((await taoLoai.mutate({ input }))?.data?.taoLoaiNghi),
    capNhatLoaiNghiAsync: async (input: CapNhatLoaiNghiInput) =>
      moPayload((await suaLoai.mutate({ input }))?.data?.capNhatLoaiNghi),
    ngungLoaiNghiAsync: async (id: number, rowVersion: string, dangSuDung: boolean) =>
      moPayload((await ngungLoai.mutate({ input: { id, rowVersion, dangSuDung } }))?.data?.ngungLoaiNghi),
    taoNgayLeAsync: async (input: TaoNgayLeInput) => moPayload((await taoLe.mutate({ input }))?.data?.taoNgayLe),
    capNhatNgayLeAsync: async (input: CapNhatNgayLeInput) =>
      moPayload((await suaLe.mutate({ input }))?.data?.capNhatNgayLe),
    xoaNgayLeAsync: async (id: number, rowVersion: string) =>
      moPayload((await xoaLe.mutate({ input: { id, rowVersion } }))?.data?.xoaNgayLe),
    capNhatDinhMucPhepAsync: async (chucDanhId: number, soNgayPhepNamCoBan: number) =>
      moPayload((await dinhMuc.mutate({ input: { chucDanhId, soNgayPhepNamCoBan } }))?.data?.capNhatDinhMucPhep),
    khaiBaoNgayNghiTuanAsync: async (nhanVienId: number, dsNgay: KhaiBaoNgayNghiTuanMucInput[]) =>
      moPayload((await khaiBao.mutate({ input: { nhanVienId, dsNgay } }))?.data?.khaiBaoNgayNghiTuan),
  }
}
