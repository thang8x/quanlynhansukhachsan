import { graphql } from '@/graphql/generated'

/** Cấu hình nghỉ phép – đợt 4A (module-4/04 §2, §3). */

export const LoaiNghiPhepFields = graphql(`
  fragment LoaiNghiPhepFields on LoaiNghiPhep {
    id
    ma
    ten
    nhom
    traLuong
    quyTru
    donViToiThieu
    gioiHanNgay
    cachDemNgay
    canGiayTo
    nguongCap2Ngay
    thuTu
    dangSuDung
    daSuDung
    rowVersion
  }
`)

export const NgayLeFields = graphql(`
  fragment NgayLeFields on NgayLe {
    id
    ngay
    ten
    loai
    daChot
    goiYNgayNghiBu
    rowVersion
  }
`)

export const DanhSachLoaiNghiQuery = graphql(`
  query DanhSachLoaiNghi($baoGomNgung: Boolean!) {
    danhSachLoaiNghi(baoGomNgung: $baoGomNgung) {
      ...LoaiNghiPhepFields
    }
  }
`)

export const DanhSachNgayLeQuery = graphql(`
  query DanhSachNgayLe($nam: Int!) {
    danhSachNgayLe(nam: $nam) {
      ...NgayLeFields
    }
  }
`)

export const DanhSachDinhMucPhepQuery = graphql(`
  query DanhSachDinhMucPhep {
    danhSachDinhMucPhep {
      chucDanhId
      ma
      ten
      boPhanId
      tenBoPhan
      soNgayPhepNamCoBan
      dangHoatDong
    }
  }
`)

export const LichNghiTuanNhanVienQuery = graphql(`
  query LichNghiTuanNhanVien($boPhanId: Int, $tuNgay: LocalDate!, $denNgay: LocalDate!) {
    lichNghiTuanNhanVien(boPhanId: $boPhanId, tuNgay: $tuNgay, denNgay: $denNgay) {
      nhanVienId
      maNhanVien
      hoTen
      boPhanId
      ngay {
        ngay
        loai
        daKhaiBao
        daChot
      }
    }
  }
`)

export const TaoLoaiNghiMutation = graphql(`
  mutation TaoLoaiNghi($input: TaoLoaiNghiInput!) {
    taoLoaiNghi(input: $input) {
      ketQua { ...LoaiNghiPhepFields }
      loi { ... on LoiNghiepVu { ma message } }
    }
  }
`)

export const CapNhatLoaiNghiMutation = graphql(`
  mutation CapNhatLoaiNghi($input: CapNhatLoaiNghiInput!) {
    capNhatLoaiNghi(input: $input) {
      ketQua { ...LoaiNghiPhepFields }
      loi { ... on LoiNghiepVu { ma message } }
    }
  }
`)

export const NgungLoaiNghiMutation = graphql(`
  mutation NgungLoaiNghi($input: NgungLoaiNghiInput!) {
    ngungLoaiNghi(input: $input) {
      ketQua { ...LoaiNghiPhepFields }
      loi { ... on LoiNghiepVu { ma message } }
    }
  }
`)

export const TaoNgayLeMutation = graphql(`
  mutation TaoNgayLe($input: TaoNgayLeInput!) {
    taoNgayLe(input: $input) {
      ketQua { canhBao ngayLe { ...NgayLeFields } }
      loi { ... on LoiNghiepVu { ma message } }
    }
  }
`)

export const CapNhatNgayLeMutation = graphql(`
  mutation CapNhatNgayLe($input: CapNhatNgayLeInput!) {
    capNhatNgayLe(input: $input) {
      ketQua { canhBao ngayLe { ...NgayLeFields } }
      loi { ... on LoiNghiepVu { ma message } }
    }
  }
`)

export const XoaNgayLeMutation = graphql(`
  mutation XoaNgayLe($input: XoaNgayLeInput!) {
    xoaNgayLe(input: $input) {
      ketQua
      loi { ... on LoiNghiepVu { ma message } }
    }
  }
`)

export const CapNhatDinhMucPhepMutation = graphql(`
  mutation CapNhatDinhMucPhep($input: CapNhatDinhMucPhepInput!) {
    capNhatDinhMucPhep(input: $input) {
      ketQua { chucDanhId soNgayPhepNamCoBan }
      loi { ... on LoiNghiepVu { ma message } }
    }
  }
`)

export const KhaiBaoNgayNghiTuanMutation = graphql(`
  mutation KhaiBaoNgayNghiTuan($input: KhaiBaoNgayNghiTuanInput!) {
    khaiBaoNgayNghiTuan(input: $input) {
      ketQua { nhanVienId }
      loi { ... on LoiNghiepVu { ma message } }
    }
  }
`)
