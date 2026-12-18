import { computed, ref, watch } from 'vue'
import { useRoute, useRouter, type LocationQuery } from 'vue-router'
import { useApolloClient, useQuery } from '@vue/apollo-composable'
import { DanhSachNhanVienQuery, XuatDanhSachNhanVienQuery } from '@/graphql/nhanVien'
import type {
  LoaiHinhLamViec,
  NhanVienFilterInput,
  NhanVienSortInput,
  NhomLaoDong,
  TrangThaiNhanVien,
} from '@/graphql/generated/graphql'
import type { SortState } from '@/types/ui'
import { taiXuongTep } from '@/composables/useTepBaoMat'
import { chuanHoaLoi } from '@/utils/loi'

/** Bộ lọc danh sách NV – lưu trên query string để chia sẻ link / F5 giữ lọc (05 §3.2). */
export interface BoLocNhanVien {
  timKiem: string
  boPhanId: number | null
  /** Rỗng = tất cả trạng thái. */
  trangThai: TrangThaiNhanVien[]
  nhomLaoDong: NhomLaoDong | null
  chucDanhId: number | null
  loaiHinhLamViec: LoaiHinhLamViec | null
}

/** Mặc định chỉ NV đang làm (chưa nghỉ việc). */
export const TRANG_THAI_DANG_LAM: readonly TrangThaiNhanVien[] = ['THU_VIEC', 'CHINH_THUC', 'TAM_NGHI']
export const KICH_THUOC_TRANG = [25, 50, 100] as const
const TAT_CA = 'tat-ca'

const so = (v: unknown): number | null => {
  const n = Number(Array.isArray(v) ? v[0] : v)
  return Number.isInteger(n) && n > 0 ? n : null
}
const chuoi = (v: unknown): string => (typeof v === 'string' ? v : '')

/** Query string → bộ lọc (hàm thuần – có test). */
export function docBoLoc(q: LocationQuery): BoLocNhanVien {
  const tt = chuoi(q.trangThai)
  return {
    timKiem: chuoi(q.q),
    boPhanId: so(q.boPhanId),
    trangThai: tt === TAT_CA ? [] : tt ? (tt.split(',') as TrangThaiNhanVien[]) : [...TRANG_THAI_DANG_LAM],
    nhomLaoDong: (chuoi(q.nhom) || null) as NhomLaoDong | null,
    chucDanhId: so(q.chucDanhId),
    loaiHinhLamViec: (chuoi(q.loaiHinh) || null) as LoaiHinhLamViec | null,
  }
}

/** Bộ lọc → query string (bỏ giá trị mặc định cho link gọn). */
export function ghiBoLoc(b: BoLocNhanVien): Record<string, string> {
  const q: Record<string, string> = {}
  if (b.timKiem.trim()) q.q = b.timKiem.trim()
  if (b.boPhanId) q.boPhanId = String(b.boPhanId)
  const macDinh = b.trangThai.length === TRANG_THAI_DANG_LAM.length && TRANG_THAI_DANG_LAM.every((t) => b.trangThai.includes(t))
  if (!macDinh) q.trangThai = b.trangThai.length === 0 ? TAT_CA : b.trangThai.join(',')
  if (b.nhomLaoDong) q.nhom = b.nhomLaoDong
  if (b.chucDanhId) q.chucDanhId = String(b.chucDanhId)
  if (b.loaiHinhLamViec) q.loaiHinh = b.loaiHinhLamViec
  return q
}

/** Bộ lọc → `where` GraphQL (chỉ các trường backend mở – 04 §5). */
export function taoWhere(b: BoLocNhanVien): NhanVienFilterInput | null {
  const dk: NhanVienFilterInput[] = []
  if (b.trangThai.length > 0) dk.push({ trangThai: { in: b.trangThai } })
  if (b.nhomLaoDong) dk.push({ nhomLaoDong: { eq: b.nhomLaoDong } })
  if (b.chucDanhId) dk.push({ chucDanhId: { eq: b.chucDanhId } })
  if (b.loaiHinhLamViec) dk.push({ loaiHinhLamViec: { eq: b.loaiHinhLamViec } })
  return dk.length === 0 ? null : dk.length === 1 ? (dk[0] ?? null) : { and: dk }
}

