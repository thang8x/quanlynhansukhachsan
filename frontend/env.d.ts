/// <reference types="vite/client" />

interface ImportMetaEnv {
  /** Endpoint GraphQL; mặc định `/graphql` (đi qua proxy Vite khi dev). */
  readonly VITE_GRAPHQL_URL?: string
  /** Tiền tố cho URL tải tệp `/tep/...` do backend trả về; Production trên SWA đặt `/api`, dev để trống. */
  readonly VITE_API_PREFIX?: string
  /** Tên khách sạn hiển thị trên giao diện. */
  readonly VITE_TEN_KHACH_SAN?: string
  /** `true` ⇒ ẩn hẳn các mục menu "Sắp có" (dùng khi demo cho khách). */
  readonly VITE_AN_MUC_SAP_CO?: string
}

interface ImportMeta {
  readonly env: ImportMetaEnv
}
