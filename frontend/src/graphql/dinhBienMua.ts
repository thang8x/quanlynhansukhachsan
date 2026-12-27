import { graphql } from '@/graphql/generated'

/** Định biên theo mùa / tự động – đợt 5F.1 (API-DB-01..10). */

export const MuaKinhDoanhFieldsFragment = graphql(`
  fragment MuaKinhDoanhFields on MuaKinhDoanh {
    id ma ten tuNgay denNgay uuTien lapHangNam dangHoatDong mauHienThi rowVersion
  }
`)

export const DanhSachMuaKinhDoanhQuery = graphql(`
  query DanhSachMuaKinhDoanh($baoGomNgung: Boolean! = false) {
    danhSachMuaKinhDoanh(baoGomNgung: $baoGomNgung) { ...MuaKinhDoanhFields }
  }
`)

export const KeHoachCongSuatQuery = graphql(`
  query KeHoachCongSuat($tuNgay: LocalDate!, $denNgay: LocalDate!) {
    keHoachCongSuat(tuNgay: $tuNgay, denNgay: $denNgay) { ngay laThucTe soPhongBan soPhongTra soKhach soSuatAn nguon }
  }
`)

export const TepMauKeHoachCongSuatQuery = graphql(`
  query TepMauKeHoachCongSuat { tepMauKeHoachCongSuat { duongDanTai tenFile hetHanLuc } }
`)

export const DinhMucNangSuatFieldsFragment = graphql(`
  fragment DinhMucNangSuatFields on DinhMucNangSuat {
    id boPhanId chiSoDan nangSuatMoiNguoiCa hieuLucTu ghiChu
    ca { tyLePhanBo sanToiThieu ca { id ma ten laCaNghi mauHienThi } }
  }
`)

export const DinhMucNangSuatQuery = graphql(`
  query DinhMucNangSuat($boPhanId: Int!) { dinhMucNangSuat(boPhanId: $boPhanId) { ...DinhMucNangSuatFields } }
`)

export const DeXuatDinhBienQuery = graphql(`
  query DeXuatDinhBien($boPhanId: Int!, $muaKinhDoanhId: Int, $nam: Int) {
    deXuatDinhBien(boPhanId: $boPhanId, muaKinhDoanhId: $muaKinhDoanhId, nam: $nam) {
      boPhanId muaKinhDoanhId nam canhBao
      ca { id ma ten laCaNghi mauHienThi }
      o { caId loaiNgay hienHanh deXuat soNgay }
      khaNang { canMoiTuan coMoiTuan thieuMoiTuan tyLeThieu soNhanVien }
    }
  }
`)

export const BaoCaoHieuChinhDinhMucQuery = graphql(`
  query BaoCaoHieuChinhDinhMuc($boPhanId: Int!, $tuNgay: LocalDate, $denNgay: LocalDate) {
    baoCaoHieuChinhDinhMuc(boPhanId: $boPhanId, tuNgay: $tuNgay, denNgay: $denNgay) {
      boPhanId tuNgay denNgay nangSuatHienHanh nangSuatTrungVi soNgayDuLieu heSoA heSoB r2
      diem { ngay caId chiSo soNguoi nangSuat }
    }
  }
`)


export const TaoMuaKinhDoanhMutation = graphql(`
  mutation TaoMuaKinhDoanh($input: TaoMuaKinhDoanhInput!) {
    taoMuaKinhDoanh(input: $input) { ketQua { ...MuaKinhDoanhFields } loi { ... on LoiNghiepVu { ma message chiTiet } } }
  }
`)

export const CapNhatMuaKinhDoanhMutation = graphql(`
  mutation CapNhatMuaKinhDoanh($input: CapNhatMuaKinhDoanhInput!) {
    capNhatMuaKinhDoanh(input: $input) { ketQua { ...MuaKinhDoanhFields } loi { ... on LoiNghiepVu { ma message chiTiet } } }
  }
`)

export const NgungMuaKinhDoanhMutation = graphql(`
  mutation NgungMuaKinhDoanh($input: NgungMuaKinhDoanhInput!) {
    ngungMuaKinhDoanh(input: $input) { ketQua { ...MuaKinhDoanhFields } loi { ... on LoiNghiepVu { ma message chiTiet } } }
  }
`)

export const LuuKeHoachCongSuatMutation = graphql(`
  mutation LuuKeHoachCongSuat($input: LuuKeHoachCongSuatInput!) {
    luuKeHoachCongSuat(input: $input) { ketQua loi { ... on LoiNghiepVu { ma message chiTiet } } }
  }
`)

export const ImportKeHoachCongSuatMutation = graphql(`
  mutation ImportKeHoachCongSuat($input: ImportKeHoachCongSuatInput!) {
    importKeHoachCongSuat(input: $input) {
      ketQua { soDongHopLe soDongLoi loi { dong cot ma } }
      loi { ... on LoiNghiepVu { ma message chiTiet } }
    }
  }
`)

export const LuuDinhMucNangSuatMutation = graphql(`
  mutation LuuDinhMucNangSuat($input: LuuDinhMucNangSuatInput!) {
    luuDinhMucNangSuat(input: $input) { ketQua { ...DinhMucNangSuatFields } loi { ... on LoiNghiepVu { ma message chiTiet } } }
  }
`)

export const ApDungDeXuatDinhBienMutation = graphql(`
  mutation ApDungDeXuatDinhBien($input: ApDungDeXuatDinhBienInput!) {
    apDungDeXuatDinhBien(input: $input) { ketQua { id } loi { ... on LoiNghiepVu { ma message chiTiet } } }
  }
`)
