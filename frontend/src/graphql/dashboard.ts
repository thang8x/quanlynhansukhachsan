import { graphql } from '@/graphql/generated'

/*
 * Dashboard: MỖI KHỐI MỘT QUERY (quyết định D7) – lỗi/chậm một khối không ảnh hưởng khối khác.
 * `TongQuanDashboard` là singleton trong cache (typePolicies ở plugins/apollo.ts) nên các query gộp an toàn.
 */

export const DashboardPhamViQuery = graphql(`
  query DashboardPhamVi {
    tongQuanDashboard {
      phamVi
      nhomGiaoDien
    }
  }
`)

export const DashboardKpiQuery = graphql(`
  query DashboardKpi {
    tongQuanDashboard {
      kpiNhanSu {
        daTrienKhai
        tongNhanVienDangLam
        nhanVienMoiTrongThang
        nghiViecTrongThang
        tyLeNghiViec
        dangThuViec
        theoBoPhan {
          ten
          soLuong
        }
        theoNhomLaoDong {
          ten
          soLuong
        }
      }
      theCaNhan {
        daTrienKhai
        boPhan
        chucDanh
        ngayVaoLam
        soNgayPhepConLai
        soGioNghiBuConLai
        soGioNghiBuSapHetHan
      }
    }
  }
`)

export const DashboardCanhBaoQuery = graphql(`
  query DashboardCanhBao {
    tongQuanDashboard {
      canhBaoHopDong {
        daTrienKhai
        soNgayCanhBao
        danhSach {
          loai
          mucDo
          nhanVienId
          hoTen
          boPhan
          noiDung
          ngayHetHan
          hopDongId
        }
      }
    }
  }
`)

export const DashboardHangChoQuery = graphql(`
  query DashboardHangCho {
    tongQuanDashboard {
      hangChoDuyet {
        daTrienKhai
        cheDo
        tongSo
        theoLoai {
          loai
          soLuong
        }
        danhSach {
          id
          loai
          tieuDe
          nguoiGui
          ngayGui
          hanDuyet
          trangThai
        }
      }
    }
  }
`)

/** Khối W7010 cho HR (đợt 4B): kỳ phép năm quá hạn tồn mà chưa chốt tồn; null khi thiếu quyền PHEP.QUAN_LY. */
export const DashboardCanhBaoKyPhepQuery = graphql(`
  query DashboardCanhBaoKyPhep {
    tongQuanDashboard {
      canhBaoKyPhep {
        nam
        hanTon
        trangThai
        ma
      }
    }
  }
`)
