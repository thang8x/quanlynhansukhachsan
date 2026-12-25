<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { CalendarClock } from 'lucide-vue-next'
import { WinButton } from '@/components/ui'
import BadgeTrangThaiDon from '@/components/don-tu/don/BadgeTrangThaiDon.vue'
import type { DonTrenLich, HangLich } from '@/composables/useLichNghiPhep'
import { useMoTaDon } from '@/composables/useMoTaDon'
import { dinhDangNgay } from '@/utils/dinhDang'
import { congNgay, dauTuan, nhomTheoTuan } from '@/utils/donNghi'

/**
 * Chế độ danh sách của lịch nghỉ phép (module-4/05 §3.11): nhóm theo tuần của ngày bắt đầu, sắp theo ngày rồi tên NV;
 * đơn vắt qua tuần sau kèm nhãn "→ dd/MM". Nút "Đổi thời gian" là cách thay kéo thả cho bàn phím / điện thoại.
 */
interface Dong { don: DonTrenLich; hang: HangLich }
const props = defineProps<{ hang: HangLich[] }>()
const emit = defineEmits<{ chonDon: [id: number]; doiThoiGian: [don: DonTrenLich, nhanVienId: number] }>()
const { t } = useI18n()
const { khoang, soLuong } = useMoTaDon()

const nhom = computed(() => nhomTheoTuan<Dong>(
  props.hang.flatMap((h) => h.don.map((don) => ({ don, hang: h }))),
  (x) => x.don.tuNgay, (x) => x.hang.nhanVien.hoTen,
))
const vatTuan = (d: DonTrenLich) => dauTuan(d.denNgay) !== dauTuan(d.tuNgay)
</script>

<template>
  <div class="flex flex-col gap-4">
    <section v-for="n in nhom" :key="n.tuan" class="win-layer overflow-hidden">
      <h2 class="border-b border-stroke bg-subtle/60 px-4 py-2 text-sm font-semibold text-fg">
        {{ t('donTu.lich.tuan', { tu: dinhDangNgay(n.tuan), den: dinhDangNgay(congNgay(n.tuan, 6)) }) }}
      </h2>
      <ul>
        <li
          v-for="x in n.muc" :key="x.don.id"
          class="grid cursor-pointer items-center gap-x-4 gap-y-1 border-b border-stroke/60 px-4 py-2 text-sm transition-colors duration-150 last:border-b-0 hover:bg-subtle-hover sm:grid-cols-[minmax(10rem,1fr)_8rem_minmax(9rem,1fr)_minmax(12rem,1.4fr)_6rem_9rem_auto]"
          tabindex="0" role="button" @click="emit('chonDon', x.don.id)" @keydown.enter="emit('chonDon', x.don.id)"
        >
          <span class="font-semibold text-fg">{{ x.hang.nhanVien.hoTen }}</span>
          <span class="text-fg-muted">{{ x.hang.nhanVien.tenBoPhan }}</span>
          <span class="text-fg">{{ x.don.loaiNghiPhep.ten }}</span>
          <span class="text-fg">
            {{ khoang(x.don) }}
            <span v-if="vatTuan(x.don)" class="text-xs text-fg-muted">{{ t('donTu.lich.den', { ngay: dinhDangNgay(x.don.denNgay).slice(0, 5) }) }}</span>
          </span>
          <span class="tabular-nums sm:text-right">{{ soLuong(x.don) }}</span>
          <span><BadgeTrangThaiDon :trang-thai="x.don.trangThai" /></span>
          <span class="sm:text-right">
            <WinButton
              v-if="x.don.doiThoiGian" size="sm" variant="subtle" :icon="CalendarClock"
              @click.stop="emit('doiThoiGian', x.don, x.hang.nhanVien.id)"
            >
              {{ t('donTu.thaoTac.doiThoiGian') }}
            </WinButton>
          </span>
        </li>
      </ul>
    </section>
  </div>
</template>
