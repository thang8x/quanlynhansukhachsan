<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { CheckCircle2, ChevronLeft, ChevronRight, FileWarning, Hourglass, Inbox, Lock, LockOpen } from 'lucide-vue-next'
import { WinBadge, WinButton, WinSkeleton } from '@/components/ui'
import type { StatusVariant } from '@/types/ui'
import type { TrangThaiKyDonTuFieldsFragment, TrangThaiKyLuong } from '@/graphql/generated/graphql'
import { dinhDangNgay, dinhDangNgayGio } from '@/utils/dinhDang'
import { conViecDo, type Ky } from '@/utils/kyDonTu'

/**
 * Dải kỳ đơn từ (module-4/05 §3.8): bước kỳ ◀ ▶, trạng thái, việc dở (link tới danh sách cần xử lý) và nút chốt / mở khóa.
 * Nút chốt tắt khi còn việc dở; quyền BANG_CONG.CHOT / MO_KHOA do trang truyền vào (backend vẫn kiểm).
 */
const props = defineProps<{
  ky: Ky; trangThai: TrangThaiKyDonTuFieldsFragment | null; loading: boolean; coQuyenChot: boolean; coQuyenMoKhoa: boolean
}>()
const emit = defineEmits<{ doiKy: [delta: number]; chot: []; moKhoa: [] }>()
const { t } = useI18n()

const BIEN_THE: Record<TrangThaiKyLuong, StatusVariant> = { MO: 'info', DA_CHOT_CONG: 'success', DA_KHOA: 'neutral' }
const biChan = computed(() => props.trangThai != null && conViecDo(props.trangThai))
const viecDo = computed(() => {
  const k = props.trangThai
  if (!k) return []
  return [
    { khoa: 'cho', so: k.donChoDuyet, nhan: t('kyDonTu.viecDo.donCho'), icon: Inbox, to: { name: 'don-tu.duyet' }, chan: true },
    { khoa: 'xn', so: k.phieuChuaXacNhan, nhan: t('kyDonTu.viecDo.phieuChuaXn'), icon: Hourglass, to: { name: 'don-tu.tang-ca' }, chan: true },
    { khoa: 'giay', so: k.donThieuGiayTo, nhan: t('kyDonTu.viecDo.thieuGiayTo'), icon: FileWarning, to: { name: 'don-tu.nghi-phep' }, chan: false },
  ]
})
</script>

<template>
  <section class="win-layer flex flex-col gap-4 p-4" :aria-label="t('kyDonTu.ky', props.ky)">
    <div class="flex flex-wrap items-center gap-x-6 gap-y-3">
      <div class="flex items-center gap-1">
        <WinButton variant="subtle" size="sm" :icon="ChevronLeft" :aria-label="t('kyDonTu.kyTruoc')" @click="emit('doiKy', -1)" />
        <div class="min-w-36 px-1 text-center">
          <p class="text-xl font-semibold tabular-nums text-fg">{{ t('kyDonTu.ky', props.ky) }}</p>
          <p v-if="props.trangThai" class="text-xs tabular-nums text-fg-muted">
            {{ t('kyDonTu.khoang', { tu: dinhDangNgay(props.trangThai.tuNgay), den: dinhDangNgay(props.trangThai.denNgay) }) }}
          </p>
        </div>
        <WinButton variant="subtle" size="sm" :icon="ChevronRight" :aria-label="t('kyDonTu.kySau')" @click="emit('doiKy', 1)" />
      </div>

      <div v-if="props.trangThai" class="flex flex-col gap-0.5">
        <WinBadge :variant="BIEN_THE[props.trangThai.trangThai]" dot>{{ t(`kyDonTu.trangThai.${props.trangThai.trangThai}`) }}</WinBadge>
        <span v-if="props.trangThai.thoiDiemChot" class="text-xs text-fg-muted">
          {{ t('kyDonTu.daChotLuc', { luc: dinhDangNgayGio(props.trangThai.thoiDiemChot) }) }}
        </span>
      </div>

      <div class="ml-auto flex flex-wrap gap-2">
        <slot name="hanh-dong" />
        <WinButton
          v-if="props.trangThai?.trangThai === 'MO' && props.coQuyenChot" variant="accent" :icon="Lock" :disabled="biChan"
          :title="biChan ? t('kyDonTu.chotBiChan') : undefined" @click="emit('chot')"
        >
          {{ t('kyDonTu.chot') }}
        </WinButton>
        <WinButton
          v-if="props.trangThai?.trangThai === 'DA_CHOT_CONG' && props.coQuyenMoKhoa" :icon="LockOpen" @click="emit('moKhoa')"
        >
          {{ t('kyDonTu.moKhoa') }}
        </WinButton>
      </div>
    </div>

    <WinSkeleton v-if="props.loading && !props.trangThai" class="h-14 w-full" />
    <div v-else-if="props.trangThai?.trangThai === 'MO'" class="border-t border-stroke pt-3">
      <h2 class="mb-2 text-sm font-semibold text-fg-muted">{{ t('kyDonTu.viecDo.tieuDe') }}</h2>
      <p v-if="!biChan && props.trangThai.donThieuGiayTo === 0" class="flex items-center gap-2 text-sm text-success-fg">
        <CheckCircle2 class="size-4" :stroke-width="1.75" aria-hidden="true" />{{ t('kyDonTu.viecDo.xong') }}
      </p>
      <ul v-else class="grid gap-2 sm:grid-cols-3">
        <li v-for="v in viecDo" :key="v.khoa">
          <RouterLink
            :to="v.to"
            class="flex items-center gap-3 rounded-md px-3 py-2 transition-colors duration-150 hover:bg-subtle focus-visible:outline-2 focus-visible:outline-accent"
          >
            <component
              :is="v.icon" class="size-5 shrink-0" :stroke-width="1.75" aria-hidden="true"
              :class="v.so === 0 ? 'text-fg-subtle' : v.chan ? 'text-danger-fg' : 'text-warning-fg'"
            />
            <span class="text-2xl font-semibold tabular-nums" :class="v.so === 0 ? 'text-fg-subtle' : 'text-fg'">{{ v.so }}</span>
            <span class="text-xs leading-snug text-fg-muted">{{ v.nhan }}</span>
          </RouterLink>
        </li>
      </ul>
    </div>
  </section>
</template>
