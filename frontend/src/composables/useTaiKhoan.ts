import { computed, ref } from 'vue'
import { useMutation, useQuery } from '@vue/apollo-composable'
import {
  CapNhatTaiKhoanMutation,
  DanhSachTaiKhoanQuery,
  DatLaiMatKhauMutation,
  GanVaiTroMutation,
  KhoaTaiKhoanMutation,
  MoKhoaTaiKhoanMutation,
  NhatKyDangNhapQuery,
  TaoTaiKhoanMutation,
  TimNhanVienLienKetQuery,
} from '@/graphql/taiKhoan'
import type { CapNhatTaiKhoanInput, TaoTaiKhoanInput } from '@/graphql/generated/graphql'
import type { LuaChon } from '@/types/ui'
import { moPayload } from '@/utils/loi'
import { useTrangCursor, useTuKhoaTre } from '@/composables/useTrangCursor'

/** Cỡ trang: 25 giữ chi phí truy vấn dưới ngưỡng HotChocolate (vaiTro + nhanVien lồng nhau). */
export const KICH_THUOC_TRANG_TAI_KHOAN = 25
const KICH_THUOC_TRANG_NHAT_KY = 50
/** Nạp lại sau khi đổi tài khoản (đổi số tài khoản của vai trò, nhật ký mới). */
const NAP_LAI = ['DanhSachTaiKhoan', 'DanhSachVaiTro']

/** Danh sách tài khoản + bộ lọc (module-2/05 §3.7). */
export function useDanhSachTaiKhoan() {
  const { tuKhoa, daAp } = useTuKhoaTre()
  const vaiTroId = ref<number | null>(null)
  /** 'tat-ca' | 'hoat-dong' | 'khoa'. */
  const trangThai = ref<'tat-ca' | 'hoat-dong' | 'khoa'>('tat-ca')

  const pageInfo = computed(() => result.value?.danhSachTaiKhoan?.pageInfo)
  const pager = useTrangCursor([daAp, vaiTroId, trangThai], pageInfo)

  const bien = computed(() => ({
    timKiem: daAp.value || null,
    vaiTroId: vaiTroId.value,
    dangHoatDong: trangThai.value === 'tat-ca' ? null : trangThai.value === 'hoat-dong',
    first: KICH_THUOC_TRANG_TAI_KHOAN,
    after: pager.after.value,
  }))
  const { result, loading, error } = useQuery(DanhSachTaiKhoanQuery, bien, { fetchPolicy: 'cache-and-network' })
  const danhSach = computed(() => result.value?.danhSachTaiKhoan?.nodes ?? [])
  const tongSo = computed(() => result.value?.danhSachTaiKhoan?.totalCount ?? 0)

  return { tuKhoa, vaiTroId, trangThai, danhSach, tongSo, loading, error, ...pager }
}

/** Ghi tài khoản – mọi hàm ném `LoiUngDung` khi backend trả lỗi nghiệp vụ. */
export function useGhiTaiKhoan() {
  const tao = useMutation(TaoTaiKhoanMutation, { refetchQueries: NAP_LAI })
  const capNhat = useMutation(CapNhatTaiKhoanMutation)
  const gan = useMutation(GanVaiTroMutation, { refetchQueries: NAP_LAI })
  const khoa = useMutation(KhoaTaiKhoanMutation)
  const moKhoa = useMutation(MoKhoaTaiKhoanMutation)
  const datLai = useMutation(DatLaiMatKhauMutation)
  const dangLuu = computed(() =>
    [tao, capNhat, gan, khoa, moKhoa, datLai].some((m) => m.loading.value),
  )
  return {
    dangLuu,
    taoAsync: async (input: TaoTaiKhoanInput) => moPayload((await tao.mutate({ input }))?.data?.taoTaiKhoan),
    capNhatAsync: async (input: CapNhatTaiKhoanInput) =>
      moPayload((await capNhat.mutate({ input }))?.data?.capNhatTaiKhoan),
    ganVaiTroAsync: async (id: number, vaiTroIds: number[]) =>
      moPayload((await gan.mutate({ input: { id, vaiTroIds } }))?.data?.ganVaiTro),
    khoaAsync: async (id: number) => moPayload((await khoa.mutate({ input: { id } }))?.data?.khoaTaiKhoan),
    moKhoaAsync: async (id: number) => moPayload((await moKhoa.mutate({ input: { id } }))?.data?.moKhoaTaiKhoan),
    datLaiMatKhauAsync: async (id: number) =>
      moPayload((await datLai.mutate({ input: { id } }))?.data?.datLaiMatKhau),
  }
}

/** Nhật ký đăng nhập (FR – B2C.3): lọc theo tài khoản, khoảng ngày, kết quả. */
export function useNhatKyDangNhap() {
  const nguoiDungId = ref<number | null>(null)
  /** yyyy-MM-dd; rỗng = không lọc (khớp model chuỗi của WinDatePicker). */
  const tuNgay = ref('')
  const denNgay = ref('')
  const thanhCong = ref<'tat-ca' | 'thanh-cong' | 'that-bai'>('tat-ca')

  const pageInfo = computed(() => result.value?.nhatKyDangNhap?.pageInfo)
  const pager = useTrangCursor([nguoiDungId, tuNgay, denNgay, thanhCong], pageInfo)

  const bien = computed(() => ({
    nguoiDungId: nguoiDungId.value,
    tuNgay: tuNgay.value || null,
    denNgay: denNgay.value || null,
    thanhCong: thanhCong.value === 'tat-ca' ? null : thanhCong.value === 'thanh-cong',
    first: KICH_THUOC_TRANG_NHAT_KY,
    after: pager.after.value,
  }))
  const { result, loading, error, refetch } = useQuery(NhatKyDangNhapQuery, bien, { fetchPolicy: 'cache-and-network' })
  const danhSach = computed(() => result.value?.nhatKyDangNhap?.nodes ?? [])
  const tongSo = computed(() => result.value?.nhatKyDangNhap?.totalCount ?? 0)

  return { nguoiDungId, tuNgay, denNgay, thanhCong, danhSach, tongSo, loading, error, refetch, ...pager }
}

/** Lựa chọn nhân viên đang làm để liên kết tài khoản – tìm trên server theo từ khóa gõ. */
export function useChonNhanVienLienKet() {
  const { tuKhoa, daAp } = useTuKhoaTre()
  const { result, loading } = useQuery(TimNhanVienLienKetQuery, () => ({ timKiem: daAp.value || null }), {
    fetchPolicy: 'cache-first',
  })
  const luaChon = computed<LuaChon<number>[]>(() =>
    (result.value?.danhSachNhanVien?.nodes ?? []).map((nv) => ({
      value: nv.id,
      label: `${nv.hoTen} (${nv.maNhanVien})`,
      moTa: nv.boPhan.ten,
    })),
  )
  return { tuKhoa, luaChon, loading }
}
