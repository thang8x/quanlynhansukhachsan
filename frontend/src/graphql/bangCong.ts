import { graphql } from '@/graphql/generated'

/** Bảng công tháng, xác nhận, chốt, đối soát – đợt 5D (module-5/04 §2.4, §6). */

export const DongBangCongFields = graphql(`
  fragment DongBangCongFields on DongBangCong {
    nhanVienId maNhanVien hoTen boPhanId nhomLaoDong trangThai
    congChuan congThucTe congPhepNam congNghiBu congNghiLe congViecRiengCoLuong congKhongLuong congOmDauThaiSan congVangKhongPhep
    tongPhutDiMuon tongPhutVeSom gioLamThucTe gioDem
    gioOT150 gioOT200 gioOT300 gioOTDem gioOTPhatSinhChuaPhieu soNgayThieuCham canhBao
  }
`)

export const TrangThaiBangCongKyFields = graphql(`
  fragment TrangThaiBangCongKyFields on TrangThaiBangCongKy {
    nam thang trangThaiKy hanXacNhan thoiDiemTongHop
    boPhan { boPhan { id ma ten } soNhanVien daXacNhan nguoiXacNhan thoiDiemXacNhan ghiChu soCanhBao rowVersion }
    dieuKienChot { ma dat chan soLuong }
  }
`)

export const TrangThaiBangCongQuery = graphql(`
  query TrangThaiBangCong($nam: Int!, $thang: Int!) {
    trangThaiBangCong(nam: $nam, thang: $thang) { ...TrangThaiBangCongKyFields }
  }
`)

export const BangCongThangQuery = graphql(`
  query BangCongThang($nam: Int!, $thang: Int!, $boPhanId: Int, $timKiem: String, $chiCoCanhBao: Boolean, $first: Int, $after: String) {
    bangCongThang(nam: $nam, thang: $thang, boPhanId: $boPhanId, timKiem: $timKiem, chiCoCanhBao: $chiCoCanhBao, first: $first, after: $after) {
      totalCount
      pageInfo { hasNextPage endCursor }
      nodes { ...DongBangCongFields }
    }
  }
`)

export const DoiSoatBangCongQuery = graphql(`
  query DoiSoatBangCong($nam: Int!, $thang: Int!, $boPhanId: Int, $chiChan: Boolean, $first: Int, $after: String) {
    doiSoatBangCong(nam: $nam, thang: $thang, boPhanId: $boPhanId, chiChan: $chiChan) {
      tongTheoMa { ma soLuong }
      dong(first: $first, after: $after) {
        totalCount
        pageInfo { hasNextPage endCursor }
        nodes { ma chan nhanVienId ngay giaTriBangCong giaTriNguon maThongBao chiTiet nhanVien { id maNhanVien hoTen } }
      }
    }
  }
`)

export const XuatBangCongThangQuery = graphql(`
  query XuatBangCongThang($nam: Int!, $thang: Int!, $boPhanId: Int) {
    xuatBangCongThang(nam: $nam, thang: $thang, boPhanId: $boPhanId) { duongDanTai tenFile }
  }
`)

export const XuatDoiSoatBangCongQuery = graphql(`
  query XuatDoiSoatBangCong($nam: Int!, $thang: Int!, $boPhanId: Int) {
    xuatDoiSoatBangCong(nam: $nam, thang: $thang, boPhanId: $boPhanId) { duongDanTai tenFile }
  }
`)

export const TongHopBangCongMutation = graphql(`
  mutation TongHopBangCong($input: TongHopBangCongInput!) {
    tongHopBangCong(input: $input) {
      ketQua { ...TrangThaiBangCongKyFields }
      loi { ... on LoiNghiepVu { ma message chiTiet } }
    }
  }
`)

export const XacNhanBangCongBoPhanMutation = graphql(`
  mutation XacNhanBangCongBoPhan($input: XacNhanBangCongBoPhanInput!) {
    xacNhanBangCongBoPhan(input: $input) {
      ketQua { boPhan { id } daXacNhan thoiDiemXacNhan }
      loi { ... on LoiNghiepVu { ma message chiTiet } }
    }
  }
`)

export const ChotBangCongMutation = graphql(`
  mutation ChotBangCong($input: ChotBangCongInput!) {
    chotBangCong(input: $input) {
      ketQua { ky { ...TrangThaiBangCongKyFields } canhBao }
      loi { ... on LoiNghiepVu { ma message chiTiet } }
    }
  }
`)

export const MoKhoaBangCongMutation = graphql(`
  mutation MoKhoaBangCong($input: MoKhoaBangCongInput!) {
    moKhoaBangCong(input: $input) {
      ketQua { ...TrangThaiBangCongKyFields }
      loi { ... on LoiNghiepVu { ma message chiTiet } }
    }
  }
`)
