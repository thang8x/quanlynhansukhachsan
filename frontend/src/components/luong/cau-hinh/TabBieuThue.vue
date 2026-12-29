<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { Lock, Pencil, Plus } from 'lucide-vue-next'
import { WinBadge, WinButton, WinComboBox, WinEmptyState, WinInfoBar, WinSkeleton } from '@/components/ui'
import DrawerBieuThue from '@/components/luong/cau-hinh/DrawerBieuThue.vue'
import { useBieuThue } from '@/composables/useCauHinhLuong'
import { phanTram } from '@/composables/useHienThiLuong'
import type { PhienBanBieuThueFieldsFragment } from '@/graphql/generated/graphql'
import type { LuaChon } from '@/types/ui'
import { dinhDangNgay, dinhDangTien } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Tab "Biểu thuế TNCN" (FR-CH-02, module-6/05 §3.6): chọn phiên bản theo ngày hiệu lực, xem bậc;
 * tạo phiên bản mới (chép bậc phiên bản đang xem) hoặc sửa phiên bản chưa dùng cho kỳ khóa.
 */
type PhienBan = PhienBanBieuThueFieldsFragment
defineProps<{ coTheSua: boolean }>()
const { t } = useI18n()
const { danhSach, loading, error } = useBieuThue()

const chon = ref<string | null>(null)
/** Mặc định: phiên bản đang hiệu lực hôm nay (mới nhất có ngày ≤ hôm nay), không có thì mới nhất. */
watch(danhSach, (ds) => {
  if (chon.value && ds.some((x) => x.ngayHieuLuc === chon.value)) return
  const homNay = new Date().toISOString().slice(0, 10)
  const sapXep = [...ds].sort((a, b) => b.ngayHieuLuc.localeCompare(a.ngayHieuLuc))
  chon.value = (sapXep.find((x) => x.ngayHieuLuc <= homNay) ?? sapXep[0])?.ngayHieuLuc ?? null
}, { immediate: true })

const options = computed<LuaChon<string>[]>(() => [...danhSach.value]
  .sort((a, b) => b.ngayHieuLuc.localeCompare(a.ngayHieuLuc))
  .map((x) => ({ value: x.ngayHieuLuc, label: t('luong.cauHinh.bieuThue.hieuLucTu', { ngay: dinhDangNgay(x.ngayHieuLuc) }) })))
const phienBan = computed<PhienBan | null>(() => danhSach.value.find((x) => x.ngayHieuLuc === chon.value) ?? null)

const moDrawer = ref(false)
const suaNgay = ref<string | null>(null)
function mo(sua: boolean): void {
  suaNgay.value = sua ? (phienBan.value?.ngayHieuLuc ?? null) : null
  moDrawer.value = true
}
</script>

<template>
  <div class="flex flex-col gap-4">
    <WinInfoBar v-if="error" severity="error" :message="chuanHoaLoi(error).message" />
    <div class="flex flex-wrap items-end gap-3">
      <WinComboBox v-model="chon" :options="options" :label="t('luong.cauHinh.bieuThue.phienBan')" class="w-64" />
      <WinBadge v-if="phienBan?.daSuDung" variant="neutral" :icon="Lock">{{ t('luong.cauHinh.bieuThue.daDung') }}</WinBadge>
      <div v-if="coTheSua" class="ml-auto flex gap-2">
        <WinButton v-if="phienBan && !phienBan.daSuDung" :icon="Pencil" @click="mo(true)">
          {{ t('luong.cauHinh.bieuThue.suaPhienBan') }}
        </WinButton>
        <WinButton variant="accent" :icon="Plus" @click="mo(false)">{{ t('luong.cauHinh.bieuThue.taoMoi') }}</WinButton>
      </div>
    </div>

    <WinSkeleton v-if="loading && !danhSach.length" shape="text" :lines="6" />
    <WinEmptyState v-else-if="!phienBan" :title="t('luong.cauHinh.bieuThue.rong')" compact />
    <div v-else class="overflow-hidden rounded-lg border border-stroke bg-card">
      <table class="w-full text-sm">
        <caption class="sr-only">{{ t('luong.cauHinh.tab.bieuThue') }}</caption>
        <thead class="bg-subtle text-left text-xs text-fg-muted">
          <tr>
            <th scope="col" class="w-20 px-4 py-2.5 font-medium">{{ t('luong.cauHinh.bieuThue.cot.bac') }}</th>
            <th scope="col" class="px-4 py-2.5 text-right font-medium">{{ t('luong.cauHinh.bieuThue.cot.tu') }}</th>
            <th scope="col" class="px-4 py-2.5 text-right font-medium">{{ t('luong.cauHinh.bieuThue.cot.den') }}</th>
            <th scope="col" class="w-32 px-4 py-2.5 text-right font-medium">{{ t('luong.cauHinh.bieuThue.cot.thueSuat') }}</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="b in phienBan.bac" :key="b.bac" class="border-t border-stroke transition-colors duration-150 hover:bg-subtle-hover">
            <td class="px-4 py-2.5 tabular-nums">{{ b.bac }}</td>
            <td class="px-4 py-2.5 text-right tabular-nums">{{ dinhDangTien(b.thuNhapTu) }}</td>
            <td class="px-4 py-2.5 text-right tabular-nums">
              {{ b.thuNhapDen == null ? t('luong.cauHinh.bieuThue.khongTran') : dinhDangTien(b.thuNhapDen) }}
            </td>
            <td class="px-4 py-2.5 text-right font-semibold tabular-nums">{{ phanTram(b.thueSuat) }}</td>
          </tr>
        </tbody>
      </table>
    </div>
  </div>
  <DrawerBieuThue v-model:open="moDrawer" :mau="phienBan" :sua-ngay="suaNgay" />
</template>
