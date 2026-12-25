import { graphql } from '@/graphql/generated'

/** Kỳ đơn từ & tổng hợp tháng – đợt 4E (module-4/04 §2, §6). */

export const TrangThaiKyDonTuFields = graphql(`
  fragment TrangThaiKyDonTuFields on TrangThaiKyDonTu {
    nam thang tuNgay denNgay trangThai thoiDiemChot donChoDuyet phieuChuaXacNhan donThieuGiayTo
  }
`)

export const DongTongHopThangFields = graphql(`
  fragment DongTongHopThangFields on DongTongHopThang {
    nhanVien { id maNhanVien hoTen tenBoPhan }
    ngayNghiTheoLoai { ma soLuong }
    gioOT { loaiNgay laDem soGio gioQuyDoi }
    gioNghiBuQuyDoi gioPhanChenh gioHetHanChuyenTien ngayPhepThanhToan gioBuThanhToan ngayPhepTonQuyDoi thieuGiayTo
  }
`)

export const TrangThaiKyDonTuQuery = graphql(`
  query TrangThaiKyDonTu($nam: Int!, $thang: Int!) {
    trangThaiKyDonTu(nam: $nam, thang: $thang) { ...TrangThaiKyDonTuFields }
  }
`)

export const TongHopNghiVaOTThangQuery = graphql(`
  query TongHopNghiVaOTThang($nam: Int!, $thang: Int!, $boPhanId: Int, $first: Int, $after: String) {
    tongHopNghiVaOTThang(nam: $nam, thang: $thang, boPhanId: $boPhanId, first: $first, after: $after) {
      totalCount
      pageInfo { hasNextPage endCursor }
      nodes { ...DongTongHopThangFields }
    }
  }
`)

export const XuatTongHopNghiVaOTThangQuery = graphql(`
  query XuatTongHopNghiVaOTThang($nam: Int!, $thang: Int!, $boPhanId: Int) {
    xuatTongHopNghiVaOTThang(nam: $nam, thang: $thang, boPhanId: $boPhanId) { duongDanTai tenFile }
  }
`)

export const ChotKyDonTuMutation = graphql(`
  mutation ChotKyDonTu($input: ChotKyDonTuInput!) {
    chotKyDonTu(input: $input) {
      ketQua { ky { ...TrangThaiKyDonTuFields } canhBao }
      loi { ... on LoiNghiepVu { ma message chiTiet } }
    }
  }
`)

export const MoKhoaKyDonTuMutation = graphql(`
  mutation MoKhoaKyDonTu($input: MoKhoaKyDonTuInput!) {
    moKhoaKyDonTu(input: $input) {
      ketQua { ...TrangThaiKyDonTuFields }
      loi { ... on LoiNghiepVu { ma message chiTiet } }
    }
  }
`)
