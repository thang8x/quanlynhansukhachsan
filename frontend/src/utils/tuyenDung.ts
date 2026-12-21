import type {
  TrangThaiDeNghi,
  TrangThaiHoSoTuyenDung,
  TrangThaiPhieuNhuCau,
  TrangThaiPhongVan,
} from '@/graphql/generated/graphql'
import type { StatusVariant } from '@/types/ui'

/**
 * Hàm thuần cho màn tuyển dụng (F2E – module-2/05 §3.8): hành trình ứng viên 6 chặng, "ghế" tuyển của phiếu, cột kanban.
 * Không phụ thuộc DOM ⇒ test bằng Vitest.
 */

/** 6 chặng của hành trình (trình tự thật – 02 §8.2). `KHONG_TUYEN` là nhánh dừng, không phải chặng. */
export const CHANG_HANH_TRINH: readonly TrangThaiHoSoTuyenDung[] = [
  'MOI', 'SANG_LOC', 'PHONG_VAN', 'DE_NGHI', 'NHAN_VIEC', 'DA_TIEP_NHAN',
]

/** Giá trị số của enum backend (lịch sử xử lý lưu dạng int) – khớp `TrangThaiHoSoTuyenDung` C#. */
export const TRANG_THAI_HO_SO_THEO_SO: readonly TrangThaiHoSoTuyenDung[] = [
  'MOI', 'SANG_LOC', 'PHONG_VAN', 'DE_NGHI', 'NHAN_VIEC', 'DA_TIEP_NHAN', 'KHONG_TUYEN',
]
export const TRANG_THAI_PHIEU_THEO_SO: readonly TrangThaiPhieuNhuCau[] = [
  'NHAP', 'CHO_THAM_DINH', 'CHO_DUYET', 'DANG_TUYEN', 'TAM_DUNG', 'HOAN_THANH', 'TU_CHOI', 'DA_HUY',
]
export const TRANG_THAI_DE_NGHI_THEO_SO: readonly TrangThaiDeNghi[] = ['NHAP', 'CHO_DUYET', 'DA_GUI', 'DONG_Y', 'TU_CHOI', 'DA_HUY']

export const tuSo = <T>(ds: readonly T[], so: number | null | undefined): T | null =>
  so == null || so < 1 || so > ds.length ? null : ds[so - 1]!

export type TinhTrangChang = 'xong' | 'hienTai' | 'chua' | 'dung' | 'boQua'

export interface ChangHanhTrinh {
  trangThai: TrangThaiHoSoTuyenDung
  tinhTrang: TinhTrangChang
  /** Thời điểm (ISO) hồ sơ đến chặng – từ lịch sử; null khi chưa biết. */
  den: string | null
}

export interface DongLichSu {
  trangThaiTruoc?: number | null
  trangThaiSau: number
  thoiDiem: string
  deNghiTuyenDungId?: number | null
}

export interface HanhTrinh {
  chang: ChangHanhTrinh[]
  /** Hồ sơ không tuyển: chặng nơi bị dừng (null khi không rõ). */
  dungO: TrangThaiHoSoTuyenDung | null
  /** Tỉ lệ đã đi (0–1) – dùng cho mô tả trợ năng & phần trăm. */
  tiLe: number
}

/**
 * Dựng hành trình từ trạng thái hiện tại (+ lịch sử nếu có). Hồ sơ không tuyển: các chặng trước điểm dừng "xong",
 * điểm dừng "dung", phía sau "boQua". Chỉ dùng dòng lịch sử của hồ sơ (bỏ dòng của đề nghị).
 */
export function dungHanhTrinh(trangThai: TrangThaiHoSoTuyenDung, lichSu: readonly DongLichSu[] = []): HanhTrinh {
  const cuaHoSo = lichSu.filter((l) => l.deNghiTuyenDungId == null)
  const den = (tt: TrangThaiHoSoTuyenDung): string | null => {
    const so = TRANG_THAI_HO_SO_THEO_SO.indexOf(tt) + 1
    return cuaHoSo.find((l) => l.trangThaiSau === so)?.thoiDiem ?? null
  }

  if (trangThai === 'KHONG_TUYEN') {
    const lanLoai = [...cuaHoSo].reverse().find((l) => l.trangThaiSau === 7)
    const dungO = tuSo(TRANG_THAI_HO_SO_THEO_SO, lanLoai?.trangThaiTruoc)
    const viTri = dungO ? CHANG_HANH_TRINH.indexOf(dungO) : -1
    return {
      chang: CHANG_HANH_TRINH.map((tt, i) => ({
        trangThai: tt,
        tinhTrang: viTri < 0 ? 'boQua' : i < viTri ? 'xong' : i === viTri ? 'dung' : 'boQua',
        den: i <= viTri ? den(tt) : null,
      })),
      dungO,
      tiLe: viTri < 0 ? 0 : viTri / (CHANG_HANH_TRINH.length - 1),
    }
  }

  const viTri = CHANG_HANH_TRINH.indexOf(trangThai)
  return {
    chang: CHANG_HANH_TRINH.map((tt, i) => ({
      trangThai: tt,
      tinhTrang: i < viTri ? 'xong' : i === viTri ? (tt === 'DA_TIEP_NHAN' ? 'xong' : 'hienTai') : 'chua',
      den: i <= viTri ? den(tt) : null,
    })),
    dungO: null,
    tiLe: viTri / (CHANG_HANH_TRINH.length - 1),
  }
}

