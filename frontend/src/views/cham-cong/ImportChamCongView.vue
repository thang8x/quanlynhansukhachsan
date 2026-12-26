<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { Download, FileDown, FileUp } from 'lucide-vue-next'
import { WinBadge, WinButton, WinCard, WinDataTable, WinFileUpload, WinInfoBar } from '@/components/ui'
import { useGhiChamCong, useLichSuImport, useTepMauImport } from '@/composables/useChamCong'
import { taiXuongTep } from '@/composables/useTepBaoMat'
import type { LichSuImportFieldsFragment } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { TableColumn } from '@/types/ui'
import { ngayKe } from '@/utils/chamCong'
import { dinhDangNgayGio, sangLocalDate } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Import chấm công từ Excel (F5C.1 – module-5/05 §3.8): tải mẫu ⇒ chọn tệp ⇒ import; dòng lỗi hiển thị theo mã L01–L07
 * và xuất CSV phía trình duyệt. Lịch sử 30 ngày gần nhất (bấm để xem lại dòng lỗi).
 */
type LichSu = LichSuImportFieldsFragment
type Loi = LichSu['loi'][number]
const { t } = useI18n()
const thongBao = useThongBaoStore()
const ghi = useGhiChamCong()
const layMau = useTepMauImport()
const homNay = sangLocalDate(new Date())
const { danhSach: lichSu, loading: dangTaiLichSu } = useLichSuImport(ngayKe(homNay, -30), homNay)

const tep = ref<File[]>([])
const loiChung = ref('')
const ketQua = ref<LichSu | null>(null)
const dangTaiMau = ref(false)

async function taiMau(): Promise<void> {
  dangTaiMau.value = true
  try {
    const m = await layMau()
    await taiXuongTep(m.duongDanTai, m.tenFile)
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  } finally {
    dangTaiMau.value = false
  }
}

async function importTep(): Promise<void> {
  const f = tep.value[0]
  if (!f) return
  loiChung.value = ''
  try {
    ketQua.value = await ghi.importAsync(f)
    thongBao.thanhCong(t('thongBao.N8002', { hopLe: ketQua.value.soDongHopLe, loi: ketQua.value.soDongLoi }))
    tep.value = []
  } catch (e) {
    loiChung.value = chuanHoaLoi(e).message
  }
}

const moTaLoi = (ma: string): string => t(`chamCong.loiDong.${ma}`)
const cotLoi = computed<TableColumn<Loi>[]>(() => [
  { key: 'dong', label: t('chamCong.import.dong'), align: 'right', width: '80px' },
  { key: 'cot', label: t('chamCong.import.cot'), width: '160px', format: (v) => (v ? String(v) : '') },
  { key: 'ma', label: t('chamCong.import.loi'), format: (v) => moTaLoi(String(v)) },
])
const cotLichSu = computed<TableColumn<LichSu>[]>(() => [
  { key: 'tenFile', label: t('chamCong.import.tenFile') },
  { key: 'thoiDiem', label: t('chamCong.import.thoiDiem'), width: '160px', format: (v) => dinhDangNgayGio(v as string) },
  { key: 'nguoiTao', label: t('chamCong.import.nguoiTao'), width: '180px', format: (v) => (v ? String(v) : '') },
  { key: 'soDongHopLe', label: t('chamCong.import.hopLe'), align: 'right', width: '90px' },
  { key: 'soDongLoi', label: t('chamCong.import.soLoi'), align: 'right', width: '90px' },
])

