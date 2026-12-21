import { graphql } from '@/graphql/generated'

/** Phiếu nhu cầu tuyển dụng & báo cáo – module-2/04 §8, §14 (đợt 2E). */

export const PhieuNhuCauFields = graphql(`
  fragment PhieuNhuCauFields on PhieuNhuCauTuyenDung {
    id
    soPhieu
    ngayLap
    nguoiDeXuat
    nguoiDeXuatId
    boPhanId
    chucDanhId
    capBacId
    soLuong
    soDaTiepNhan
    loaiHinhLamViec
    nhomLaoDong
    lyDo
    nhanVienThayTheId
    thoiVuTuNgay
    thoiVuDenNgay
    moTaCongViec
    trinhDoToiThieuId
    yeuCauKinhNghiem
    yeuCauNgoaiNgu
    yeuCauChungChi
    luongDuKienTu
    luongDuKienDen
    ngayCanCo
    trangThai
    ngayDuyet
    rowVersion
    hanhDongDuocPhep
    boPhan { id ten }
    chucDanh { id ten }
  }
`)

export const DanhSachPhieuNhuCauQuery = graphql(`
  query DanhSachPhieuNhuCau(
    $timKiem: String
    $trangThai: [TrangThaiPhieuNhuCau!]
    $boPhanId: Int
    $canToiXuLy: Boolean
    $first: Int
    $after: String
  ) {
    danhSachPhieuNhuCauTuyenDung(
      timKiem: $timKiem
      trangThai: $trangThai
      boPhanId: $boPhanId
      canToiXuLy: $canToiXuLy
      first: $first
      after: $after
    ) {
      nodes { ...PhieuNhuCauFields }
      pageInfo { hasNextPage endCursor }
      totalCount
    }
    soLuongPhieuNhuCauTuyenDung(timKiem: $timKiem, boPhanId: $boPhanId) {
      canToiXuLy
      theoTrangThai { trangThai soLuong }
    }
  }
`)

export const ChiTietPhieuNhuCauQuery = graphql(`
  query ChiTietPhieuNhuCau($id: Int!) {
    chiTietPhieuNhuCauTuyenDung(id: $id) {
      ...PhieuNhuCauFields
      capBac { id bac ten }
      trinhDoToiThieu { id ten }
      nhanVienThayThe { id maNhanVien hoTen }
      thongTinThamDinh { soDangLam soDangTuyenPhieuKhac soSapNghi }
      tienDo { soLuong soDaTiepNhan soMoi soSangLoc soPhongVan soDeNghi soNhanViec soKhongTuyen soHoSoDangMo }
      lichSu { id hanhDong trangThaiTruoc trangThaiSau nguoiThucHien thoiDiem yKien deNghiTuyenDungId }
    }
  }
`)

export const PhieuNhuCauDangTuyenQuery = graphql(`
  query PhieuNhuCauDangTuyen {
    phieuNhuCauDangTuyen { id soPhieu soLuong soDaTiepNhan boPhan { id ten } chucDanh { id ten } }
  }
`)

export const TaoPhieuNhuCauMutation = graphql(`
  mutation TaoPhieuNhuCau($input: TaoPhieuNhuCauTuyenDungInput!) {
    taoPhieuNhuCauTuyenDung(input: $input) {
      ketQua { ...PhieuNhuCauFields }
      loi { ... on LoiNghiepVu { ma message } }
    }
  }
`)

export const CapNhatPhieuNhuCauMutation = graphql(`
  mutation CapNhatPhieuNhuCau($input: CapNhatPhieuNhuCauTuyenDungInput!) {
    capNhatPhieuNhuCauTuyenDung(input: $input) {
      ketQua { ...PhieuNhuCauFields }
      loi { ... on LoiNghiepVu { ma message } }
    }
  }
`)

export const GuiPhieuNhuCauMutation = graphql(`
  mutation GuiPhieuNhuCau($input: GuiPhieuNhuCauTuyenDungInput!) {
    guiPhieuNhuCauTuyenDung(input: $input) { ketQua { id trangThai } loi { ... on LoiNghiepVu { ma message } } }
  }
`)

export const ThamDinhPhieuNhuCauMutation = graphql(`
  mutation ThamDinhPhieuNhuCau($input: ThamDinhPhieuNhuCauTuyenDungInput!) {
    thamDinhPhieuNhuCauTuyenDung(input: $input) { ketQua { id trangThai } loi { ... on LoiNghiepVu { ma message } } }
  }
`)

export const DuyetPhieuNhuCauMutation = graphql(`
  mutation DuyetPhieuNhuCau($input: DuyetPhieuNhuCauTuyenDungInput!) {
    duyetPhieuNhuCauTuyenDung(input: $input) { ketQua { id trangThai } loi { ... on LoiNghiepVu { ma message } } }
  }
`)

export const TuChoiPhieuNhuCauMutation = graphql(`
  mutation TuChoiPhieuNhuCau($input: TuChoiPhieuNhuCauTuyenDungInput!) {
    tuChoiPhieuNhuCauTuyenDung(input: $input) { ketQua { id trangThai } loi { ... on LoiNghiepVu { ma message } } }
  }
`)

export const TraLaiPhieuNhuCauMutation = graphql(`
  mutation TraLaiPhieuNhuCau($input: TraLaiPhieuNhuCauTuyenDungInput!) {
    traLaiPhieuNhuCauTuyenDung(input: $input) { ketQua { id trangThai } loi { ... on LoiNghiepVu { ma message } } }
  }
`)

export const TamDungPhieuNhuCauMutation = graphql(`
  mutation TamDungPhieuNhuCau($input: TamDungPhieuNhuCauTuyenDungInput!) {
    tamDungPhieuNhuCauTuyenDung(input: $input) { ketQua { id trangThai } loi { ... on LoiNghiepVu { ma message } } }
  }
`)

export const MoLaiPhieuNhuCauMutation = graphql(`
  mutation MoLaiPhieuNhuCau($input: MoLaiPhieuNhuCauTuyenDungInput!) {
    moLaiPhieuNhuCauTuyenDung(input: $input) { ketQua { id trangThai } loi { ... on LoiNghiepVu { ma message } } }
  }
`)

export const DongPhieuNhuCauMutation = graphql(`
  mutation DongPhieuNhuCau($input: DongPhieuNhuCauTuyenDungInput!) {
    dongPhieuNhuCauTuyenDung(input: $input) { ketQua { id trangThai } loi { ... on LoiNghiepVu { ma message } } }
  }
`)

export const HuyPhieuNhuCauMutation = graphql(`
  mutation HuyPhieuNhuCau($input: HuyPhieuNhuCauTuyenDungInput!) {
    huyPhieuNhuCauTuyenDung(input: $input) { ketQua { id trangThai } loi { ... on LoiNghiepVu { ma message } } }
  }
`)

export const BaoCaoTuyenDungQuery = graphql(`
  query BaoCaoTuyenDung($tuNgay: LocalDate!, $denNgay: LocalDate!) {
    baoCaoTuyenDung(tuNgay: $tuNgay, denNgay: $denNgay) {
      phieuDangTuyen { phieuNhuCauTuyenDungId soPhieu tenBoPhan tenChucDanh trangThai soLuong soDaTiepNhan soConThieu ngayCanCo }
      pheu { soMoi soSangLoc soPhongVan soDeNghi soNhanViec soKhongTuyen }
      thoiGianTuyenTrungBinhNgay
      theoNguon { nguonUngTuyenId soHoSo soTiepNhan nguonUngTuyen { id ten } }
    }
  }
`)
