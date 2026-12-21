<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { FileDown, Paperclip, Trash2 } from 'lucide-vue-next'
import { WinButton, WinComboBox, WinEmptyState, WinFileUpload } from '@/components/ui'
import { useGhiHoSo } from '@/composables/useHoSoTuyenDung'
import { taiXuongTep } from '@/composables/useTepBaoMat'
import type { LoaiTaiLieu } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { LuaChon } from '@/types/ui'
import { dinhDangNgay } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/** Tệp của hồ sơ (CV, bằng cấp…) – BR-11; tải về qua endpoint có kiểm quyền (D5). */
const props = defineProps<{
  hoSoId: number
  tep: readonly { id: number; loai: LoaiTaiLieu; tenFile: string; kichThuoc: number; ngayTao: string; duongDanTai: string }[]
  duocSua: boolean
}>()
const { t } = useI18n()
const thongBao = useThongBaoStore()
const { taiTepAsync, xoaTepAsync, dangLuu } = useGhiHoSo()

const loai = ref<LoaiTaiLieu>('CV')
const chon = ref<File[]>([])
/** Chọn / thả tệp ⇒ tải lên ngay theo loại đang chọn rồi xóa vùng chọn. */
watch(chon, (ds) => {
  if (ds.length === 0) return
  const tep = [...ds]
  chon.value = []
  void taiLen(tep)
})
const luaChonLoai = computed<LuaChon<LoaiTaiLieu>[]>(() =>
  (['CV', 'BANG_CAP', 'GIAY_KHAM_SUC_KHOE', 'GIAY_TO_TUY_THAN', 'KHAC'] as const).map((l) => ({ value: l, label: t(`tuyenDung.enum.loaiTep.${l}`) })))
const kb = (b: number) => (b >= 1_048_576 ? `${(b / 1_048_576).toFixed(1)} MB` : `${Math.max(1, Math.round(b / 1024))} KB`)

async function taiLen(ds: File[]): Promise<void> {
  for (const f of ds) {
    try {
      await taiTepAsync(props.hoSoId, loai.value, f)
      thongBao.thanhCong(t('thongBao.N5009'))
    } catch (e) {
      thongBao.loi(chuanHoaLoi(e).message)
    }
  }
}
async function xoa(id: number): Promise<void> {
  try {
    await xoaTepAsync(id)
    thongBao.thanhCong(t('thongBao.N5010'))
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  }
}
async function tai(tep: (typeof props.tep)[number]): Promise<void> {
  try {
    await taiXuongTep(tep.duongDanTai, tep.tenFile)
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  }
}
</script>

<template>
  <div class="flex flex-col gap-4">
    <div v-if="props.duocSua" class="grid gap-3 sm:grid-cols-[14rem_1fr]">
      <WinComboBox v-model="loai" :options="luaChonLoai" :label="t('tuyenDung.hoSo.chiTiet.tep.loai')" />
      <WinFileUpload v-model="chon" :label="t('tuyenDung.hoSo.chiTiet.tep.tai')" multiple :disabled="dangLuu" />
    </div>
    <WinEmptyState v-if="props.tep.length === 0" compact :icon="Paperclip" :title="t('tuyenDung.hoSo.chiTiet.tep.rong')" />
    <ul v-else class="flex flex-col divide-y divide-stroke rounded-lg border border-stroke bg-card">
      <li v-for="f in props.tep" :key="f.id" class="flex items-center gap-3 px-4 py-2.5">
        <Paperclip :size="16" :stroke-width="1.75" class="shrink-0 text-fg-muted" aria-hidden="true" />
        <div class="min-w-0 flex-1">
          <p class="truncate text-sm text-fg">{{ f.tenFile }}</p>
          <p class="text-xs text-fg-muted">{{ t(`tuyenDung.enum.loaiTep.${f.loai}`) }}, {{ kb(f.kichThuoc) }}, {{ dinhDangNgay(f.ngayTao) }}</p>
        </div>
        <WinButton size="sm" variant="subtle" icon-only :icon="FileDown" :aria-label="f.tenFile" @click="tai(f)" />
        <WinButton v-if="props.duocSua" size="sm" variant="subtle" icon-only :icon="Trash2" :aria-label="t('tuyenDung.hoSo.chiTiet.tep.xoa')" @click="xoa(f.id)" />
      </li>
    </ul>
  </div>
</template>
