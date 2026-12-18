import { z } from 'zod'

/** Thông điệp kiểm tra form mặc định bằng tiếng Việt cho mọi schema zod. */
const thongDiepTiengViet: z.ZodErrorMap = (issue, ctx) => {
  switch (issue.code) {
    case z.ZodIssueCode.invalid_type:
      return { message: issue.received === 'undefined' || issue.received === 'null' ? 'Trường này là bắt buộc' : 'Giá trị không hợp lệ' }
    case z.ZodIssueCode.too_small:
      if (issue.type === 'string') {
        return { message: issue.minimum === 1 ? 'Trường này là bắt buộc' : `Tối thiểu ${String(issue.minimum)} ký tự` }
      }
      return { message: `Giá trị tối thiểu là ${String(issue.minimum)}` }
    case z.ZodIssueCode.too_big:
      return { message: issue.type === 'string' ? `Tối đa ${String(issue.maximum)} ký tự` : `Giá trị tối đa là ${String(issue.maximum)}` }
    case z.ZodIssueCode.invalid_string:
      if (issue.validation === 'email') return { message: 'Email không hợp lệ' }
      return { message: 'Định dạng không hợp lệ' }
    default:
      return { message: ctx.defaultError }
  }
}

export function caiDatZod(): void {
  z.setErrorMap(thongDiepTiengViet)
}
