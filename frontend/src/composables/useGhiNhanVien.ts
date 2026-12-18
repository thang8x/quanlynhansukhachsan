import { computed } from 'vue'
import { useMutation } from '@vue/apollo-composable'
import {
  CapNhatChungChiMutation,
  CapNhatHoSoCuaToiMutation,
  CapNhatNguoiPhuThuocMutation,
  CapNhatNhanVienMutation,
  KetThucGiamTruNguoiPhuThuocMutation,
  TaiLenAnhDaiDienMutation,
  TaiLenTaiLieuNhanVienMutation,
  TaoNhanVienMutation,
  ThemChungChiMutation,
  ThemNguoiPhuThuocMutation,
  XoaChungChiMutation,
  XoaNguoiPhuThuocMutation,
  XoaTaiLieuNhanVienMutation,
} from '@/graphql/nhanVienGhi'
import type {
  CapNhatChungChiInput,
  CapNhatHoSoCuaToiInput,
  CapNhatNguoiPhuThuocInput,
  CapNhatNhanVienInput,
  KetThucGiamTruNguoiPhuThuocInput,
  TaiLenTaiLieuNhanVienInput,
  TaoNhanVienInput,
  ThemChungChiInput,
  ThemNguoiPhuThuocInput,
} from '@/graphql/generated/graphql'
import { moPayload } from '@/utils/loi'

/** Query nạp lại sau khi hồ sơ / hồ sơ phụ thay đổi (cache Apollo tự cập nhật trường của NV theo id). */
const NAP_LAI_DANH_SACH = ['DanhSachNhanVien']
const NAP_LAI_HO_SO_PHU = ['ChiTietNhanVien', 'HoSoCuaToi']
const NAP_LAI_CHUNG_CHI = [...NAP_LAI_HO_SO_PHU, 'ChungChiSapHetHan', 'DashboardCanhBao']

/** Mọi thao tác ghi hồ sơ NV (F2B.2–F2B.4) – ném `LoiUngDung` khi có lỗi nghiệp vụ. */
export function useGhiNhanVien() {
  const tao = useMutation(TaoNhanVienMutation, { refetchQueries: NAP_LAI_DANH_SACH })
  const capNhat = useMutation(CapNhatNhanVienMutation, { refetchQueries: NAP_LAI_DANH_SACH })
  const cuaToi = useMutation(CapNhatHoSoCuaToiMutation)
  const anh = useMutation(TaiLenAnhDaiDienMutation)
  const themNpt = useMutation(ThemNguoiPhuThuocMutation, { refetchQueries: NAP_LAI_HO_SO_PHU })
  const suaNpt = useMutation(CapNhatNguoiPhuThuocMutation)
  const ketThucNpt = useMutation(KetThucGiamTruNguoiPhuThuocMutation)
  const xoaNpt = useMutation(XoaNguoiPhuThuocMutation, { refetchQueries: NAP_LAI_HO_SO_PHU })
  const themCc = useMutation(ThemChungChiMutation, { refetchQueries: NAP_LAI_CHUNG_CHI })
  const suaCc = useMutation(CapNhatChungChiMutation, { refetchQueries: NAP_LAI_CHUNG_CHI })
  const xoaCc = useMutation(XoaChungChiMutation, { refetchQueries: NAP_LAI_CHUNG_CHI })
  const taiTl = useMutation(TaiLenTaiLieuNhanVienMutation, { refetchQueries: NAP_LAI_HO_SO_PHU })
  const xoaTl = useMutation(XoaTaiLieuNhanVienMutation, { refetchQueries: NAP_LAI_HO_SO_PHU })

  const tatCa = [tao, capNhat, cuaToi, anh, themNpt, suaNpt, ketThucNpt, xoaNpt, themCc, suaCc, xoaCc, taiTl, xoaTl]
  const dangLuu = computed(() => tatCa.some((m) => m.loading.value))

  return {
    dangLuu,
    taoAsync: async (input: TaoNhanVienInput) => moPayload((await tao.mutate({ input }))?.data?.taoNhanVien),
    capNhatAsync: async (input: CapNhatNhanVienInput) =>
      moPayload((await capNhat.mutate({ input }))?.data?.capNhatNhanVien),
    capNhatHoSoCuaToiAsync: async (input: CapNhatHoSoCuaToiInput) =>
      moPayload((await cuaToi.mutate({ input }))?.data?.capNhatHoSoCuaToi),
    taiLenAnhAsync: async (nhanVienId: number, tep: File) =>
      moPayload((await anh.mutate({ input: { nhanVienId, tep } }))?.data?.taiLenAnhDaiDien),
    themNguoiPhuThuocAsync: async (input: ThemNguoiPhuThuocInput) =>
      moPayload((await themNpt.mutate({ input }))?.data?.themNguoiPhuThuoc),
    capNhatNguoiPhuThuocAsync: async (input: CapNhatNguoiPhuThuocInput) =>
      moPayload((await suaNpt.mutate({ input }))?.data?.capNhatNguoiPhuThuoc),
    ketThucGiamTruAsync: async (input: KetThucGiamTruNguoiPhuThuocInput) =>
      moPayload((await ketThucNpt.mutate({ input }))?.data?.ketThucGiamTruNguoiPhuThuoc),
    xoaNguoiPhuThuocAsync: async (id: number) =>
      moPayload((await xoaNpt.mutate({ input: { id } }))?.data?.xoaNguoiPhuThuoc),
    themChungChiAsync: async (input: ThemChungChiInput) =>
      moPayload((await themCc.mutate({ input }))?.data?.themChungChi),
    capNhatChungChiAsync: async (input: CapNhatChungChiInput) =>
      moPayload((await suaCc.mutate({ input }))?.data?.capNhatChungChi),
    xoaChungChiAsync: async (id: number) => moPayload((await xoaCc.mutate({ input: { id } }))?.data?.xoaChungChi),
    taiLenTaiLieuAsync: async (input: TaiLenTaiLieuNhanVienInput) =>
      moPayload((await taiTl.mutate({ input }))?.data?.taiLenTaiLieuNhanVien),
    xoaTaiLieuAsync: async (id: number) =>
      moPayload((await xoaTl.mutate({ input: { id } }))?.data?.xoaTaiLieuNhanVien),
  }
}
