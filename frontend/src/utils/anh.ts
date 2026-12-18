/** Cạnh ảnh đại diện sau khi cắt (px) – đủ nét cho avatar 80px trên màn hình mật độ cao. */
export const CANH_ANH_DAI_DIEN = 512

/**
 * Cắt vuông chính giữa và thu nhỏ ảnh đại diện trước khi tải lên (FR-NV-07: "FE cắt vuông").
 * Trả JPEG; trình duyệt không đọc được ảnh ⇒ trả nguyên tệp để backend kiểm định dạng.
 */
export async function catAnhVuong(tep: File, canh = CANH_ANH_DAI_DIEN): Promise<File> {
  let anh: ImageBitmap
  try {
    anh = await createImageBitmap(tep)
  } catch {
    return tep
  }
  const goc = Math.min(anh.width, anh.height)
  const dich = Math.min(goc, canh)
  const canvas = document.createElement('canvas')
  canvas.width = dich
  canvas.height = dich
  const ctx = canvas.getContext('2d')
  if (!ctx) return tep
  ctx.drawImage(anh, (anh.width - goc) / 2, (anh.height - goc) / 2, goc, goc, 0, 0, dich, dich)
  anh.close()

  const blob = await new Promise<Blob | null>((ok) => canvas.toBlob(ok, 'image/jpeg', 0.9))
  if (!blob) return tep
  const ten = tep.name.replace(/\.[^.]+$/, '') || 'anh-dai-dien'
  return new File([blob], `${ten}.jpg`, { type: 'image/jpeg' })
}
