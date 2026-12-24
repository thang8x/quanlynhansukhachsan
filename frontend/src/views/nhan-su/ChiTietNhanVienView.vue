<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { ArrowLeft, ArrowRightLeft, BadgeCheck, FileSignature, FolderOpen, History, LogOut, ShieldAlert, UserRound, Users } from 'lucide-vue-next'
import { WinButton, WinEmptyState, WinInfoBar, WinSkeleton, WinTabs } from '@/components/ui'
import DauTrangNhanVien from '@/components/nhan-vien/DauTrangNhanVien.vue'
import TabHopDongNhanVien from '@/components/hop-dong/TabHopDongNhanVien.vue'
import TabChucVuNhanVien from '@/components/nhan-vien/TabChucVuNhanVien.vue'
import DrawerCongTacNhanVien from '@/components/quyet-dinh/DrawerCongTacNhanVien.vue'
import TabChungChi from '@/components/nhan-vien/TabChungChi.vue'
import TabHoSoNhanVien from '@/components/nhan-vien/TabHoSoNhanVien.vue'
import TabLichSuCongTac from '@/components/nhan-vien/TabLichSuCongTac.vue'
import TabNguoiPhuThuoc from '@/components/nhan-vien/TabNguoiPhuThuoc.vue'
import TabTaiLieu from '@/components/nhan-vien/TabTaiLieu.vue'
import { useChiTietNhanVien } from '@/composables/useNhanVien'
import { useQuyen } from '@/composables/useQuyen'
import type { TheTab } from '@/types/ui'
import { chuanHoaLoi } from '@/utils/loi'

/** Chi tiết hồ sơ NV (F2B.2 – module-2/05 §3.3). Phạm vi xem do backend kiểm (KHONG_DU_QUYEN). */
const props = defineProps<{ id: number }>()
const router = useRouter()
const { coQuyen } = useQuyen()

const { nhanVien, loading, error, refetch } = useChiTietNhanVien(() => props.id)
const loi = computed(() => (error.value ? chuanHoaLoi(error.value) : null))

/** Phạm vi cá nhân không sửa qua màn này (TRUONG_KHONG_DUOC_TU_SUA) – tự sửa ở "Hồ sơ của tôi". */
const duocSua = computed(() => coQuyen('NHAN_VIEN.SUA', 'BO_PHAN'))
const nhayCamBiChe = computed(() => nhanVien.value?.daCheThongTinNhayCam ?? true)

// F2D.2 – điều chuyển / nghỉ việc / bổ nhiệm qua quyết định.
const { t } = useI18n()
const duocLapQd = computed(() => coQuyen('QUYET_DINH.QUAN_LY') && nhanVien.value?.trangThai !== 'DA_NGHI_VIEC')
const tomTat = computed(() => {
  const nv = nhanVien.value
  return nv ? { id: nv.id, hoTen: nv.hoTen, maNhanVien: nv.maNhanVien, tenBoPhan: nv.boPhan.ten } : null
})
const moCongTac = ref(false)
const cheDoCongTac = ref<'dieu-chuyen' | 'nghi-viec'>('dieu-chuyen')
function moDrawerCongTac(cheDo: 'dieu-chuyen' | 'nghi-viec'): void {
  cheDoCongTac.value = cheDo
  moCongTac.value = true
}
function denQuyetDinh(id: number): void {
  void router.push({ name: 'nhan-su.quyet-dinh.chi-tiet', params: { id } })
}

const tab = ref('ho-so')
const tabs = computed<TheTab[]>(() => {
  const nv = nhanVien.value
  return [
    { key: 'ho-so', label: 'Hồ sơ', icon: UserRound },
    { key: 'nguoi-phu-thuoc', label: 'Người phụ thuộc', icon: Users, badge: nv?.nguoiPhuThuoc.length || undefined },
    { key: 'chung-chi', label: 'Chứng chỉ', icon: BadgeCheck, badge: nv?.chungChi.length || undefined },
    { key: 'tai-lieu', label: 'Tài liệu', icon: FolderOpen, badge: nv?.taiLieu.length || undefined },
    { key: 'lich-su', label: 'Lịch sử công tác', icon: History },
    { key: 'chuc-vu', label: 'Chức vụ', icon: ShieldAlert },
    { key: 'hop-dong', label: 'Hợp đồng', icon: FileSignature },
  ]
})

