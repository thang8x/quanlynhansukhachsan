/**
 * Type khớp 100% GraphQL schema – SINH TỰ ĐỘNG bằng `npm run codegen`, không viết tay.
 * File này chỉ re-export các type nghiệp vụ hay dùng để import gọn: `import type { NhomGiaoDien } from '@/types/graphql'`.
 */
export type {
  NhomGiaoDien,
  ThongTinNguoiDungFieldsFragment as ThongTinNguoiDung,
  KetQuaDangNhapFieldsFragment as KetQuaDangNhap,
} from '@/graphql/generated/graphql'
