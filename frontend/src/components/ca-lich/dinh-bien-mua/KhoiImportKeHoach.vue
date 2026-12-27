<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { FileDown, Upload } from 'lucide-vue-next'
import { WinBadge, WinButton, WinCard, WinDataTable, WinFileUpload } from '@/components/ui'
import { useGhiDinhBienMua, useTaiMauKeHoach } from '@/composables/useDinhBienMua'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { TableColumn } from '@/types/ui'
import { chuanHoaLoi } from '@/utils/loi'

/** Import kế hoạch công suất từ Excel (API-DB-04): ghi đè theo ngày × loại; lỗi dòng K01–K04 như import chấm công. */
interface LoiDong { dong: number; cot?: string | null; ma: string }
interface KetQua { soDongHopLe: number; soDongLoi: number; loi: LoiDong[] }
const { t } = useI18n()
const thongBao = useThongBaoStore()
const ghi = useGhiDinhBienMua()
const taiMau = useTaiMauKeHoach()
const tep = ref<File[]>([])
const ketQua = ref<KetQua | null>(null)

async function taiTepMau(): Promise<void> {
  try { await taiMau() } catch (e) { thongBao.loi(chuanHoaLoi(e).message) }
}
async function nhap(): Promise<void> {
  const f = tep.value[0]
  if (!f) return
  try {
    ketQua.value = await ghi.importKeHoachAsync(f)
    thongBao.thanhCong(t('thongBao.N8061', { hopLe: ketQua.value.soDongHopLe, loi: ketQua.value.soDongLoi }))
    tep.value = []
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  }
}
const moTaLoi = (ma: string) => t(`dinhBienMua.keHoach.loiDong.${ma}` as never)
const COT = computed<TableColumn<LoiDong>[]>(() => [
  { key: 'dong', label: t('dinhBienMua.keHoach.cotDong'), align: 'right', width: '90px' },
  { key: 'cot', label: t('dinhBienMua.keHoach.cotCot'), width: '160px', format: (v) => (v ? String(v) : '—') },
  { key: 'ma', label: t('dinhBienMua.keHoach.cotLoi'), format: (v) => `${String(v)} – ${moTaLoi(String(v))}` },
])
</script>

<template>
  <WinCard :title="t('dinhBienMua.keHoach.importExcel')">
    <div class="flex flex-col gap-4">
      <div class="flex flex-wrap items-end gap-3">
        <WinFileUpload v-model="tep" :duoi-cho-phep="['xlsx']" :dung-luong-toi-da-m-b="5" class="min-w-72 flex-1" />
        <WinButton :icon="FileDown" @click="taiTepMau">{{ t('dinhBienMua.keHoach.taiMau') }}</WinButton>
        <WinButton variant="accent" :icon="Upload" :disabled="!tep.length" :loading="ghi.dangLuu.value" @click="nhap">
          {{ t('dinhBienMua.keHoach.importExcel') }}
        </WinButton>
      </div>
      <template v-if="ketQua">
        <div class="flex flex-wrap items-center gap-2">
          <h3 class="mr-auto text-sm font-semibold text-fg">{{ t('dinhBienMua.keHoach.ketQuaImport') }}</h3>
          <WinBadge variant="success">{{ t('chamCong.import.hopLe') }} {{ ketQua.soDongHopLe }}</WinBadge>
          <WinBadge :variant="ketQua.soDongLoi ? 'danger' : 'neutral'">{{ t('chamCong.import.soLoi') }} {{ ketQua.soDongLoi }}</WinBadge>
        </div>
        <WinDataTable
          v-if="ketQua.loi.length" :columns="COT" :rows="ketQua.loi" :row-key="(r) => `${r.dong}-${r.cot}-${r.ma}`"
          :caption="t('dinhBienMua.keHoach.ketQuaImport')"
        />
      </template>
    </div>
  </WinCard>
</template>
