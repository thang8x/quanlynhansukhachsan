import { graphql } from '@/graphql/generated'

/** Số dư nghỉ & kỳ phép năm – đợt 4B (module-4/04 §2, §3; v0.13). */

export const SoDuNghiFields = graphql(`
  fragment SoDuNghiFields on SoDuNghi {
    nhanVien { id maNhanVien hoTen tenBoPhan tenChucDanh }
    namPhep
    dinhMuc
    daCap
    daDung
    choDuyet
    conLai
    tonNamTruoc
    hanTon
    nghiBuConLai
    nghiBuDuKien
    nghiBuSapHetHan
    nguonNghiBu { butToanId ngayHieuLuc hanDung conLai donTuId }
  }
`)

export const ButToanNghiFields = graphql(`
  fragment ButToanNghiFields on ButToanNghi {
    id
    loaiQuy
    loaiButToan
    soLuong
    namPhep
    ngayHieuLuc
    ngayHetHan
    donTuId
    butToanGocId
    ghiChu
    ngayTao
    nguoiTao
  }
`)

export const KyPhepNamFields = graphql(`
  fragment KyPhepNamFields on KyPhepNam {
    id
    nam
    trangThai
    hanTon
    thoiDiemChotNam
    nguoiChotNam
    thoiDiemChotTon
    nguoiChotTon
    kyLuongQuyDoi { id nam thang trangThai }
    ghiChu
    soNhanVien
    tongTonChuyen
    tongQuyDoiTien
    rowVersion
  }
`)

export const SoDuNghiCuaToiQuery = graphql(`
  query SoDuNghiCuaToi($nam: Int) {
    soDuNghiCuaToi(nam: $nam) { ...SoDuNghiFields }
  }
`)

export const SoDuNghiNhanVienQuery = graphql(`
  query SoDuNghiNhanVien($nhanVienId: Int!, $nam: Int) {
    soDuNghiNhanVien(nhanVienId: $nhanVienId, nam: $nam) { ...SoDuNghiFields }
  }
`)

export const DanhSachSoDuNghiQuery = graphql(`
  query DanhSachSoDuNghi(
    $nam: Int!, $boPhanId: Int, $timKiem: String, $sapMatTon: Boolean, $nghiBuSapHetHan: Boolean,
    $first: Int, $after: String
  ) {
    danhSachSoDuNghi(
      nam: $nam, boPhanId: $boPhanId, timKiem: $timKiem, sapMatTon: $sapMatTon, nghiBuSapHetHan: $nghiBuSapHetHan,
      first: $first, after: $after
    ) {
      totalCount
      pageInfo { hasNextPage endCursor }
      nodes { ...SoDuNghiFields }
    }
  }
`)

export const SoButToanNghiQuery = graphql(`
  query SoButToanNghi($nhanVienId: Int!, $loaiQuy: LoaiQuyNghi, $namPhep: Int, $first: Int, $after: String) {
    soButToanNghi(nhanVienId: $nhanVienId, loaiQuy: $loaiQuy, namPhep: $namPhep, first: $first, after: $after) {
      totalCount
      pageInfo { hasNextPage endCursor }
      nodes { ...ButToanNghiFields }
    }
  }
`)

export const MauNhapSoDuDauKyQuery = graphql(`
  query MauNhapSoDuDauKy {
    mauNhapSoDuDauKy { duongDanTai tenFile }
  }
`)

export const DanhSachKyPhepNamQuery = graphql(`
  query DanhSachKyPhepNam {
    danhSachKyPhepNam { ...KyPhepNamFields }
  }
`)

export const DanhSachKyLuongMoQuery = graphql(`
  query DanhSachKyLuongMo {
    danhSachKyLuongMo { id nam thang tuNgay denNgay }
  }
`)

export const XemTruocChotKyPhepQuery = graphql(`
  query XemTruocChotKyPhep(
    $nam: Int!, $buoc: BuocChotKyPhep!, $boPhanId: Int, $timKiem: String, $chiGiaHanRieng: Boolean,
    $first: Int, $after: String
  ) {
    xemTruocChotKyPhep(nam: $nam, buoc: $buoc, boPhanId: $boPhanId, timKiem: $timKiem, chiGiaHanRieng: $chiGiaHanRieng) {
      tongCong { soNhanVien daCap daDung tonChuyen tonDaDung tonQuyDoiTien soGiaHanRieng }
      dong(first: $first, after: $after) {
        totalCount
        pageInfo { hasNextPage endCursor }
        nodes {
          nhanVien { id maNhanVien hoTen tenBoPhan }
          dinhMuc daCap daDung tonChuyen tonDaDung tonQuyDoiTien
          gioBuQuyDoi gioBuDaDung gioBuChuyenTien giaHanRieng hanRieng
        }
      }
    }
  }
`)

export const XuatXemTruocChotKyPhepQuery = graphql(`
  query XuatXemTruocChotKyPhep($nam: Int!, $buoc: BuocChotKyPhep!) {
    xuatXemTruocChotKyPhep(nam: $nam, buoc: $buoc) { duongDanTai tenFile }
  }
`)

export const CapPhepNamMutation = graphql(`
  mutation CapPhepNam($input: CapPhepNamInput!) {
    capPhepNam(input: $input) {
      ketQua { nam soNhanVienDuocCap soNhanVienBoQua tongSoNgay }
      loi { ... on LoiNghiepVu { ma message chiTiet } }
    }
  }
`)

export const DieuChinhSoDuNghiMutation = graphql(`
  mutation DieuChinhSoDuNghi($input: DieuChinhSoDuNghiInput!) {
    dieuChinhSoDuNghi(input: $input) {
      ketQua { ...SoDuNghiFields }
      loi { ... on LoiNghiepVu { ma message chiTiet } }
    }
  }
`)

export const NhapSoDuDauKyMutation = graphql(`
  mutation NhapSoDuDauKy($input: NhapSoDuDauKyInput!) {
    nhapSoDuDauKy(input: $input) {
      ketQua { soDong soButToanMoi }
      loi { ... on LoiNghiepVu { ma message chiTiet } }
    }
  }
`)

export const ChotNamPhepMutation = graphql(`
  mutation ChotNamPhep($input: ChotNamPhepInput!) {
    chotNamPhep(input: $input) {
      ketQua { ...KyPhepNamFields }
      loi { ... on LoiNghiepVu { ma message chiTiet } }
    }
  }
`)

export const ChotTonPhepMutation = graphql(`
  mutation ChotTonPhep($input: ChotTonPhepInput!) {
    chotTonPhep(input: $input) {
      ketQua { ...KyPhepNamFields }
      loi { ... on LoiNghiepVu { ma message chiTiet } }
    }
  }
`)

export const MoLaiKyPhepMutation = graphql(`
  mutation MoLaiKyPhep($input: MoLaiKyPhepInput!) {
    moLaiKyPhep(input: $input) {
      ketQua { ...KyPhepNamFields }
      loi { ... on LoiNghiepVu { ma message chiTiet } }
    }
  }
`)

export const CapNhatHanTonKyPhepMutation = graphql(`
  mutation CapNhatHanTonKyPhep($input: CapNhatHanTonKyPhepInput!) {
    capNhatHanTonKyPhep(input: $input) {
      ketQua { ...KyPhepNamFields }
      loi { ... on LoiNghiepVu { ma message chiTiet } }
    }
  }
`)