function quayLai(): void {
  if (window.history.state?.back) router.back()
  else void router.push({ name: 'nhan-su.nhan-vien' })
}
</script>

<template>
  <div class="flex flex-col gap-4">
    <div>
      <WinButton variant="subtle" size="sm" :icon="ArrowLeft" @click="quayLai">Danh sách nhân viên</WinButton>
    </div>

    <WinEmptyState
      v-if="loi?.ma === 'KHONG_DU_QUYEN'"
      :icon="ShieldAlert"
      title="Không xem được hồ sơ này"
      description="Hồ sơ nằm ngoài phạm vi dữ liệu của bạn."
    />
    <WinInfoBar v-else-if="loi && !nhanVien" severity="error" title="Không tải được hồ sơ" :message="loi.message" />

    <template v-else-if="!nhanVien">
      <WinSkeleton v-if="loading" class="h-28 w-full" />
      <WinEmptyState v-else title="Không tìm thấy nhân viên" description="Hồ sơ không tồn tại hoặc đã bị xóa." />
    </template>

    <template v-else>
      <DauTrangNhanVien :nhan-vien="nhanVien" :duoc-doi-anh="duocSua">
        <template v-if="duocLapQd" #hanh-dong>
          <div class="flex flex-wrap gap-2 self-start">
            <WinButton :icon="ArrowRightLeft" @click="moDrawerCongTac('dieu-chuyen')">{{ t('quyetDinh.hanhDong.dieuChuyen') }}</WinButton>
            <WinButton variant="subtle" :icon="LogOut" @click="moDrawerCongTac('nghi-viec')">{{ t('quyetDinh.hanhDong.choNghiViec') }}</WinButton>
          </div>
        </template>
      </DauTrangNhanVien>
      <WinTabs v-model="tab" :tabs="tabs" aria-label="Thông tin hồ sơ nhân viên">
        <template #panel-ho-so>
          <TabHoSoNhanVien :nhan-vien="nhanVien" :duoc-sua="duocSua" @tai-lai="refetch()" />
        </template>
        <template #panel-nguoi-phu-thuoc>
          <TabNguoiPhuThuoc
            :nhan-vien-id="nhanVien.id"
            :danh-sach="nhanVien.nguoiPhuThuoc"
            :duoc-sua="duocSua"
            :duoc-sua-chi-tiet="duocSua && !nhayCamBiChe"
          />
        </template>
        <template #panel-chung-chi>
          <TabChungChi :nhan-vien-id="nhanVien.id" :danh-sach="nhanVien.chungChi" :duoc-sua="duocSua" />
        </template>
        <template #panel-tai-lieu>
          <TabTaiLieu :nhan-vien-id="nhanVien.id" :danh-sach="nhanVien.taiLieu" :duoc-sua="duocSua" />
        </template>
        <template #panel-lich-su>
          <TabLichSuCongTac :nhan-vien-id="nhanVien.id" />
        </template>
        <template #panel-chuc-vu>
          <TabChucVuNhanVien v-if="tomTat" :nhan-vien="tomTat" :duoc-lap-qd="duocLapQd" />
        </template>
        <template #panel-hop-dong>
          <TabHopDongNhanVien :nhan-vien-id="nhanVien.id" />
        </template>
      </WinTabs>
      <DrawerCongTacNhanVien v-if="tomTat" v-model:open="moCongTac" :nhan-vien="tomTat" :che-do="cheDoCongTac" @da-tao="denQuyetDinh" />
    </template>
  </div>
</template>
