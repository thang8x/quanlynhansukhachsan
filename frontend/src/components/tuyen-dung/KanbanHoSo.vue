<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import draggable from 'vuedraggable'
import { ChevronDown } from 'lucide-vue-next'
import { WinTabs } from '@/components/ui'
import DialogKhongTuyen from './DialogKhongTuyen.vue'
import TheHoSo from './TheHoSo.vue'
import { useGhiHoSo } from '@/composables/useHoSoTuyenDung'
import type { HoSoTomTatFieldsFragment as HoSo, TrangThaiHoSoTuyenDung as TT } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { TheTab } from '@/types/ui'
import { chuanHoaLoi } from '@/utils/loi'
import { COT_KANBAN, LAN_KHONG_TUYEN, nhomTheoCot, thaDuoc } from '@/utils/tuyenDung'

/**
 * Kanban hồ sơ (F2E.2 – 05 §3.8): 6 cột theo chặng hành trình + làn "Không tuyển" thu gọn.
 * Kéo thả = chuyển trạng thái; chỉ cột backend cho phép (`chuyenSangDuoc`) nhận thả và sáng lên khi kéo.
 * Thả vào "Không tuyển" mở dialog lý do (hủy ⇒ thẻ quay về). < 768px: chọn cột bằng tab, chuyển qua menu trên thẻ.
 */
const props = defineProps<{ ds: readonly HoSo[]; duocSua: boolean }>()
const { t } = useI18n()
const thongBao = useThongBaoStore()
const { chuyenAsync } = useGhiHoSo()

const cot = ref<Record<TT, HoSo[]>>(nhomTheoCot(props.ds))
watch(() => props.ds, (ds) => (cot.value = nhomTheoCot(ds)))
const dongBo = () => (cot.value = nhomTheoCot(props.ds))

const dangKeo = ref<HoSo | null>(null)
const nhanCot = (tt: TT) => t(`tuyenDung.enum.trangThaiHoSo.${tt}`)
const sangLen = (tt: TT) => dangKeo.value !== null && thaDuoc(dangKeo.value, tt)

function batDau(tt: TT, e: { oldIndex?: number }): void {
  dangKeo.value = cot.value[tt][e.oldIndex ?? -1] ?? null
}
/** Sortable gọi khi kéo qua danh sách khác – chặn cột không hợp lệ (trong cùng cột vẫn cho sắp lại tạm thời). */
function choTha(e: { to: HTMLElement; from: HTMLElement }): boolean {
  if (e.to === e.from) return true
  const dich = e.to.dataset.cot as TT | undefined
  return !!dich && dangKeo.value !== null && thaDuoc(dangKeo.value, dich)
}

const loaiHoSo = ref<HoSo | null>(null)
const moLoai = computed({ get: () => loaiHoSo.value !== null, set: (v) => { if (!v) loaiHoSo.value = null } })

async function chuyen(h: HoSo, dich: TT): Promise<void> {
  if (dich === LAN_KHONG_TUYEN) {
    loaiHoSo.value = h
    return
  }
  try {
    await chuyenAsync(h.id, h.rowVersion, dich)
    thongBao.thanhCong(t('thongBao.N5007', { ma: h.maHoSo, trangThai: nhanCot(dich) }))
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
    dongBo()
  }
}
function daTha(dich: TT, e: { added?: { element: HoSo } }): void {
  dangKeo.value = null
  if (e.added) void chuyen(e.added.element, dich)
}

const moLanKhongTuyen = ref(false)
const cotMobile = ref<string>('MOI')
const tabsMobile = computed<TheTab[]>(() => COT_KANBAN.map((tt) => ({ key: tt, label: nhanCot(tt), badge: cot.value[tt].length })))
</script>

