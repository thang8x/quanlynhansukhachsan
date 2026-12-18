<script setup lang="ts">
import { computed } from 'vue'
import { RouterLink } from 'vue-router'
import { ArrowRight, Building2, Pencil, Power, PowerOff, Stamp } from 'lucide-vue-next'
import { WinBadge, WinButton, WinCard, WinSkeleton } from '@/components/ui'
import { NHAN_NHOM_LAO_DONG, useChucDanh } from '@/composables/useToChuc'
import { useQuyen } from '@/composables/useQuyen'
import type { BoPhanFieldsFragment } from '@/graphql/generated/graphql'
import { tongNhanVien } from '@/utils/cayBoPhan'

/** Thẻ chi tiết bộ phận bên phải cây (module-2/05 §3.1). */
const props = defineProps<{ boPhan: BoPhanFieldsFragment; tatCa: readonly BoPhanFieldsFragment[] }>()
const emit = defineEmits<{ sua: []; doiTrangThai: [] }>()

const { coQuyen } = useQuyen()
const quanLy = computed(() => coQuyen('TO_CHUC.QUAN_LY'))
const lapQuyetDinh = computed(() => coQuyen('QUYET_DINH.QUAN_LY'))
const xemNhanVien = computed(() => coQuyen('NHAN_VIEN.XEM', 'BO_PHAN'))

const cha = computed(() => props.tatCa.find((b) => b.id === props.boPhan.boPhanChaId) ?? null)
const tongNv = computed(() => tongNhanVien(props.tatCa, props.boPhan.id))
const coCon = computed(() => props.tatCa.some((b) => b.boPhanChaId === props.boPhan.id))

// Chỉ chức danh gắn trực tiếp với bộ phận này (query trả cả của cấp trên – BR-06)
const { danhSach: dsChucDanh, loading: dangTaiChucDanh } = useChucDanh(() => props.boPhan.id)
const chucDanhRieng = computed(() => dsChucDanh.value.filter((c) => c.boPhanId === props.boPhan.id))
const chucDanhKeThua = computed(() => dsChucDanh.value.filter((c) => c.boPhanId !== props.boPhan.id))
</script>

<template>
  <WinCard :title="props.boPhan.ten" :icon="Building2">
    <template #actions>
      <WinBadge v-if="!props.boPhan.dangHoatDong" variant="neutral" dot>Đã ngừng</WinBadge>
      <template v-if="quanLy">
        <WinButton variant="subtle" size="sm" :icon="Pencil" @click="emit('sua')">Sửa</WinButton>
        <WinButton variant="subtle" size="sm" :icon="props.boPhan.dangHoatDong ? PowerOff : Power" @click="emit('doiTrangThai')">
          {{ props.boPhan.dangHoatDong ? 'Ngừng' : 'Kích hoạt' }}
        </WinButton>
      </template>
    </template>

    <dl class="grid grid-cols-[max-content_1fr] gap-x-8 gap-y-3 text-sm">
      <dt class="text-fg-muted">Mã</dt>
      <dd class="font-mono">{{ props.boPhan.ma }}</dd>
      <dt class="text-fg-muted">Thuộc</dt>
      <dd>{{ cha?.ten ?? '(Cấp cao nhất)' }}</dd>
      <dt class="text-fg-muted">Nhóm lao động</dt>
      <dd>{{ NHAN_NHOM_LAO_DONG[props.boPhan.nhomLaoDongMacDinh] }}</dd>
      <dt class="text-fg-muted">Vận hành</dt>
      <dd class="flex flex-wrap gap-2">
        <WinBadge :variant="props.boPhan.vanHanh24x7 ? 'info' : 'neutral'">{{ props.boPhan.vanHanh24x7 ? '24/7' : 'Giờ hành chính' }}</WinBadge>
        <WinBadge v-if="props.boPhan.huongServiceCharge" variant="brass">Hưởng service charge</WinBadge>
      </dd>
      <dt class="text-fg-muted">Trưởng bộ phận</dt>
      <dd class="flex flex-wrap items-center gap-3">
        <span v-if="props.boPhan.truongBoPhan">
          {{ props.boPhan.truongBoPhan.hoTen }}
          <span class="text-fg-muted">({{ props.boPhan.truongBoPhan.maNhanVien }})</span>
        </span>
        <span v-else class="text-fg-muted">Chưa bổ nhiệm</span>
        <RouterLink
          v-if="lapQuyetDinh"
          :to="{ name: 'nhan-su.quyet-dinh', query: { loai: 'BO_NHIEM', boPhanId: props.boPhan.id } }"
          class="inline-flex items-center gap-1 text-accent hover:underline"
        >
          <Stamp :size="14" :stroke-width="1.75" aria-hidden="true" /> Lập QĐ bổ nhiệm
        </RouterLink>
      </dd>
      <dt class="text-fg-muted">Nhân viên đang làm</dt>
      <dd class="flex flex-wrap items-center gap-3">
        <span>
          <strong>{{ tongNv }}</strong>
          <span v-if="coCon" class="text-fg-muted"> (trực tiếp {{ props.boPhan.soNhanVienDangLam }}, gồm bộ phận con)</span>
        </span>
        <RouterLink
          v-if="xemNhanVien"
          :to="{ name: 'nhan-su.nhan-vien', query: { boPhanId: props.boPhan.id } }"
          class="inline-flex items-center gap-1 text-accent hover:underline"
        >
          Xem danh sách <ArrowRight :size="14" :stroke-width="1.75" aria-hidden="true" />
        </RouterLink>
      </dd>
    </dl>

    <section class="mt-5 border-t border-stroke pt-4" aria-labelledby="tieu-de-chuc-danh">
      <h3 id="tieu-de-chuc-danh" class="mb-2 text-sm font-semibold">Chức danh</h3>
      <WinSkeleton v-if="dangTaiChucDanh && !dsChucDanh.length" :lines="2" />
      <template v-else>
        <p v-if="!chucDanhRieng.length && !chucDanhKeThua.length" class="text-sm text-fg-muted">Chưa có chức danh.</p>
        <ul v-if="chucDanhRieng.length" class="flex flex-wrap gap-2">
          <li v-for="c in chucDanhRieng" :key="c.id"><WinBadge variant="accent">{{ c.ten }}</WinBadge></li>
        </ul>
        <p v-if="chucDanhKeThua.length" class="mt-2 text-xs text-fg-muted">
          Dùng chung từ cấp trên: {{ chucDanhKeThua.map((c) => c.ten).join(' · ') }}
        </p>
      </template>
    </section>
  </WinCard>
</template>