export function taoOrder(s: SortState | null): NhanVienSortInput[] | null {
  if (!s) return null
  const huong = s.direction === 'asc' ? 'ASC' : 'DESC'
  switch (s.key) {
    case 'maNhanVien': return [{ maNhanVien: huong }]
    case 'hoTen': return [{ hoTen: huong }]
    case 'ngayVaoLam': return [{ ngayVaoLam: huong }]
    case 'boPhan': return [{ boPhan: { ten: huong } }]
    default: return null
  }
}

export function useDanhSachNhanVien() {
  const route = useRoute()
  const router = useRouter()
  const { client } = useApolloClient()

  const boLoc = ref<BoLocNhanVien>(docBoLoc(route.query))
  const tuKhoa = ref(boLoc.value.timKiem) // ô tìm – áp vào bộ lọc sau 300ms
  const sort = ref<SortState | null>(null)
  const kichThuoc = ref<number>(KICH_THUOC_TRANG[0])
  /** endCursor của từng trang đã qua: trang k (từ 1) dùng `after = cursors[k-2]`. */
  const cursors = ref<string[]>([])
  const trang = ref(1)

  let hen: number | undefined
  watch(tuKhoa, (v) => {
    window.clearTimeout(hen)
    hen = window.setTimeout(() => (boLoc.value = { ...boLoc.value, timKiem: v }), 300)
  })

  // Đổi lọc / sắp xếp / kích thước ⇒ về trang 1 + ghi query string.
  watch([boLoc, sort, kichThuoc], () => {
    trang.value = 1
    cursors.value = []
    void router.replace({ query: ghiBoLoc(boLoc.value) })
  }, { deep: true })

  const bien = computed(() => ({
    first: kichThuoc.value,
    after: trang.value > 1 ? (cursors.value[trang.value - 2] ?? null) : null,
    where: taoWhere(boLoc.value),
    order: taoOrder(sort.value),
    timKiem: boLoc.value.timKiem.trim() || null,
    boPhanId: boLoc.value.boPhanId,
  }))

  const { result, loading, error, refetch } = useQuery(DanhSachNhanVienQuery, bien, { fetchPolicy: 'cache-and-network' })
  const ketQua = computed(() => result.value?.danhSachNhanVien ?? null)
  const danhSach = computed(() => ketQua.value?.nodes ?? [])
  const tongSo = computed(() => ketQua.value?.totalCount ?? 0)
  const coTrangSau = computed(() => ketQua.value?.pageInfo.hasNextPage ?? false)

  function trangSau(): void {
    const cuoi = ketQua.value?.pageInfo.endCursor
    if (!coTrangSau.value || !cuoi) return
    cursors.value[trang.value - 1] = cuoi
    trang.value++
  }
  function trangTruoc(): void {
    if (trang.value > 1) trang.value--
  }

  const dangXuat = ref(false)
  /** Xuất Excel đúng bộ lọc đang áp (FR-NV-02) – ném `LoiUngDung`. */
  async function xuatExcel(): Promise<void> {
    dangXuat.value = true
    try {
      const b = boLoc.value
      const { data } = await client.query({
        query: XuatDanhSachNhanVienQuery,
        fetchPolicy: 'no-cache',
        variables: {
          timKiem: b.timKiem.trim() || null,
          boPhanId: b.boPhanId,
          trangThai: b.trangThai.length > 0 ? b.trangThai : null,
          nhomLaoDong: b.nhomLaoDong,
          chucDanhId: b.chucDanhId,
          loaiHinhLamViec: b.loaiHinhLamViec,
        },
      })
      await taiXuongTep(data.xuatDanhSachNhanVien.duongDanTai, data.xuatDanhSachNhanVien.tenFile)
    } catch (e) {
      throw chuanHoaLoi(e)
    } finally {
      dangXuat.value = false
    }
  }

  function xoaBoLoc(): void {
    tuKhoa.value = ''
    boLoc.value = docBoLoc({})
  }

  return {
    boLoc, tuKhoa, sort, kichThuoc, trang, danhSach, tongSo, coTrangSau, loading, error, dangXuat,
    trangSau, trangTruoc, xuatExcel, xoaBoLoc, refetch,
  }
}
