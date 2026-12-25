import { graphql } from '@/graphql/generated'

/** Đơn nghỉ & duyệt – đợt 4C (module-4/04 §4, §5). */

export const ThaoTacDonFields = graphql(`
  fragment ThaoTacDonFields on ThaoTacDon { duyet tuChoi huy rutNgan doiThoiGian boSungGiayTo }
`)

/** Dòng danh sách / hàng chờ / drawer – đủ để hiện và thao tác, không kèm sổ bút toán. */
export const DonNghiTomTatFields = graphql(`
  fragment DonNghiTomTatFields on DonNghiPhep {
    id
    trangThai
    ngayGui
    lyDo
    canDuyetCap2
    tuNgay
    denNgay
    buoiBatDau
    buoiKetThuc
    soNgay
    soGio
    rowVersion
    nhanVien { id maNhanVien hoTen tenBoPhan tenChucDanh }
    nguoiLap { id hoTen }
    loaiNghiPhep { id ma ten nhom donViToiThieu canGiayTo quyTru }
    giayTo { id tenFile duongDanTai }
    thaoTac { ...ThaoTacDonFields }
  }
`)

export const DonNghiChiTietFields = graphql(`
  fragment DonNghiChiTietFields on DonNghiPhep {
    ...DonNghiTomTatFields
    ngay { ngay loaiNgay buoi soNgay soGio tinh }
    lichSu { id hanhDong trangThaiTruoc trangThaiSau thoiDiem ghiChu nguoiThucHien }
  }
`)

export const XemTruocDonNghiFields = graphql(`
  fragment XemTruocDonNghiFields on XemTruocDonNghi {
    ngay { ngay loaiNgay buoi soNgay soGio tinh }
    tongNgay
    tongGio
    phanBo { quy namPhep nguonId hanDung soLuong }
    soDuSauDon
    canDuyetCap2
    canhBao
    loi { ma message chiTiet }
  }
`)

export const TinhSoNgayNghiQuery = graphql(`
  query TinhSoNgayNghi($input: TinhSoNgayNghiInput!) {
    tinhSoNgayNghi(input: $input) { ...XemTruocDonNghiFields }
  }
`)

export const DanhSachDonNghiQuery = graphql(`
  query DanhSachDonNghi(
    $boPhanId: Int, $loaiNghiPhepId: Int, $trangThai: [TrangThaiDon!], $tuNgay: LocalDate, $denNgay: LocalDate,
    $timKiem: String, $first: Int, $after: String
  ) {
    danhSachDonNghi(
      boPhanId: $boPhanId, loaiNghiPhepId: $loaiNghiPhepId, trangThai: $trangThai, tuNgay: $tuNgay, denNgay: $denNgay,
      timKiem: $timKiem, first: $first, after: $after
    ) {
      totalCount
      pageInfo { hasNextPage endCursor }
      nodes { ...DonNghiTomTatFields }
    }
  }
`)

export const DonCuaToiQuery = graphql(`
  query DonCuaToi($trangThai: [TrangThaiDon!], $nam: Int, $first: Int, $after: String) {
    donCuaToi(loaiDon: [NGHI_PHEP], trangThai: $trangThai, nam: $nam, first: $first, after: $after) {
      totalCount
      pageInfo { hasNextPage endCursor }
      nodes { ... on DonNghiPhep { ...DonNghiTomTatFields } }
    }
  }
`)

export const DonChoDuyetQuery = graphql(`
  query DonChoDuyet($boPhanId: Int, $first: Int, $after: String) {
    donChoDuyet(loaiDon: [NGHI_PHEP], boPhanId: $boPhanId, first: $first, after: $after) {
      totalCount
      pageInfo { hasNextPage endCursor }
      nodes { ... on DonNghiPhep { ...DonNghiTomTatFields } }
    }
  }
`)

export const ChiTietDonNghiQuery = graphql(`
  query ChiTietDonNghi($id: Int!) {
    chiTietDonNghi(id: $id) { ...DonNghiChiTietFields }
  }
`)

