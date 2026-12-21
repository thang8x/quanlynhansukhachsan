import { graphql } from '@/graphql/generated'

/** Hồ sơ nhân viên – đọc (module-2/04 §5). Ghi ở `nhanVienGhi.ts`. */

export const NhanVienDongFields = graphql(`
  fragment NhanVienDongFields on NhanVien {
    id
    maNhanVien
    hoTen
    gioiTinh
    anhDaiDienUrl
    ngayVaoLam
    trangThai
    nhomLaoDong
    soDienThoai
    boPhan {
      id
      ten
    }
    chucDanh {
      id
      ten
    }
  }
`)

export const NhanVienChiTietFields = graphql(`
  fragment NhanVienChiTietFields on NhanVien {
    ...NhanVienDongFields
    rowVersion
    ngaySinh
    tinhTrangHonNhan
    quocTichId
    danTocId
    tonGiaoId
    trinhDoHocVanId
    noiSinhTinhThanhId
    noiSinhChiTiet
    queQuanTinhThanhId
    queQuanChiTiet
    quocTich { id ten }
    danToc { id ten }
    tonGiao { id ten }
    trinhDoHocVan { id ten }
    noiSinhTinhThanh { id ten conHieuLuc sapNhapVao { id ten } }
    queQuanTinhThanh { id ten conHieuLuc sapNhapVao { id ten } }
    soCCCD
    ngayCapCCCD
    noiCapCCCD
    maSoThue
    maSoBHXH
    noiKCBMa
    noiKCBTen
    ngayThamGiaBHXH
    trangThaiBaoHiem
    tinhTrangCuTru
    laDoanVienCongDoan
    email
    diaChiThuongTru
    diaChiTamTru
    lienHeKhanCapTen
    lienHeKhanCapSdt
    nganHangId
    nganHang { id ten tenVietTat }
    chiNhanhNganHang
    soTaiKhoan
    chuTaiKhoan
    boPhanId
    chucDanhId
    capBacId
    capBac { id ten bac }
    quanLyTrucTiepId
    quanLyTrucTiep { id maNhanVien hoTen }
    loaiHinhLamViec
    ngayNghiViec
    lyDoNghiViec { id ten }
    ghiChuNghiViec
    duocSuaTruongCongViec
    daCheThongTinNhayCam
  }
`)

export const NguoiPhuThuocFields = graphql(`
  fragment NguoiPhuThuocFields on NguoiPhuThuoc {
    id
    nhanVienId
    hoTen
    quanHeId
    quanHe { id ten }
    ngaySinh
    maSoThue
    soCCCD
    giamTruTuNgay
    giamTruDenNgay
    trangThaiDangKy
    rowVersion
  }
`)

export const ChungChiFields = graphql(`
  fragment ChungChiFields on ChungChi {
    id
    nhanVienId
    loai
    ten
    soHieu
    noiCap
    ngayCap
    ngayHetHan
    soNgayConLai
    rowVersion
  }
`)

export const TaiLieuFields = graphql(`
  fragment TaiLieuFields on TaiLieu {
    id
    nhanVienId
    loai
    tenFile
    kichThuoc
    kieuNoiDung
    moTa
    duongDanTai
    ngayTao
    nguoiTao
  }
`)

export const DanhSachNhanVienQuery = graphql(`
  query DanhSachNhanVien(
    $first: Int
    $after: String
    $where: NhanVienFilterInput
    $order: [NhanVienSortInput!]
    $timKiem: String
    $boPhanId: Int
    $gomBoPhanCon: Boolean! = true
  ) {
    danhSachNhanVien(
      first: $first
      after: $after
      where: $where
      order: $order
      timKiem: $timKiem
      boPhanId: $boPhanId
      gomBoPhanCon: $gomBoPhanCon
    ) {
      totalCount
      pageInfo {
        hasNextPage
        endCursor
      }
      nodes {
        ...NhanVienDongFields
      }
    }
  }
`)

export const ChiTietNhanVienQuery = graphql(`
  query ChiTietNhanVien($id: Int!) {
    chiTietNhanVien(id: $id) {
      ...NhanVienChiTietFields
      nguoiPhuThuoc { ...NguoiPhuThuocFields }
      chungChi { ...ChungChiFields }
      taiLieu { ...TaiLieuFields }
    }
  }
`)

export const HoSoCuaToiQuery = graphql(`
  query HoSoCuaToi {
    hoSoCuaToi {
      ...NhanVienChiTietFields
      nguoiPhuThuoc { ...NguoiPhuThuocFields }
      chungChi { ...ChungChiFields }
    }
  }
`)

export const LichSuCongTacQuery = graphql(`
  query LichSuCongTac($nhanVienId: Int!) {
    lichSuCongTac(nhanVienId: $nhanVienId) {
      id
      loaiThayDoi
      ngayHieuLuc
      quyetDinhId
      soQuyetDinh
      boPhanCu
      boPhanMoi
      chucDanhCu
      chucDanhMoi
      capBacCu
      capBacMoi
      nhomLaoDongCu
      nhomLaoDongMoi
      ghiChu
    }
  }
`)

export const ChungChiSapHetHanQuery = graphql(`
  query ChungChiSapHetHan($soNgay: Int) {
    chungChiSapHetHan(soNgay: $soNgay) {
      soNgayConLai
      daHetHan
      chungChi { ...ChungChiFields }
      nhanVien { id maNhanVien hoTen tenBoPhan }
    }
  }
`)

export const XuatDanhSachNhanVienQuery = graphql(`
  query XuatDanhSachNhanVien(
    $timKiem: String
    $boPhanId: Int
    $trangThai: [TrangThaiNhanVien!]
    $nhomLaoDong: NhomLaoDong
    $chucDanhId: Int
    $loaiHinhLamViec: LoaiHinhLamViec
  ) {
    xuatDanhSachNhanVien(
      timKiem: $timKiem
      boPhanId: $boPhanId
      trangThai: $trangThai
      nhomLaoDong: $nhomLaoDong
      chucDanhId: $chucDanhId
      loaiHinhLamViec: $loaiHinhLamViec
    ) {
      duongDanTai
      tenFile
    }
  }
`)
