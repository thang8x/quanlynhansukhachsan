import { computed } from 'vue'
import { useMutation } from '@vue/apollo-composable'
import {
  CapNhatDeNghiMutation,
  DatLichPhongVanMutation,
  DuyetDeNghiMutation,
  GhiKetQuaPhongVanMutation,
  GhiNhanPhanHoiDeNghiMutation,
  GuiDeNghiMutation,
  HuyDeNghiMutation,
  HuyLichPhongVanMutation,
  HuyTiepNhanUngVienMutation,
  TaoDeNghiMutation,
  TiepNhanUngVienMutation,
  TraLaiDeNghiMutation,
} from '@/graphql/hoSoTuyenDung'
import type {
  DatLichPhongVanInput,
  GhiKetQuaPhongVanInput,
  TaoDeNghiTuyenDungInput,
  TiepNhanUngVienInput,
} from '@/graphql/generated/graphql'
import { NAP_LAI_HO_SO } from '@/composables/useHoSoTuyenDung'
import { taoTuyChonNapLaiQueries } from '@/utils/apollo'
import { moPayload } from '@/utils/loi'

/** Phỏng vấn, đề nghị, tiếp nhận (02 §8.2–8.5) – ném `LoiUngDung` khi lỗi. */
export function useQuyTrinhTuyenDung() {
  const opt = taoTuyChonNapLaiQueries(NAP_LAI_HO_SO)
  const optHoSoVaQuyetDinh = taoTuyChonNapLaiQueries([...NAP_LAI_HO_SO, 'DanhSachQuyetDinh'])
  const datLich = useMutation(DatLichPhongVanMutation, opt)
  const huyLich = useMutation(HuyLichPhongVanMutation, opt)
  const chamDiem = useMutation(GhiKetQuaPhongVanMutation, opt)
  const taoDn = useMutation(TaoDeNghiMutation, opt)
  const suaDn = useMutation(CapNhatDeNghiMutation, opt)
  const guiDn = useMutation(GuiDeNghiMutation, opt)
  const huyDn = useMutation(HuyDeNghiMutation, opt)
  const duyetDn = useMutation(DuyetDeNghiMutation, opt)
  const traLaiDn = useMutation(TraLaiDeNghiMutation, opt)
  const phanHoi = useMutation(GhiNhanPhanHoiDeNghiMutation, opt)
  const tiepNhan = useMutation(TiepNhanUngVienMutation, optHoSoVaQuyetDinh)
  const huyTn = useMutation(HuyTiepNhanUngVienMutation, optHoSoVaQuyetDinh)
  const tatCa = [datLich, huyLich, chamDiem, taoDn, suaDn, guiDn, huyDn, duyetDn, traLaiDn, phanHoi, tiepNhan, huyTn]
  const dangLuu = computed(() => tatCa.some((m) => m.loading.value))

  type DeNghiRv = { id: number; rowVersion: string }
  return {
    dangLuu,
    datLichAsync: async (input: DatLichPhongVanInput) => moPayload((await datLich.mutate({ input }))?.data?.datLichPhongVan),
    huyLichAsync: async (id: number, lyDo: string | null) => moPayload((await huyLich.mutate({ input: { id, lyDo } }))?.data?.huyLichPhongVan),
    chamDiemAsync: async (input: GhiKetQuaPhongVanInput) => moPayload((await chamDiem.mutate({ input }))?.data?.ghiKetQuaPhongVan),
    taoDeNghiAsync: async (input: TaoDeNghiTuyenDungInput) => moPayload((await taoDn.mutate({ input }))?.data?.taoDeNghiTuyenDung),
    suaDeNghiAsync: async (d: DeNghiRv, input: Omit<TaoDeNghiTuyenDungInput, 'hoSoTuyenDungId'>) =>
      moPayload((await suaDn.mutate({ input: { ...input, id: d.id, rowVersion: d.rowVersion } }))?.data?.capNhatDeNghiTuyenDung),
    guiDeNghiAsync: async (d: DeNghiRv) => moPayload((await guiDn.mutate({ input: { id: d.id, rowVersion: d.rowVersion } }))?.data?.guiDeNghiTuyenDung),
    huyDeNghiAsync: async (d: DeNghiRv, yKien: string | null) =>
      moPayload((await huyDn.mutate({ input: { id: d.id, rowVersion: d.rowVersion, yKien } }))?.data?.huyDeNghiTuyenDung),
    duyetDeNghiAsync: async (d: DeNghiRv) => moPayload((await duyetDn.mutate({ input: { id: d.id, rowVersion: d.rowVersion } }))?.data?.duyetDeNghiTuyenDung),
    traLaiDeNghiAsync: async (d: DeNghiRv, yKien: string) =>
      moPayload((await traLaiDn.mutate({ input: { id: d.id, rowVersion: d.rowVersion, yKien } }))?.data?.traLaiDeNghiTuyenDung),
    phanHoiAsync: async (d: DeNghiRv, dongY: boolean, ghiChu: string | null) =>
      moPayload((await phanHoi.mutate({ input: { id: d.id, rowVersion: d.rowVersion, dongY, ghiChu } }))?.data?.ghiNhanPhanHoiDeNghi),
    tiepNhanAsync: async (input: TiepNhanUngVienInput) => moPayload((await tiepNhan.mutate({ input }))?.data?.tiepNhanUngVien),
    huyTiepNhanAsync: async (hoSoTuyenDungId: number, lyDo: string, rowVersion: string) =>
      moPayload((await huyTn.mutate({ input: { hoSoTuyenDungId, lyDo, rowVersion } }))?.data?.huyTiepNhanUngVien),
  }
}
