import { graphql } from '@/graphql/generated'

/** Phiếu tăng ca – đợt 4D (module-4/04 §6; mutation duyệt / từ chối / hủy riêng cho phiếu OT – quyết định 2026-12-25). */

export const PhanDoanOTFields = graphql(`
  fragment PhanDoanOTFields on PhanDoanOT { tuLuc denLuc ngayLich loaiNgay laDem soGio heSo }
`)

export const TranOTFields = graphql(`
  fragment TranOTFields on TranOT { gioThang tranThang gioNam tranNam gioNgay { ngay gio tran } }
`)

/** Dòng danh sách / hàng chờ / drawer – kèm phân đoạn để hiện giờ quy đổi và hệ số. */
export const PhieuOTTomTatFields = graphql(`
  fragment PhieuOTTomTatFields on PhieuOT {
    id
    trangThai
    ngayGui
    lyDo
    canDuyetCap2
    ngayOT
    thoiDiemBatDau
    thoiDiemKetThuc
    thoiDiemBatDauThucTe
    thoiDiemKetThucThucTe
    soGio
    soGioDem
    gioCongNhan
    daXacNhanGio
    loaiOT
    hinhThucBu
    laLamLeTrongCa
    gioQuyDoi
    rowVersion
    nhanVien { id maNhanVien hoTen tenBoPhan tenChucDanh }
    nguoiLap { id hoTen }
    phanDoan { ...PhanDoanOTFields }
    thaoTac { duyet tuChoi huy xacNhanGio doiNghiBu }
  }
`)

export const PhieuOTChiTietFields = graphql(`
  fragment PhieuOTChiTietFields on PhieuOT {
    ...PhieuOTTomTatFields
    lichSu { id hanhDong trangThaiTruoc trangThaiSau thoiDiem ghiChu nguoiThucHien }
  }
`)

export const XemTruocPhieuOTFields = graphql(`
  fragment XemTruocPhieuOTFields on XemTruocPhieuOT {
    nhanVienId
    canDuyetCap2
    canhBao
    loi { ma message chiTiet }
    tran { ...TranOTFields }
    phanDoan { ...PhanDoanOTFields }
  }
`)

export const XemTruocPhieuOTQuery = graphql(`
  query XemTruocPhieuOT($input: XemTruocPhieuOTInput!) {
    xemTruocPhieuOT(input: $input) { ...XemTruocPhieuOTFields }
  }
`)

export const DanhSachPhieuOTQuery = graphql(`
  query DanhSachPhieuOT(
    $boPhanId: Int, $nhanVienId: Int, $trangThai: [TrangThaiDon!], $daXacNhanGio: Boolean, $tuNgay: LocalDate,
    $denNgay: LocalDate, $timKiem: String, $first: Int, $after: String
  ) {
    danhSachPhieuOT(
      boPhanId: $boPhanId, nhanVienId: $nhanVienId, trangThai: $trangThai, daXacNhanGio: $daXacNhanGio, tuNgay: $tuNgay,
      denNgay: $denNgay, timKiem: $timKiem, first: $first, after: $after
    ) {
      totalCount
      pageInfo { hasNextPage endCursor }
      nodes { ...PhieuOTTomTatFields }
    }
  }
`)

export const PhieuOTCuaToiQuery = graphql(`
  query PhieuOTCuaToi($nam: Int, $first: Int, $after: String) {
    donCuaToi(loaiDon: [DANG_KY_OT], nam: $nam, first: $first, after: $after) {
      totalCount
      pageInfo { hasNextPage endCursor }
      nodes { ... on PhieuOT { ...PhieuOTTomTatFields } }
    }
  }
`)

export const PhieuOTChoDuyetQuery = graphql(`
  query PhieuOTChoDuyet($boPhanId: Int, $first: Int, $after: String) {
    donChoDuyet(loaiDon: [DANG_KY_OT], boPhanId: $boPhanId, first: $first, after: $after) {
      totalCount
      pageInfo { hasNextPage endCursor }
      nodes { ... on PhieuOT { ...PhieuOTTomTatFields } }
    }
  }
`)

export const ChiTietPhieuOTQuery = graphql(`
  query ChiTietPhieuOT($id: Int!) {
    chiTietPhieuOT(id: $id) { ...PhieuOTChiTietFields }
  }
`)

export const TongHopGioOTQuery = graphql(`
  query TongHopGioOT($nam: Int!, $thang: Int, $boPhanId: Int) {
    tongHopGioOT(nam: $nam, thang: $thang, boPhanId: $boPhanId) {
      nhanVien { id maNhanVien hoTen tenBoPhan }
      gioNgayThuong gioNghiTuan gioLe gioDem tongGio gioQuyDoi tran tyLeTran soPhieu
    }
  }
`)

export const TaoPhieuOTMutation = graphql(`
  mutation TaoPhieuOT($input: TaoPhieuOTInput!) {
    taoPhieuOT(input: $input) {
      ketQua { phieu { ...PhieuOTTomTatFields } canhBao }
      loi { ... on LoiNghiepVu { ma message chiTiet } }
    }
  }
`)

export const DuyetPhieuOTMutation = graphql(`
  mutation DuyetPhieuOT($input: DuyetPhieuOTInput!) {
    duyetPhieuOT(input: $input) {
      ketQua { phieu { ...PhieuOTChiTietFields } canhBao }
      loi { ... on LoiNghiepVu { ma message chiTiet } }
    }
  }
`)

export const TuChoiPhieuOTMutation = graphql(`
  mutation TuChoiPhieuOT($input: TuChoiPhieuOTInput!) {
    tuChoiPhieuOT(input: $input) {
      ketQua { phieu { ...PhieuOTChiTietFields } canhBao }
      loi { ... on LoiNghiepVu { ma message chiTiet } }
    }
  }
`)

export const HuyPhieuOTMutation = graphql(`
  mutation HuyPhieuOT($input: HuyPhieuOTInput!) {
    huyPhieuOT(input: $input) {
      ketQua { phieu { ...PhieuOTChiTietFields } canhBao }
      loi { ... on LoiNghiepVu { ma message chiTiet } }
    }
  }
`)

export const XacNhanGioOTMutation = graphql(`
  mutation XacNhanGioOT($input: XacNhanGioOTInput!) {
    xacNhanGioOT(input: $input) {
      ketQua { phieu { ...PhieuOTChiTietFields } canhBao }
      loi { ... on LoiNghiepVu { ma message chiTiet } }
    }
  }
`)

/** Đợt 4E – FR-NB-01: đổi phiếu trả tiền sang nghỉ bù khi chưa xác nhận giờ. */
export const QuyDoiOTSangNghiBuMutation = graphql(`
  mutation QuyDoiOTSangNghiBu($input: QuyDoiOTSangNghiBuInput!) {
    quyDoiOTSangNghiBu(input: $input) {
      ketQua { phieu { ...PhieuOTChiTietFields } canhBao }
      loi { ... on LoiNghiepVu { ma message chiTiet } }
    }
  }
`)
