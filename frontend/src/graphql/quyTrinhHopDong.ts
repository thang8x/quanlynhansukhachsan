import { graphql } from '@/graphql/generated'

/** Quy trình duyệt HĐ – đợt 3B (module-3/04 §3, analyze/quy-trinh-duyet-hop-dong). Payload trả HĐ chi tiết để cập nhật cache. */

export const TrinhDuyetHopDongMutation = graphql(`
  mutation TrinhDuyetHopDong($input: TrinhDuyetHopDongInput!) {
    trinhDuyetHopDong(input: $input) {
      ketQua {
        ...HopDongChiTietFields
      }
      loi {
        ... on LoiNghiepVu {
          ma
          message
        }
      }
    }
  }
`)

export const DuyetHopDongMutation = graphql(`
  mutation DuyetHopDong($input: DuyetHopDongInput!) {
    duyetHopDong(input: $input) {
      ketQua {
        ...HopDongChiTietFields
      }
      loi {
        ... on LoiNghiepVu {
          ma
          message
        }
      }
    }
  }
`)

export const TraLaiHopDongMutation = graphql(`
  mutation TraLaiHopDong($input: TraLaiHopDongInput!) {
    traLaiHopDong(input: $input) {
      ketQua {
        ...HopDongChiTietFields
      }
      loi {
        ... on LoiNghiepVu {
          ma
          message
        }
      }
    }
  }
`)

export const ThuHoiHopDongMutation = graphql(`
  mutation ThuHoiHopDong($input: ThuHoiHopDongInput!) {
    thuHoiHopDong(input: $input) {
      ketQua {
        ...HopDongChiTietFields
      }
      loi {
        ... on LoiNghiepVu {
          ma
          message
        }
      }
    }
  }
`)

export const HuyHopDongMutation = graphql(`
  mutation HuyHopDong($input: HuyHopDongInput!) {
    huyHopDong(input: $input) {
      ketQua {
        ...HopDongChiTietFields
      }
      loi {
        ... on LoiNghiepVu {
          ma
          message
        }
      }
    }
  }
`)
