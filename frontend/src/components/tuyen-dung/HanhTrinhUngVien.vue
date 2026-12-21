<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { Check, X } from 'lucide-vue-next'
import type { TrangThaiHoSoTuyenDung } from '@/graphql/generated/graphql'
import { dinhDangNgay } from '@/utils/dinhDang'
import { CHANG_HANH_TRINH, dungHanhTrinh, type DongLichSu, type TienDoChang } from '@/utils/tuyenDung'

/**
 * Hành trình ứng viên – điểm nhấn của màn tuyển dụng (05 §3.8): 6 chặng nối liền dạng viên nang.
 * `gon`: 6 vạch 4px (thẻ kanban, dòng bảng). `day-du`: nhãn chặng, ngày đến, tiến độ con trong chặng hiện tại
 * (thanh lấp dần – chuyển động duy nhất của màn, tắt khi giảm chuyển động).
 */
const props = withDefaults(
  defineProps<{
    trangThai: TrangThaiHoSoTuyenDung
    lichSu?: readonly DongLichSu[]
    tienDo?: TienDoChang | null
    bienThe?: 'gon' | 'day-du'
  }>(),
  { lichSu: () => [], tienDo: null, bienThe: 'gon' },
)
const { t } = useI18n()

const ht = computed(() => dungHanhTrinh(props.trangThai, props.lichSu))
const ten = (tt: TrangThaiHoSoTuyenDung) => t(`tuyenDung.enum.trangThaiHoSo.${tt}`)
const viTri = computed(() => CHANG_HANH_TRINH.indexOf(props.trangThai))

/** Mô tả cho trình đọc màn hình (thanh gọn chỉ là hình). */
const moTa = computed(() =>
  props.trangThai === 'KHONG_TUYEN'
    ? ht.value.dungO ? t('tuyenDung.hanhTrinh.dungO', { ten: ten(ht.value.dungO) }) : t('tuyenDung.hanhTrinh.khongTuyen')
    : t('tuyenDung.hanhTrinh.moTa', { buoc: viTri.value + 1, tong: CHANG_HANH_TRINH.length, ten: ten(props.trangThai) }),
)

/** Độ lấp của viên nang: xong = đầy, hiện tại = theo tiến độ con (tối thiểu 12% để thấy được), còn lại = rỗng. */
function doLap(tinhTrang: string): number {
  if (tinhTrang === 'xong' || tinhTrang === 'dung') return 100
  if (tinhTrang !== 'hienTai') return 0
  return Math.max(12, Math.round((props.tienDo?.tiLe ?? 0.5) * 100))
}
const mauLap = (tinhTrang: string) => (tinhTrang === 'dung' ? 'bg-danger-fg' : 'bg-accent')
const mauNen = (tinhTrang: string) =>
  tinhTrang === 'hienTai' ? 'bg-accent-soft' : tinhTrang === 'boQua' ? 'bg-subtle' : 'bg-subtle-hover'
</script>

<template>
  <!-- Bản gọn: 6 vạch -->
  <div v-if="props.bienThe === 'gon'" class="flex w-full items-center gap-0.5" role="img" :aria-label="moTa" :title="moTa">
    <span
      v-for="c in ht.chang"
      :key="c.trangThai"
      class="relative h-1 flex-1 overflow-hidden rounded-full"
      :class="mauNen(c.tinhTrang)"
    >
      <span class="absolute inset-y-0 left-0 rounded-full" :class="mauLap(c.tinhTrang)" :style="{ width: `${doLap(c.tinhTrang)}%` }" />
    </span>
  </div>

  <!-- Bản đầy đủ: nhãn + ngày + tiến độ con -->
  <figure v-else class="flex flex-col gap-2" :aria-label="t('tuyenDung.hanhTrinh.nhan')">
    <ol class="grid grid-cols-6 gap-1">
      <li v-for="c in ht.chang" :key="c.trangThai" class="flex min-w-0 flex-col gap-1.5" :aria-current="c.tinhTrang === 'hienTai' ? 'step' : undefined">
        <span class="relative h-2 overflow-hidden rounded-full" :class="mauNen(c.tinhTrang)">
          <span
            class="absolute inset-y-0 left-0 rounded-full transition-[width] duration-500 ease-out motion-reduce:transition-none"
            :class="mauLap(c.tinhTrang)"
            :style="{ width: `${doLap(c.tinhTrang)}%` }"
          />
        </span>
        <span
          class="flex items-center gap-1 truncate text-xs"
          :class="[
            c.tinhTrang === 'hienTai' ? 'font-semibold text-fg' : c.tinhTrang === 'dung' ? 'font-semibold text-danger-fg' : 'text-fg-muted',
            c.tinhTrang === 'hienTai' || c.tinhTrang === 'dung' ? '' : 'max-sm:hidden',
          ]"
        >
          <Check v-if="c.tinhTrang === 'xong'" :size="12" :stroke-width="2.25" class="shrink-0 text-accent" aria-hidden="true" />
          <X v-else-if="c.tinhTrang === 'dung'" :size="12" :stroke-width="2.25" class="shrink-0" aria-hidden="true" />
          <span class="truncate">{{ ten(c.trangThai) }}</span>
        </span>
        <span v-if="c.den" class="truncate text-[11px] tabular-nums text-fg-subtle max-sm:hidden">
          {{ t('tuyenDung.hanhTrinh.den', { ngay: dinhDangNgay(c.den) }) }}
        </span>
      </li>
    </ol>
    <figcaption class="text-xs text-fg-muted" aria-live="polite">
      {{ moTa }}<template v-if="props.tienDo"> – <span class="text-accent">{{ t(`tuyenDung.hanhTrinh.con.${props.tienDo.khoa}`, props.tienDo.thamSo ?? {}) }}</span></template>
    </figcaption>
  </figure>
</template>
