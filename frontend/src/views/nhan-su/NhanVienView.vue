<script setup lang="ts">
import { computed } from 'vue'
import { useRouter } from 'vue-router'
import { FileSpreadsheet, Plus } from 'lucide-vue-next'
import { WinButton, WinInfoBar } from '@/components/ui'
import BangNhanVien from '@/components/nhan-vien/BangNhanVien.vue'
import BoLocNhanVien from '@/components/nhan-vien/BoLocNhanVien.vue'
import { useDanhSachNhanVien } from '@/composables/useDanhSachNhanVien'
import { useQuyen } from '@/composables/useQuyen'
import { useXacThucStore } from '@/stores/useXacThucStore'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { chuanHoaLoi } from '@/utils/loi'
import type { NhanVienDongFieldsFragment } from '@/graphql/generated/graphql'

/** Danh sách nhân viên theo phạm vi (F2B.1 – module-2/05 §3.2). */
const router = useRouter()
const xacThuc = useXacThucStore()
const thongBao = useThongBaoStore()
const { coQuyen, phamVi } = useQuyen()

const ds = useDanhSachNhanVien()
const { boLoc, tuKhoa, sort, kichThuoc, trang, danhSach, tongSo, coTrangSau, loading, error, dangXuat } = ds

const duocTao = computed(() => coQuyen('NHAN_VIEN.TAO'))
/** FR-PV-03: phạm vi bộ phận nhưng tài khoản chưa liên kết hồ sơ ⇒ danh sách rỗng, giải thích lý do. */
const chuaLienKet = computed(() => xacThuc.nguoiDung?.nhanVienId == null && phamVi('NHAN_VIEN.XEM') === 'BO_PHAN')
const loiTai = computed(() => (error.value ? chuanHoaLoi(error.value).message : null))

function mo(nv: NhanVienDongFieldsFragment): void {
  void router.push({ name: 'nhan-su.nhan-vien.chi-tiet', params: { id: nv.id } })
}

async function xuat(): Promise<void> {
  try {
    await ds.xuatExcel()
    thongBao.thanhCong('Đã xuất danh sách nhân viên')
  } catch (e) {
    thongBao.loi('Không xuất được danh sách', chuanHoaLoi(e).message)
  }
}
</script>

<template>
  <div class="flex flex-col gap-4">
    <div class="flex flex-wrap items-center justify-end gap-2">
      <WinButton :icon="FileSpreadsheet" :loading="dangXuat" :disabled="tongSo === 0" @click="xuat">Xuất Excel</WinButton>
      <WinButton v-if="duocTao" variant="accent" :icon="Plus" @click="router.push({ name: 'nhan-su.nhan-vien.tao' })">
        Thêm nhân viên
      </WinButton>
    </div>

    <WinInfoBar
      v-if="chuaLienKet"
      severity="warning"
      title="Tài khoản chưa liên kết hồ sơ nhân viên"
      message="Phạm vi của bạn là theo bộ phận nhưng tài khoản chưa gắn với hồ sơ nào nên không xác định được bộ phận. Liên hệ phòng Nhân sự để liên kết."
    />
    <WinInfoBar v-if="loiTai" severity="error" title="Không tải được danh sách" :message="loiTai" />

    <BangNhanVien
      v-model:sort="sort"
      v-model:kich-thuoc="kichThuoc"
      :rows="danhSach"
      :loading="loading"
      :tong-so="tongSo"
      :trang="trang"
      :co-trang-sau="coTrangSau"
      @mo="mo"
      @trang-sau="ds.trangSau"
      @trang-truoc="ds.trangTruoc"
    >
      <template #toolbar>
        <BoLocNhanVien v-model="boLoc" v-model:tu-khoa="tuKhoa" @xoa-bo-loc="ds.xoaBoLoc" />
      </template>
    </BangNhanVien>
  </div>
</template>
