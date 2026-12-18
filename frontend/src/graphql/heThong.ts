import { graphql } from '@/graphql/generated'

export const PhienBanHeThongQuery = graphql(`
  query PhienBanHeThong {
    phienBanHeThong {
      tenUngDung
      phienBan
      moiTruong
      thoiGianMayChu
    }
  }
`)
