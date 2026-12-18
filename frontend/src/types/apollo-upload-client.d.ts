/** Khai báo tối thiểu cho apollo-upload-client v18 (gói chỉ có JSDoc, không kèm .d.ts). */
declare module 'apollo-upload-client/createUploadLink.mjs' {
  import type { ApolloLink, HttpOptions } from '@apollo/client/core'

  export default function createUploadLink(options?: HttpOptions): ApolloLink
}
