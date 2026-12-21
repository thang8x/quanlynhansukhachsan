<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { CalendarPlus, MapPin, Video } from 'lucide-vue-next'
import { WinBadge, WinButton, WinEmptyState } from '@/components/ui'
import DialogChamDiem from './DialogChamDiem.vue'
import DialogDatLich from './DialogDatLich.vue'
import DialogYKien from './DialogYKien.vue'
import { useQuyTrinhTuyenDung } from '@/composables/useQuyTrinhTuyenDung'
import type { PhongVanFieldsFragment } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { dinhDangNgayGio } from '@/utils/dinhDang'

/** Tab Phỏng vấn của hồ sơ (F2E.3): lịch theo vòng, điểm theo tiêu chí dạng thanh 1–5, đặt / hủy lịch, chấm điểm. */
const props = defineProps<{ hoSoId: number; phongVan: readonly PhongVanFieldsFragment[]; duocDatLich: boolean; duocQuanLy: boolean }>()
const { t } = useI18n()
const thongBao = useThongBaoStore()
const { huyLichAsync } = useQuyTrinhTuyenDung()

const theoVong = computed(() => {
  const m = new Map<number, PhongVanFieldsFragment[]>()
  for (const p of props.phongVan) m.set(p.vong, [...(m.get(p.vong) ?? []), p])
  return [...m.entries()]
})
const vongKe = computed(() => Math.max(0, ...props.phongVan.map((p) => p.vong)) + 1)

const moDatLich = ref(false)
const cham = ref<PhongVanFieldsFragment | null>(null)
const moCham = computed({ get: () => cham.value !== null, set: (v) => { if (!v) cham.value = null } })
const huy = ref<PhongVanFieldsFragment | null>(null)
const moHuy = computed({ get: () => huy.value !== null, set: (v) => { if (!v) huy.value = null } })
async function xacNhanHuy(lyDo: string | null): Promise<void> {
  await huyLichAsync(huy.value!.id, lyDo)
  thongBao.thanhCong(t('thongBao.N5012'))
}
const mauKetQua = { DAT: 'success', KHONG_DAT: 'danger', CAN_NHAC: 'warning' } as const
</script>

<template>
  <div class="flex flex-col gap-4">
    <div v-if="props.duocDatLich" class="flex justify-end">
      <WinButton variant="accent" :icon="CalendarPlus" @click="moDatLich = true">{{ t('tuyenDung.hoSo.hanhDong.datLich') }}</WinButton>
    </div>
    <WinEmptyState v-if="props.phongVan.length === 0" compact :title="t('tuyenDung.phongVan.rong')" />
    <section v-for="[vong, ds] in theoVong" :key="vong" class="flex flex-col gap-2">
      <h3 class="text-sm font-semibold text-fg">{{ t('tuyenDung.phongVan.vong', { so: vong }) }}</h3>
      <article v-for="p in ds" :key="p.id" class="win-layer flex flex-col gap-3 p-4" :class="p.trangThai === 'DA_HUY' ? 'opacity-60' : ''">
        <header class="flex flex-wrap items-center gap-2">
          <span class="font-semibold text-fg">{{ p.nguoiPhongVan.hoTen }}</span>
          <WinBadge v-if="p.laCuaToi" variant="brass" size="sm">{{ t('tuyenDung.phongVan.cuaBan') }}</WinBadge>
          <WinBadge :variant="p.trangThai === 'DA_HOAN_THANH' ? 'success' : p.trangThai === 'DA_HUY' ? 'neutral' : 'accent'" size="sm">
            {{ t(`tuyenDung.enum.trangThaiPhongVan.${p.trangThai}`) }}
          </WinBadge>
          <WinBadge v-if="p.ketQua" :variant="mauKetQua[p.ketQua]" size="sm" dot>{{ t(`tuyenDung.enum.ketQua.${p.ketQua}`) }}</WinBadge>
          <span class="ml-auto text-sm tabular-nums text-fg-muted">{{ dinhDangNgayGio(p.thoiGian) }}</span>
        </header>
        <p v-if="p.diaDiem" class="inline-flex items-center gap-1 text-xs text-fg-muted">
          <component :is="p.hinhThuc === 'TRUC_TUYEN' ? Video : MapPin" :size="13" :stroke-width="1.75" aria-hidden="true" />
          {{ t(`tuyenDung.enum.hinhThuc.${p.hinhThuc}`) }}: {{ p.diaDiem }}
        </p>
        <ul v-if="p.danhGia.length" class="grid gap-x-6 gap-y-1.5 sm:grid-cols-2">
          <li v-for="d in p.danhGia" :key="d.tieuChiId" class="grid grid-cols-[1fr_auto] items-center gap-2 text-sm">
            <span class="truncate text-fg-muted">{{ d.tieuChi.ten }}</span>
            <span class="inline-flex gap-0.5" role="img" :aria-label="`${d.tieuChi.ten}: ${d.diem}/5`">
              <span v-for="i in 5" :key="i" class="h-1.5 w-4 rounded-full" :class="i <= d.diem ? 'bg-accent' : 'bg-subtle-hover'" />
            </span>
          </li>
        </ul>
        <p v-if="p.nhanXet" class="max-w-prose rounded bg-subtle px-3 py-2 text-sm text-fg">{{ p.nhanXet }}</p>
        <footer class="flex flex-wrap items-center gap-2">
          <span v-if="p.diemTrungBinh != null" class="text-sm text-fg-muted">
            {{ t('tuyenDung.phongVan.diemTb') }} <span class="text-base font-semibold tabular-nums text-fg">{{ p.diemTrungBinh.toFixed(2) }}</span>
          </span>
          <div class="ml-auto flex gap-2">
            <WinButton v-if="p.laCuaToi && p.trangThai !== 'DA_HUY'" size="sm" variant="accent" @click="cham = p">{{ t('tuyenDung.phongVan.chamDiem') }}</WinButton>
            <WinButton v-if="props.duocQuanLy && p.trangThai === 'DA_LEN_LICH'" size="sm" variant="subtle" @click="huy = p">{{ t('tuyenDung.phongVan.huyLich') }}</WinButton>
          </div>
        </footer>
      </article>
    </section>
  </div>
  <DialogDatLich v-model:open="moDatLich" :ho-so-id="props.hoSoId" :vong-ke="vongKe" />
  <DialogChamDiem v-model:open="moCham" :phong-van="cham" />
  <DialogYKien
    v-model:open="moHuy" :title="t('tuyenDung.phongVan.huyLich')" :mo-ta="t('thongBao.Q5006')" :nhan="t('tuyenDung.phongVan.truong.lyDo')"
    :xac-nhan="t('tuyenDung.phongVan.huyLich')" tone="danger" :thuc-hien="xacNhanHuy"
  />
</template>