<template>
  <!-- ≥ 768px: kéo thả -->
  <div class="flex flex-col gap-3 max-md:hidden">
    <div class="flex gap-3 overflow-x-auto pb-2">
      <section
        v-for="tt in COT_KANBAN" :key="tt"
        class="flex w-64 shrink-0 flex-col rounded-lg border bg-subtle transition-colors duration-150"
        :class="sangLen(tt) ? 'border-accent bg-accent-soft' : 'border-transparent'"
        :aria-label="nhanCot(tt)"
      >
        <header class="flex items-center justify-between px-3 pb-2 pt-3">
          <h3 class="text-sm font-semibold text-fg">{{ nhanCot(tt) }}</h3>
          <span class="rounded-full bg-subtle-hover px-2 text-xs tabular-nums text-fg-muted">{{ cot[tt].length }}</span>
        </header>
        <draggable
          v-model="cot[tt]" item-key="id" group="ho-so-tuyen-dung" :disabled="!props.duocSua" :move="choTha"
          tag="ul" :component-data="{ 'data-cot': tt, class: 'flex min-h-24 flex-1 flex-col gap-2 px-2 pb-3' }"
          ghost-class="opacity-40" @start="batDau(tt, $event)" @end="dangKeo = null" @change="daTha(tt, $event)"
        >
          <template #item="{ element }">
            <li><TheHoSo :ho-so="element" :keo-duoc="props.duocSua && element.chuyenSangDuoc.length > 0" @chuyen="chuyen" /></li>
          </template>
          <template #footer>
            <li v-if="cot[tt].length === 0" class="grid flex-1 place-items-center rounded-lg border border-dashed border-stroke-strong/60 p-3 text-center text-xs text-fg-subtle">
              {{ t('tuyenDung.hoSo.cotRong') }}
            </li>
          </template>
        </draggable>
      </section>
    </div>

    <!-- Làn "Không tuyển": thu gọn mặc định, vẫn là đích thả -->
    <section class="rounded-lg border transition-colors" :class="sangLen(LAN_KHONG_TUYEN) ? 'border-danger-fg bg-danger-bg/50' : 'border-stroke bg-card'">
      <button type="button" class="flex w-full items-center gap-2 px-3 py-2 text-sm text-fg-muted hover:text-fg" :aria-expanded="moLanKhongTuyen" @click="moLanKhongTuyen = !moLanKhongTuyen">
        <ChevronDown :size="16" :stroke-width="1.75" class="transition-transform" :class="moLanKhongTuyen ? '' : '-rotate-90'" aria-hidden="true" />
        {{ t('tuyenDung.hoSo.lanKhongTuyen', { so: cot[LAN_KHONG_TUYEN].length }) }}
      </button>
      <draggable
        v-model="cot[LAN_KHONG_TUYEN]" item-key="id" group="ho-so-tuyen-dung" :disabled="!props.duocSua" :move="choTha" :sort="false"
        tag="ul" :component-data="{ 'data-cot': LAN_KHONG_TUYEN, class: moLanKhongTuyen ? 'grid gap-2 px-3 pb-3 sm:grid-cols-2 xl:grid-cols-4' : 'min-h-8 px-3' }"
        @change="daTha(LAN_KHONG_TUYEN, $event)"
      >
        <template #item="{ element }">
          <li v-show="moLanKhongTuyen"><TheHoSo :ho-so="element" :keo-duoc="false" @chuyen="chuyen" /></li>
        </template>
      </draggable>
    </section>
  </div>

  <!-- < 768px: tab theo cột, chuyển qua menu trên thẻ -->
  <div class="md:hidden">
    <WinTabs v-model="cotMobile" :tabs="tabsMobile" :aria-label="t('tuyenDung.tab.hoSo')">
      <template v-for="tt in COT_KANBAN" :key="tt" #[`panel-${tt}`]>
        <ul class="flex flex-col gap-2">
          <li v-for="h in cot[tt]" :key="h.id"><TheHoSo :ho-so="h" :keo-duoc="false" @chuyen="chuyen" /></li>
          <li v-if="cot[tt].length === 0" class="py-6 text-center text-sm text-fg-subtle">{{ t('tuyenDung.hoSo.rong') }}</li>
        </ul>
      </template>
    </WinTabs>
  </div>

  <DialogKhongTuyen v-model:open="moLoai" :ho-so="loaiHoSo" @huy="dongBo" />
</template>
