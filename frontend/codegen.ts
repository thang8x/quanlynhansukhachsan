import type { CodegenConfig } from '@graphql-codegen/cli'

/**
 * Sinh type + TypedDocumentNode từ schema backend.
 * Chạy lại sau mỗi lần backend xuất schema mới: `npm run codegen`.
 */
const config: CodegenConfig = {
  schema: '../backend/schema.graphql',
  documents: ['src/**/*.{ts,vue}', '!src/graphql/generated/**'],
  ignoreNoDocuments: true,
  generates: {
    'src/graphql/generated/': {
      preset: 'client',
      presetConfig: { fragmentMasking: false },
      config: {
        useTypeImports: true,
        enumsAsTypes: true,
        avoidOptionals: { field: true, inputValue: false, object: true, defaultValue: false },
        // Khớp kiểu scalar HotChocolate (backend/README.md – Quy ước kiểu dữ liệu)
        scalars: {
          DateTime: { input: 'string', output: 'string' }, // ISO-8601 UTC
          LocalDate: { input: 'string', output: 'string' }, // yyyy-MM-dd
          LocalTime: { input: 'string', output: 'string' }, // HH:mm:ss
          Decimal: { input: 'number', output: 'number' },
          Long: { input: 'number', output: 'number' }, // Id nhật ký (bigint) – luôn < 2^53
          Upload: { input: 'File', output: 'never' }, // multipart (createUploadLink)
        },
      },
    },
  },
}

export default config
