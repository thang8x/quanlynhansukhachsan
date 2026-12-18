import { ApolloClient, InMemoryCache, Observable, from, type FetchResult } from '@apollo/client/core'
import { setContext } from '@apollo/client/link/context'
import { onError } from '@apollo/client/link/error'
import createUploadLink from 'apollo-upload-client/createUploadLink.mjs'

/** Hàm trả access token hiện tại (chỉ giữ trong bộ nhớ – store xác thực đăng ký). */
export type NguonAccessToken = () => string | null
/** Làm mới token; trả `true` nếu đã có access token mới. Store xác thực đăng ký (tránh phụ thuộc vòng). */
export type HamLamMoiToken = () => Promise<boolean>

let layAccessToken: NguonAccessToken = () => null
let lamMoiToken: HamLamMoiToken = () => Promise.resolve(false)

/** Store xác thực gọi hàm này để Apollo gắn header `Authorization` cho mọi request. */
export function dangKyNguonAccessToken(nguon: NguonAccessToken): void {
  layAccessToken = nguon
}

/** Store xác thực đăng ký hàm làm mới token (single-flight, khóa giữa các tab) cho error link. */
export function dangKyLamMoiToken(ham: HamLamMoiToken): void {
  lamMoiToken = ham
}

const MA_CHUA_XAC_THUC = 'AUTH_NOT_AUTHENTICATED'
/** Thao tác không thử làm mới khi gặp lỗi xác thực (tránh vòng lặp). */
const BO_QUA_LAM_MOI = new Set(['DangNhap', 'LamMoiToken', 'DangXuat'])

/**
 * Access token hết hạn giữa chừng ⇒ làm mới một lần rồi gửi lại request.
 * Làm mới thất bại ⇒ trả nguyên lỗi; store đã xóa phiên và App.vue điều hướng về /dang-nhap.
 * `AUTH_NOT_AUTHORIZED` (thiếu quyền) KHÔNG làm mới – để view xử lý.
 */
const errorLink = onError(({ graphQLErrors, operation, forward }) => {
  const hetPhien = graphQLErrors?.some((loi) => loi.extensions?.code === MA_CHUA_XAC_THUC) ?? false
  if (!hetPhien || BO_QUA_LAM_MOI.has(operation.operationName) || operation.getContext().daThuLai === true) return

  return new Observable<FetchResult>((observer) => {
    let dangKy: { unsubscribe: () => void } | undefined
    lamMoiToken()
      .catch(() => false)
      .then((thanhCong) => {
        if (!thanhCong) {
          observer.next({ errors: graphQLErrors })
          observer.complete()
          return
        }
        operation.setContext({ daThuLai: true })
        dangKy = forward(operation).subscribe(observer)
      })
    return () => dangKy?.unsubscribe()
  })
})

const authLink = setContext((_, { headers }: { headers?: Record<string, string> }) => {
  const token = layAccessToken()
  return {
    headers: token ? { ...headers, Authorization: `Bearer ${token}` } : { ...headers },
  }
})

/**
 * Thay HttpLink: request có `File` trong biến ⇒ gửi multipart (scalar `Upload`, D5); còn lại là JSON như cũ.
 * HotChocolate chặn multipart thiếu header `GraphQL-preflight` (chống CSRF) ⇒ luôn gửi kèm.
 */
const httpLink = createUploadLink({
  uri: import.meta.env.VITE_GRAPHQL_URL || '/graphql',
  headers: { 'GraphQL-preflight': '1' },
})

export const apolloClient = new ApolloClient({
  link: from([errorLink, authLink, httpLink]),
  cache: new InMemoryCache({
    typePolicies: {
      // Singleton: 4 query Dashboard (mỗi khối một query) gộp vào cùng một đối tượng trong cache.
      TongQuanDashboard: { keyFields: [], merge: true },
    },
  }),
  defaultOptions: {
    watchQuery: { fetchPolicy: 'cache-and-network' },
  },
})
