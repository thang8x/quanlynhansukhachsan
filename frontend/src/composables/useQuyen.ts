import type { PhamViDuLieu } from '@/graphql/generated/graphql'
import { useXacThucStore } from '@/stores/useXacThucStore'
import { coQuyen as coQuyenThuan, phamViCuaQuyen, thoaMan as thoaManThuan, type DieuKienTruyCap } from '@/utils/quyen'

/** Kiểm tra quyền trong component (reactive theo người dùng hiện tại). Router guard dùng `utils/quyen` trực tiếp. */
export function useQuyen() {
  const xacThuc = useXacThucStore()
  return {
    coQuyen: (ma: string, toiThieu?: PhamViDuLieu) => coQuyenThuan(xacThuc.nguoiDung, ma, toiThieu),
    phamVi: (ma: string) => phamViCuaQuyen(xacThuc.nguoiDung, ma),
    thoaMan: (dieuKien: DieuKienTruyCap | undefined) => thoaManThuan(dieuKien, xacThuc.nguoiDung),
  }
}