/** Báo cáo lỗi CSV (UTF-8 BOM để Excel đọc đúng tiếng Việt). */
function taiBaoCao(ls: LichSu): void {
  const oCsv = (s: string | number): string => `"${String(s).replace(/"/g, '""')}"`
  const dau = [t('chamCong.import.dong'), t('chamCong.import.cot'), t('chamCong.import.loi')].map(oCsv).join(',')
  const than = ls.loi.map((l) => [l.dong, l.cot ?? '', `${l.ma} – ${moTaLoi(l.ma)}`].map(oCsv).join(','))
  const url = URL.createObjectURL(new Blob(['\uFEFF' + [dau, ...than].join('\r\n')], { type: 'text/csv;charset=utf-8' }))
  const a = document.createElement('a')
  a.href = url
  a.download = `${ls.tenFile.replace(/\.xlsx$/i, '')}-loi.csv`
  a.click()
  URL.revokeObjectURL(url)
}
</script>

<template>
  <div class="flex flex-col gap-4">
    <header class="flex max-w-3xl flex-col gap-1">
      <h1 class="text-2xl font-semibold text-fg">{{ t('chamCong.import.tieuDe') }}</h1>
      <p class="text-sm text-fg-muted">{{ t('chamCong.import.moTa') }}</p>
    </header>

    <div class="grid gap-4 lg:grid-cols-2">
      <WinCard>
        <div class="flex h-full flex-col gap-3">
          <h2 class="text-base font-semibold text-fg">1. {{ t('chamCong.import.buoc1') }}</h2>
          <p class="text-sm text-fg-muted">{{ t('chamCong.import.buoc1MoTa') }}</p>
          <WinButton class="mt-auto self-start" :icon="Download" :loading="dangTaiMau" @click="taiMau">{{ t('chamCong.import.taiMau') }}</WinButton>
        </div>
      </WinCard>
      <WinCard>
        <div class="flex flex-col gap-3">
          <h2 class="text-base font-semibold text-fg">2. {{ t('chamCong.import.buoc2') }}</h2>
          <WinInfoBar v-if="loiChung" severity="error" :message="loiChung" />
          <WinFileUpload v-model="tep" :label="t('chamCong.import.chonTep')" :duoi-cho-phep="['xlsx']" :dungLuongToiDaMB="5" :disabled="ghi.dangLuu.value" />
          <p v-if="ghi.dangLuu.value" class="text-sm text-fg-muted" aria-live="polite">{{ t('chamCong.import.dangXuLy') }}</p>
          <WinButton class="self-start" variant="accent" :icon="FileUp" :disabled="!tep.length" :loading="ghi.dangLuu.value" @click="importTep">
            {{ t('chamCong.import.nutImport') }}
          </WinButton>
        </div>
      </WinCard>
    </div>

    <WinCard v-if="ketQua">
      <div class="flex flex-col gap-3">
        <div class="flex flex-wrap items-center gap-2">
          <h2 class="mr-auto text-base font-semibold text-fg">{{ ketQua.tenFile }}</h2>
          <WinBadge variant="success">{{ t('chamCong.import.hopLe') }} {{ ketQua.soDongHopLe }}</WinBadge>
          <WinBadge :variant="ketQua.soDongLoi ? 'danger' : 'neutral'">{{ t('chamCong.import.soLoi') }} {{ ketQua.soDongLoi }}</WinBadge>
          <WinButton v-if="ketQua.loi.length" size="sm" :icon="FileDown" @click="taiBaoCao(ketQua)">{{ t('chamCong.import.taiBaoCao') }}</WinButton>
        </div>
        <WinDataTable
          :columns="cotLoi" :rows="ketQua.loi" :row-key="(r) => `${r.dong}-${r.cot}-${r.ma}`" :caption="t('chamCong.import.bangLoi')"
          :empty-title="t('chamCong.import.khongLoi')"
        />
      </div>
    </WinCard>

    <section class="flex flex-col gap-2">
      <h2 class="text-base font-semibold text-fg">{{ t('chamCong.import.lichSu') }}</h2>
      <WinDataTable
        :columns="cotLichSu" :rows="lichSu" :row-key="(r) => r.id" :loading="dangTaiLichSu && !lichSu.length" clickable
        :caption="t('chamCong.import.lichSu')" :empty-title="t('chamCong.import.rongLichSu')" @row-click="ketQua = $event"
      />
    </section>
  </div>
</template>
