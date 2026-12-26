<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinButton, WinCheckbox, WinInfoBar, WinModal, WinSpinner } from '@/components/ui'
import { useGhiLich, useXemTruocSinhLich } from '@/composables/useLichLamViec'
import type { SinhLichInput } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { dinhDangNgay } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/** Hộp thoại sinh lịch theo mẫu (module-5/05 §3.5): chọn kíp, ghi đè nháp phân tay, xem trước số ô rồi sinh. */
const props = defineProps<{ boPhanId: number; tuNgay: string; denNgay: string; kip: readonly { id: number; ma: string; ten: string }[] }>()
const open = defineModel<boolean>('open', { required: true })
const { t } = useI18n()
const thongBao = useThongBaoStore()
const ghi = useGhiLich()

const kipChon = ref<number[]>([])
const ghiDe = ref(false)
watch(open, (v) => { if (v) { kipChon.value = props.kip.map((k) => k.id); ghiDe.value = false } })

const input = computed<SinhLichInput | null>(() => (open.value && kipChon.value.length
  ? { boPhanId: props.boPhanId, kipIds: kipChon.value, tuNgay: props.tuNgay, denNgay: props.denNgay, ghiDeNhap: ghiDe.value }
  : null))
const { ketQua, loading, error } = useXemTruocSinhLich(input)

function doiKip(id: number, co: boolean): void {
  kipChon.value = co ? [...kipChon.value, id] : kipChon.value.filter((x) => x !== id)
}

async function sinh(): Promise<void> {
  if (!input.value) return
  try {
    const kq = await ghi.sinhTheoMauAsync(input.value)
    thongBao.thanhCong(t('thongBao.N8008', { n: kq.soThem + kq.soCapNhat }))
    if (kq.soChan || kq.soCanhBao) thongBao.canhBao(t('lich.sinh.viPham', { chan: kq.soChan, canhBao: kq.soCanhBao }))
    open.value = false
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  }
}
</script>

<template>
  <WinModal
    v-model:open="open" :title="t('lich.sinh.tieuDe')" :subtitle="`${dinhDangNgay(tuNgay)} – ${dinhDangNgay(denNgay)}`"
    :persistent="ghi.dangLuu.value"
  >
    <div class="flex flex-col gap-4">
      <p class="text-sm text-fg-muted">{{ t('lich.sinh.moTa') }}</p>
      <fieldset class="flex flex-col gap-2">
        <legend class="mb-1 text-sm font-semibold text-fg">{{ t('lich.sinh.kip') }}</legend>
        <WinCheckbox
          v-for="k in kip" :key="k.id" :model-value="kipChon.includes(k.id)" :label="`${k.ma} – ${k.ten}`"
          @update:model-value="doiKip(k.id, $event)"
        />
      </fieldset>
      <WinCheckbox v-model="ghiDe" :label="t('lich.sinh.ghiDe')" />
      <div class="min-h-12 rounded-md bg-subtle p-3 text-sm" aria-live="polite">
        <WinSpinner v-if="loading" size="sm" />
        <WinInfoBar v-else-if="error" severity="error" :message="chuanHoaLoi(error).message" />
        <template v-else-if="ketQua">
          <p class="font-semibold text-fg">{{ t('lich.sinh.ketQua', ketQua) }}</p>
          <p v-if="ketQua.soChan || ketQua.soCanhBao" class="mt-1 text-warning-fg">
            {{ t('lich.sinh.viPham', { chan: ketQua.soChan, canhBao: ketQua.soCanhBao }) }}
          </p>
        </template>
      </div>
    </div>
    <template #footer>
      <WinButton :disabled="ghi.dangLuu.value" @click="open = false">{{ t('chung.huy') }}</WinButton>
      <WinButton
        variant="accent" :loading="ghi.dangLuu.value" :disabled="!input || !ketQua || ketQua.soThem + ketQua.soCapNhat === 0"
        @click="sinh"
      >
        {{ t('lich.sinh.xacNhan') }}
      </WinButton>
    </template>
  </WinModal>
</template>
