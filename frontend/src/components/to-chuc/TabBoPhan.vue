<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { Network, Search } from 'lucide-vue-next'
import { WinCheckbox, WinDialog, WinEmptyState, WinInfoBar, WinSkeleton, WinTextBox, WinTreeView } from '@/components/ui'
import BoPhanDrawer from '@/components/to-chuc/BoPhanDrawer.vue'
import ChiTietBoPhan from '@/components/to-chuc/ChiTietBoPhan.vue'
import { useCayBoPhan, useLuuToChuc } from '@/composables/useToChuc'
import type { BoPhanFieldsFragment } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { taoCayBoPhan } from '@/utils/cayBoPhan'
import { chuanHoaLoi } from '@/utils/loi'

/** Tab "Bộ phận": cây bên trái, chi tiết bên phải (module-2/05 §3.1). */
const hienDaNgung = ref(false)
const { danhSach, loading, error } = useCayBoPhan(() => !hienDaNgung.value)
const tuKhoa = ref('')
const cay = computed(() => taoCayBoPhan(danhSach.value))

const chonId = ref<number | string | null>(null)
const moRong = ref<(number | string)[]>([])
const dangChon = computed(() => danhSach.value.find((b) => b.id === chonId.value) ?? null)

// Lần đầu: mở rộng cấp gốc và chọn bộ phận đầu tiên
watch(danhSach, (ds) => {
  if (!moRong.value.length) moRong.value = ds.filter((b) => b.boPhanChaId == null).map((b) => b.id)
  const dau = cay.value[0]
  if (!dangChon.value && dau) chonId.value = dau.id
}, { immediate: true })

// Thêm / sửa
const moDrawer = ref(false)
const dangSua = ref<BoPhanFieldsFragment | null>(null)
function moForm(bp: BoPhanFieldsFragment | null): void {
  dangSua.value = bp
  moDrawer.value = true
}
function daLuu(bp: BoPhanFieldsFragment): void {
  chonId.value = bp.id
  if (bp.boPhanChaId != null && !moRong.value.includes(bp.boPhanChaId)) moRong.value = [...moRong.value, bp.boPhanChaId]
}
defineExpose({ themBoPhan: () => moForm(null) })

// Ngừng / kích hoạt
const { dangLuu, ngungBoPhanAsync } = useLuuToChuc()
const thongBao = useThongBaoStore()
const moXacNhan = ref(false)
async function doiTrangThai(): Promise<void> {
  const bp = dangChon.value
  if (!bp) return
  try {
    await ngungBoPhanAsync(bp.id, bp.dangHoatDong)
    thongBao.thanhCong(bp.dangHoatDong ? 'Đã ngừng bộ phận' : 'Đã kích hoạt lại bộ phận', bp.ten)
    if (bp.dangHoatDong && !hienDaNgung.value) chonId.value = bp.boPhanChaId ?? null
  } catch (e) {
    thongBao.loi('Không đổi được trạng thái', chuanHoaLoi(e).message)
  } finally {
    moXacNhan.value = false
  }
}
</script>

<template>
  <WinInfoBar v-if="error" severity="error" :message="chuanHoaLoi(error).message" class="mb-4" />
  <div class="grid gap-4 md:grid-cols-[320px_1fr]">
    <div class="win-layer flex h-fit flex-col gap-3 p-3">
      <WinTextBox v-model="tuKhoa" type="search" placeholder="Tìm bộ phận" :icon="Search" clearable aria-label="Tìm bộ phận" />
      <WinSkeleton v-if="loading && !danhSach.length" :lines="8" />
      <WinTreeView v-else v-model="chonId" v-model:expanded="moRong" :nodes="cay" :tu-khoa="tuKhoa" aria-label="Cây bộ phận" />
      <WinCheckbox v-model="hienDaNgung" label="Hiện bộ phận đã ngừng" />
    </div>

    <ChiTietBoPhan
      v-if="dangChon"
      :bo-phan="dangChon"
      :tat-ca="danhSach"
      @sua="moForm(dangChon)"
      @doi-trang-thai="moXacNhan = true"
    />
    <WinEmptyState
      v-else-if="!loading"
      class="win-layer"
      :icon="Network"
      title="Chọn một bộ phận"
      description="Chọn bộ phận trên cây để xem chi tiết."
    />
  </div>

  <BoPhanDrawer
    v-model:open="moDrawer"
    :bo-phan="dangSua"
    :tat-ca="danhSach"
    :cha-mac-dinh="dangSua ? null : (dangChon?.id ?? null)"
    @saved="daLuu"
  />
  <WinDialog
    v-model:open="moXacNhan"
    :title="dangChon?.dangHoatDong ? 'Ngừng bộ phận này?' : 'Kích hoạt lại bộ phận này?'"
    :message="dangChon?.dangHoatDong
      ? `Chỉ ngừng được khi “${dangChon?.ten}” không còn nhân viên đang làm và không còn bộ phận con đang hoạt động.`
      : `“${dangChon?.ten}” sẽ xuất hiện lại trong các ô chọn bộ phận.`"
    :confirm-text="dangChon?.dangHoatDong ? 'Ngừng' : 'Kích hoạt'"
    :tone="dangChon?.dangHoatDong ? 'danger' : 'default'"
    :loading="dangLuu"
    @confirm="doiTrangThai"
  />
</template>