/** Tiến độ con trong chặng hiện tại (0–1) + khóa i18n mô tả – chỉ ở màn chi tiết. */
export interface TienDoChang {
  tiLe: number
  khoa: string
  thamSo?: Record<string, string | number>
}

export interface DuLieuTienDoChang {
  phongVan: readonly { trangThai: TrangThaiPhongVan }[]
  deNghi: readonly { trangThai: TrangThaiDeNghi }[]
  soTruongThieu: number
}

/** Tổng số mục kiểm tra trước tiếp nhận (mã `truongConThieuDeTiepNhan` của backend). */
export const TONG_MUC_TIEP_NHAN = 9

export function tienDoChang(trangThai: TrangThaiHoSoTuyenDung, d: DuLieuTienDoChang): TienDoChang | null {
  switch (trangThai) {
    case 'PHONG_VAN': {
      const lich = d.phongVan.filter((p) => p.trangThai !== 'DA_HUY')
      const xong = lich.filter((p) => p.trangThai === 'DA_HOAN_THANH' || p.trangThai === 'VANG_MAT').length
      return lich.length === 0
        ? { tiLe: 0, khoa: 'chuaCoLich' }
        : { tiLe: xong / lich.length, khoa: 'phongVan', thamSo: { xong, tong: lich.length } }
    }
    case 'DE_NGHI': {
      const mo = d.deNghi.find((x) => x.trangThai === 'NHAP' || x.trangThai === 'CHO_DUYET' || x.trangThai === 'DA_GUI')
      if (!mo) return { tiLe: 0, khoa: 'chuaCoDeNghi' }
      const buoc = { NHAP: 1, CHO_DUYET: 2, DA_GUI: 3 }[mo.trangThai as 'NHAP' | 'CHO_DUYET' | 'DA_GUI']
      return { tiLe: buoc / 3, khoa: `deNghi_${mo.trangThai}` }
    }
    case 'NHAN_VIEC': {
      const du = Math.max(0, TONG_MUC_TIEP_NHAN - d.soTruongThieu)
      return { tiLe: du / TONG_MUC_TIEP_NHAN, khoa: 'nhanViec', thamSo: { du, tong: TONG_MUC_TIEP_NHAN } }
    }
    default:
      return null
  }
}

/** Mỗi vị trí cần tuyển một "ghế": đã có người (tiếp nhận), sắp có (đang ở nhận việc), còn trống. */
export type Ghe = 'daCo' | 'sapCo' | 'trong'
export const SO_GHE_HIEN_TOI_DA = 12

export function gheTuyenDung(soLuong: number, soDaTiepNhan: number, soNhanViec = 0): Ghe[] {
  const daCo = Math.min(soDaTiepNhan, soLuong)
  const sapCo = Math.min(Math.max(0, soNhanViec - soDaTiepNhan), soLuong - daCo)
  return [
    ...Array<Ghe>(daCo).fill('daCo'),
    ...Array<Ghe>(sapCo).fill('sapCo'),
    ...Array<Ghe>(soLuong - daCo - sapCo).fill('trong'),
  ]
}

/** Cột kanban = 6 chặng hành trình; "Không tuyển" là làn thu gọn riêng. */
export const COT_KANBAN = CHANG_HANH_TRINH
export const LAN_KHONG_TUYEN: TrangThaiHoSoTuyenDung = 'KHONG_TUYEN'

/** Thả thẻ được vào cột đích? (backend trả `chuyenSangDuoc` – nguồn sự thật duy nhất). */
export const thaDuoc = (the: { trangThai: TrangThaiHoSoTuyenDung; chuyenSangDuoc: readonly TrangThaiHoSoTuyenDung[] }, dich: TrangThaiHoSoTuyenDung) =>
  the.trangThai !== dich && the.chuyenSangDuoc.includes(dich)

export function nhomTheoCot<T extends { trangThai: TrangThaiHoSoTuyenDung }>(ds: readonly T[]): Record<TrangThaiHoSoTuyenDung, T[]> {
  const kq = Object.fromEntries(TRANG_THAI_HO_SO_THEO_SO.map((t) => [t, [] as T[]])) as Record<TrangThaiHoSoTuyenDung, T[]>
  for (const h of ds) kq[h.trangThai].push(h)
  return kq
}

export const MAU_TRANG_THAI_PHIEU: Readonly<Record<TrangThaiPhieuNhuCau, StatusVariant>> = {
  NHAP: 'neutral', CHO_THAM_DINH: 'info', CHO_DUYET: 'warning', DANG_TUYEN: 'accent', TAM_DUNG: 'warning',
  HOAN_THANH: 'success', TU_CHOI: 'danger', DA_HUY: 'neutral',
}

export const MAU_TRANG_THAI_DE_NGHI: Readonly<Record<TrangThaiDeNghi, StatusVariant>> = {
  NHAP: 'neutral', CHO_DUYET: 'warning', DA_GUI: 'info', DONG_Y: 'success', TU_CHOI: 'danger', DA_HUY: 'neutral',
}

/** Còn ≤ 7 ngày tới ngày cần có người mà phiếu chưa đủ ⇒ cảnh báo (⚠ ở bảng phiếu). */
export function sapDenHan(ngayCanCo: string, homNay: string, conThieu: number, soNgay = 7): boolean {
  if (conThieu <= 0) return false
  const ms = Date.parse(`${ngayCanCo}T00:00:00Z`) - Date.parse(`${homNay}T00:00:00Z`)
  return ms <= soNgay * 86_400_000
}
