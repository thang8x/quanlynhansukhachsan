import { graphql } from '@/graphql/generated'

/** Bảng lương – đợt 6B (module-6/04 §1–§2 TL-01..04). */

export const CanhBaoLuongFields = graphql(`
  fragment CanhBaoLuongFields on CanhBaoLuong { ma muc maThongBao nhanVienId chiTiet }
`)

export const BangLuongFields = graphql(`
  fragment BangLuongFields on BangLuong {
    id trangThai canTinhLai lyDoTraLai thoiDiemTinh nguoiTrinh thoiDiemTrinh nguoiDuyet thoiDiemDuyet nguoiKhoa thoiDiemKhoa
    soNhanVien tongThuNhap tongBaoHiemNLD tongThueTNCN tongThucLinh hinhThucChiSVC tongSVCChiRieng
    tongTheoBoPhan { boPhanId tenBoPhan soNhanVien tongThuNhap tongThucLinh }
    canhBaoCapBang { ...CanhBaoLuongFields }
    hanhDongDuocPhep rowVersion
  }
`)

export const DongBangLuongFields = graphql(`
  fragment DongBangLuongFields on DongBangLuong {
    id nhanVienId maNhanVien hoTen boPhanId tenBoPhan nhomLaoDong congChuan congHuongLuong
    tongLuongThoiGian tongOT tongPhuCap tongSVC tongThuongKhac tongThuNhap khauTruBaoHiem thueTNCN doanPhi tongKhauTruKhac
    thucLinh tienSVCChiRieng thucLinhLuong coCanhBaoChan soCanhBao
  }
`)

export const ChiTietBangLuongFields = graphql(`
  fragment ChiTietBangLuongFields on ChiTietBangLuong {
    id hopDongSo hinhThucTraLuong luongCoBan luongHieuQua heSoHieuQua luongDongBaoHiem donGiaNgay donGiaGio soNguoiPhuThuoc
    thuNhapChiuThue thuNhapMienThue thuNhapTinhThue
    dong { ...DongBangLuongFields }
    khoan { ma ten loai soLuong donGia heSo soTien ghiChu }
    doanLuong { tuNgay denNgay luongCoBan luongHieuQua congHuongLuong }
    cong { congThucTe phep nghiBu le viecRieng khongLuong omThaiSan gioDem gioOT150 gioOT200 gioOT300 gioOTDem }
    canhBao { ...CanhBaoLuongFields }
    thamSoApDung { ma giaTri }
  }
`)

export const BangLuongQuery = graphql(`
  query BangLuong($kyLuongId: Int!) { bangLuong(kyLuongId: $kyLuongId) { ...BangLuongFields } }
`)

/** Dòng tách khỏi đầu bảng: đổi bộ lọc / trang không tải lại thẻ tổng. */
export const DongBangLuongQuery = graphql(`
  query DongBangLuong($kyLuongId: Int!, $boPhanId: Int, $timKiem: String, $chiCoCanhBao: Boolean, $first: Int, $after: String) {
    bangLuong(kyLuongId: $kyLuongId) {
      id
      dong(boPhanId: $boPhanId, timKiem: $timKiem, chiCoCanhBao: $chiCoCanhBao, first: $first, after: $after) {
        totalCount
        pageInfo { hasNextPage endCursor }
        nodes { ...DongBangLuongFields }
      }
    }
  }
`)

export const ChiTietBangLuongQuery = graphql(`
  query ChiTietBangLuong($id: Int!) { chiTietBangLuong(id: $id) { ...ChiTietBangLuongFields } }
`)

export const XuatBangLuongQuery = graphql(`
  query XuatBangLuong($kyLuongId: Int!) { xuatBangLuong(kyLuongId: $kyLuongId) { duongDanTai tenFile } }
`)

export const TinhLuongThangMutation = graphql(`
  mutation TinhLuongThang($input: TinhLuongThangInput!) {
    tinhLuongThang(input: $input) {
      ketQua { bangLuongId soNhanVien tongThucLinh soCanhBaoChan soCanhBao thoiGianMs rowVersion canhBaoCapBang { ...CanhBaoLuongFields } }
      loi { ... on LoiNghiepVu { ma message chiTiet } }
    }
  }
`)
