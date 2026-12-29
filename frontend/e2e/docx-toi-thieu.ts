/**
 * Sinh tệp .docx tối giản (zip không nén) cho E2E tải mẫu văn bản – tránh commit tệp nhị phân vào `e2e/`.
 * Mỗi phần tử `doanVan` là một đoạn văn bản (có thể chứa trường trộn dạng {{Nhom.Truong}}).
 */
const CONTENT_TYPES = '<?xml version="1.0" encoding="UTF-8" standalone="yes"?>'
  + '<Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types">'
  + '<Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/>'
  + '<Default Extension="xml" ContentType="application/xml"/>'
  + '<Override PartName="/word/document.xml" '
  + 'ContentType="application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml"/></Types>'

const RELS = '<?xml version="1.0" encoding="UTF-8" standalone="yes"?>'
  + '<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">'
  + '<Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" '
  + 'Target="word/document.xml"/></Relationships>'

const thoat = (s: string): string => s.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;')

function taiLieu(doanVan: readonly string[]): string {
  const than = doanVan.map((d) => `<w:p><w:r><w:t xml:space="preserve">${thoat(d)}</w:t></w:r></w:p>`).join('')
  return '<?xml version="1.0" encoding="UTF-8" standalone="yes"?>'
    + '<w:document xmlns:w="http://schemas.openxmlformats.org/wordprocessingml/2006/main">'
    + `<w:body>${than}<w:sectPr/></w:body></w:document>`
}

const BANG_CRC = (() => {
  const bang = new Uint32Array(256)
  for (let n = 0; n < 256; n++) {
    let c = n
    for (let k = 0; k < 8; k++) c = c & 1 ? 0xedb88320 ^ (c >>> 1) : c >>> 1
    bang[n] = c >>> 0
  }
  return bang
})()

function crc32(du: Buffer): number {
  let c = 0xffffffff
  for (const b of du) c = BANG_CRC[(c ^ b) & 0xff] ^ (c >>> 8)
  return (c ^ 0xffffffff) >>> 0
}

/** Zip phương thức "stored" (0) – đủ cho OpenXML SDK đọc. */
export function nenZip(tep: ReadonlyArray<{ ten: string; noiDung: string }>): Buffer {
  const cucBo: Buffer[] = []
  const trungTam: Buffer[] = []
  let viTri = 0
  for (const t of tep) {
    const ten = Buffer.from(t.ten, 'utf8')
    const du = Buffer.from(t.noiDung, 'utf8')
    const crc = crc32(du)
    const dau = Buffer.alloc(30)
    dau.writeUInt32LE(0x04034b50, 0); dau.writeUInt16LE(20, 4); dau.writeUInt16LE(0x0800, 6)
    dau.writeUInt32LE(crc, 14); dau.writeUInt32LE(du.length, 18); dau.writeUInt32LE(du.length, 22)
    dau.writeUInt16LE(ten.length, 26)
    cucBo.push(dau, ten, du)
    const tt = Buffer.alloc(46)
    tt.writeUInt32LE(0x02014b50, 0); tt.writeUInt16LE(20, 4); tt.writeUInt16LE(20, 6); tt.writeUInt16LE(0x0800, 8)
    tt.writeUInt32LE(crc, 16); tt.writeUInt32LE(du.length, 20); tt.writeUInt32LE(du.length, 24)
    tt.writeUInt16LE(ten.length, 28); tt.writeUInt32LE(viTri, 42)
    trungTam.push(tt, ten)
    viTri += dau.length + ten.length + du.length
  }
  const kichThuocTT = trungTam.reduce((s, b) => s + b.length, 0)
  const ket = Buffer.alloc(22)
  ket.writeUInt32LE(0x06054b50, 0); ket.writeUInt16LE(tep.length, 8); ket.writeUInt16LE(tep.length, 10)
  ket.writeUInt32LE(kichThuocTT, 12); ket.writeUInt32LE(viTri, 16)
  return Buffer.concat([...cucBo, ...trungTam, ket])
}

export const MIME_DOCX = 'application/vnd.openxmlformats-officedocument.wordprocessingml.document'

export function taoDocx(doanVan: readonly string[]): Buffer {
  return nenZip([
    { ten: '[Content_Types].xml', noiDung: CONTENT_TYPES },
    { ten: '_rels/.rels', noiDung: RELS },
    { ten: 'word/document.xml', noiDung: taiLieu(doanVan) },
  ])
}
