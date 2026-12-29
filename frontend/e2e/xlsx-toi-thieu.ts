import { nenZip } from './docx-toi-thieu'

/**
 * Sinh tệp .xlsx tối giản (zip stored, ô `inlineStr`) cho E2E import – đủ cho `XlsxDocDonGian` của backend,
 * tránh commit tệp nhị phân vào `e2e/`. Dòng đầu là tiêu đề.
 */
const KHAI_BAO = '<?xml version="1.0" encoding="UTF-8" standalone="yes"?>'
const thoat = (s: string): string => s.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;')
const tenCot = (i: number): string => String.fromCharCode(65 + i)

function trang(dong: readonly (readonly string[])[]): string {
  const than = dong.map((d, r) => `<row r="${r + 1}">${d.map((o, c) =>
    `<c r="${tenCot(c)}${r + 1}" t="inlineStr"><is><t xml:space="preserve">${thoat(o)}</t></is></c>`).join('')}</row>`).join('')
  return `${KHAI_BAO}<worksheet xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main"><sheetData>${than}</sheetData></worksheet>`
}

export const MIME_XLSX = 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet'

export function taoXlsx(dong: readonly (readonly string[])[]): Buffer {
  return nenZip([
    { ten: '[Content_Types].xml', noiDung: `${KHAI_BAO}<Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types">`
      + '<Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/>'
      + '<Default Extension="xml" ContentType="application/xml"/>'
      + '<Override PartName="/xl/workbook.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml"/>'
      + '<Override PartName="/xl/worksheets/sheet1.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml"/>'
      + '</Types>' },
    { ten: '_rels/.rels', noiDung: `${KHAI_BAO}<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">`
      + '<Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="xl/workbook.xml"/>'
      + '</Relationships>' },
    { ten: 'xl/workbook.xml', noiDung: `${KHAI_BAO}<workbook xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main" `
      + 'xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships">'
      + '<sheets><sheet name="BienDong" sheetId="1" r:id="rId1"/></sheets></workbook>' },
    { ten: 'xl/_rels/workbook.xml.rels', noiDung: `${KHAI_BAO}<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">`
      + '<Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet" Target="worksheets/sheet1.xml"/>'
      + '</Relationships>' },
    { ten: 'xl/worksheets/sheet1.xml', noiDung: trang(dong) },
  ])
}
