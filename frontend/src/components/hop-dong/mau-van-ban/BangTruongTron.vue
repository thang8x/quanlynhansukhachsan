<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { Check, Copy, TriangleAlert } from 'lucide-vue-next'
import { WinBadge, WinButton, WinCard, WinSkeleton } from '@/components/ui'
import { useTruongTron } from '@/composables/useInVanBan'
import type { LoaiVanBan } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { cuPhapTruong, nhomTruongTron, VI_DU_TRUONG } from '@/utils/inVanBan'

/**
 * Danh mục trường trộn (API-MVB-08) theo nhóm: ✓ trường phiên bản hiện tại đang dùng, ⚠ trường lạ của mẫu,
 * nút sao chép cú pháp `{{…}}` để dán vào Word (N6017).
 */
const props = defineProps<{ truongDangDung: readonly string[]; truongLa: readonly string[]; loaiVanBan?: LoaiVanBan }>()
const { t } = useI18n()
const thongBao = useThongBaoStore()
const { danhSach, loading } = useTruongTron(() => props.loaiVanBan ?? 'HOP_DONG')

const dangDung = computed(() => new Set(props.truongDangDung))
const nhom = computed(() => nhomTruongTron(danhSach.value))
const nhanNhom = (n: string) => (['DonVi', 'NguoiKy', 'NLD', 'HD', 'PhuCap', 'HeThong', 'PL', 'PhuCapPL'].includes(n) ? t(`vanBan.truong.nhom.${n}`) : n)

async function saoChep(truong: { ma: string; vongLap?: string | null }): Promise<void> {
  const cuPhap = cuPhapTruong(truong)
  try {
    await navigator.clipboard.writeText(cuPhap)
    thongBao.thongTin(t('thongBao.N6017', { truong: cuPhap }))
  } catch {
    thongBao.loi(t('thongBao.E0002'))
  }
}
</script>

<template>
  <WinCard :title="t('vanBan.truong.tieuDe')" :subtitle="t('vanBan.truong.moTa', VI_DU_TRUONG)" padding="sm">
    <div v-if="props.truongLa.length" class="mb-3 flex flex-wrap items-center gap-1.5 rounded-md bg-warning-bg px-3 py-2 text-sm text-warning-fg">
      <TriangleAlert :size="16" aria-hidden="true" />
      <span class="font-medium">{{ t('vanBan.mau.chiTiet.truongLa') }}:</span>
      <code v-for="m in props.truongLa" :key="m" class="font-mono text-xs">{{ m }}</code>
    </div>
    <WinSkeleton v-if="loading && danhSach.length === 0" class="h-40 w-full" />
    <div v-else class="flex flex-col gap-4">
      <section v-for="g in nhom" :key="g.nhom">
        <h3 class="mb-1 px-1 text-xs font-semibold text-fg-muted">{{ nhanNhom(g.nhom) }}</h3>
        <ul class="divide-y divide-stroke rounded-md border border-stroke">
          <li v-for="x in g.truong" :key="x.ma" class="flex items-center gap-2 px-3 py-1.5 text-sm">
            <Check
              :size="14" class="shrink-0" :class="dangDung.has(x.ma) ? 'text-success-fg' : 'invisible'"
              :aria-label="dangDung.has(x.ma) ? t('vanBan.truong.dangDung') : undefined"
            />
            <code class="min-w-0 flex-1 truncate font-mono text-[13px] text-fg">{{ cuPhapTruong(x) }}</code>
            <span v-if="x.dinhDangHoTro.length" class="hidden text-xs text-fg-muted md:inline">
              {{ t('vanBan.truong.dinhDang', { ds: x.dinhDangHoTro.join(', ') }) }}
            </span>
            <span class="w-16 text-xs text-fg-muted">{{ t(`vanBan.truong.kieu.${x.kieu}`) }}</span>
            <WinBadge v-if="x.batBuoc" variant="info" size="sm">{{ t('vanBan.truong.batBuoc') }}</WinBadge>
            <WinButton
              variant="subtle" size="sm" icon-only :icon="Copy" :aria-label="t('vanBan.truong.saoChep', { truong: x.ma })"
              :title="t('vanBan.truong.saoChep', { truong: x.ma })" @click="saoChep(x)"
            />
          </li>
        </ul>
      </section>
    </div>
  </WinCard>
</template>