export const LichNghiPhepQuery = graphql(`
  query LichNghiPhep(
    $tuNgay: LocalDate!, $denNgay: LocalDate!, $boPhanId: Int, $loaiNghiPhepIds: [Int!], $trangThai: [TrangThaiDon!],
    $timKiem: String, $chiCuaToi: Boolean, $first: Int, $after: String
  ) {
    lichNghiPhep(
      tuNgay: $tuNgay, denNgay: $denNgay, boPhanId: $boPhanId, loaiNghiPhepIds: $loaiNghiPhepIds, trangThai: $trangThai,
      timKiem: $timKiem, chiCuaToi: $chiCuaToi
    ) {
      hang(first: $first, after: $after) {
        totalCount
        pageInfo { hasNextPage endCursor }
        nodes {
          nhanVien { id maNhanVien hoTen tenBoPhan }
          nhomLaoDong
          phepConLai
          ngayKhongLamViec { ngay loai }
          don {
            id tuNgay denNgay buoiBatDau buoiKetThuc soNgay soGio trangThai doiThoiGian rowVersion
            loaiNghiPhep { id ma ten nhom donViToiThieu }
          }
        }
      }
      tongNghiTheoNgay { ngay soNguoi vuotNguong }
      ngayLe { id ngay ten loai }
    }
  }
`)

export const GuiDonNghiPhepMutation = graphql(`
  mutation GuiDonNghiPhep($input: GuiDonNghiPhepInput!) {
    guiDonNghiPhep(input: $input) {
      ketQua { don { ...DonNghiChiTietFields } canhBao }
      loi { ... on LoiNghiepVu { ma message chiTiet } }
    }
  }
`)

export const DuyetDonMutation = graphql(`
  mutation DuyetDon($input: DuyetDonInput!) {
    duyetDon(input: $input) {
      ketQua { don { ...DonNghiChiTietFields } canhBao }
      loi { ... on LoiNghiepVu { ma message chiTiet } }
    }
  }
`)

export const DuyetNhieuDonMutation = graphql(`
  mutation DuyetNhieuDon($input: DuyetNhieuDonInput!) {
    duyetNhieuDon(input: $input) {
      ketQua { id thanhCong loi { ma message chiTiet } }
      loi { ... on LoiNghiepVu { ma message chiTiet } }
    }
  }
`)

export const TuChoiDonMutation = graphql(`
  mutation TuChoiDon($input: TuChoiDonInput!) {
    tuChoiDon(input: $input) {
      ketQua { don { ...DonNghiChiTietFields } canhBao }
      loi { ... on LoiNghiepVu { ma message chiTiet } }
    }
  }
`)

export const HuyDonMutation = graphql(`
  mutation HuyDon($input: HuyDonInput!) {
    huyDon(input: $input) {
      ketQua { don { ...DonNghiChiTietFields } canhBao }
      loi { ... on LoiNghiepVu { ma message chiTiet } }
    }
  }
`)

export const RutNganDonNghiMutation = graphql(`
  mutation RutNganDonNghi($input: RutNganDonNghiInput!) {
    rutNganDonNghi(input: $input) {
      ketQua { don { ...DonNghiChiTietFields } canhBao }
      loi { ... on LoiNghiepVu { ma message chiTiet } }
    }
  }
`)

export const DoiThoiGianDonNghiMutation = graphql(`
  mutation DoiThoiGianDonNghi($input: DoiThoiGianDonNghiInput!) {
    doiThoiGianDonNghi(input: $input) {
      ketQua { don { ...DonNghiChiTietFields } canhBao }
      loi { ... on LoiNghiepVu { ma message chiTiet } }
    }
  }
`)

export const BoSungGiayToDonMutation = graphql(`
  mutation BoSungGiayToDon($input: BoSungGiayToDonInput!) {
    boSungGiayToDon(input: $input) {
      ketQua { ...DonNghiChiTietFields }
      loi { ... on LoiNghiepVu { ma message chiTiet } }
    }
  }
`)
