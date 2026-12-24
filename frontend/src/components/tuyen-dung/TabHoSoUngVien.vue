<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { KanbanSquare, Plus, Rows3, Search } from 'lucide-vue-next'
import { WinButton, WinComboBox, WinInfoBar, WinTextBox } from '@/components/ui'
import BangHoSo from './BangHoSo.vue'
import KanbanHoSo from './KanbanHoSo.vue'
import { useDanhSachHoSo } from '@/composables/useHoSoTuyenDung'
import { useQuyen } from '@/composables/useQuyen'
import { useTuKhoaTre } from '@/composables/useTrangCursor'
import { usePhieuDangTuyen } from '@/composables/useTuyenDung'
import { chuanHoaLoi } from '@/utils/loi'

/** Tab "Hồ sơ ứng viên" (F2E.2): chọn phiếu đang tuyển, tìm, Kanban ⇄ Bảng. Kanban nhớ chế độ theo người xem. */
const { t } = useI18n()
const { coQuyen } = useQuyen()
const duocSua = computed(() => coQuyen('TUYEN_DUNG.QUAN_LY'))

const KHOA_CHE_DO = 'hotelhr.tuyenDung.cheDo'
const docCheDo = (): 'kanban' | 'bang' => {
  try { return localStorage.getItem(KHOA_CHE_DO) === 'bang' ? 'bang' : 'kanban' } catch { return 'kanban' }
}
const cheDo = ref<'kanban' | 'bang'>(docCheDo())
function doiCheDo(v: 'kanban' | 'bang'): void {
  cheDo.value = v
  try { localStorage.setItem(KHOA_CHE_DO, v) } catch { /* bỏ qua – chỉ là tiện ích */ }
}

const phieuId = ref<number | null>(null)
const { luaChon: luaChonPhieu } = usePhieuDangTuyen()
const { tuKhoa, daAp } = useTuKhoaTre()
const { danhSach, loading, error } = useDanhSachHoSo(phieuId, daAp)
const router = useRouter()
/** Thêm hồ sơ mở trang riêng (không dùng drawer) – mang theo phiếu đang chọn. */
const themHoSo = () => router.push({ name: 'nhan-su.tuyen-dung.ho-so.tao', query: phieuId.value ? { phieu: String(phieuId.value) } : {} })
</script>

<template>
  <div class="flex flex-col gap-3">
    <div class="flex flex-wrap items-end gap-2">
      <WinComboBox
        v-model="phieuId" :options="luaChonPhieu" :label="t('tuyenDung.hoSo.chonPhieu')" :placeholder="t('tuyenDung.hoSo.tatCaPhieu')"
        clearable class="w-80 max-sm:w-full"
      />
      <WinTextBox v-model="tuKhoa" type="search" :icon="Search" :placeholder="t('tuyenDung.hoSo.timKiem')" :aria-label="t('chung.timKiem')" clearable class="w-64 max-sm:w-full" />
      <div class="ml-auto flex items-center gap-2">
        <div class="inline-flex rounded border border-stroke bg-control p-0.5" role="group" :aria-label="t('tuyenDung.tab.hoSo')">
          <WinButton
            v-for="c in (['kanban', 'bang'] as const)" :key="c" size="sm" :variant="cheDo === c ? 'standard' : 'subtle'"
            :icon="c === 'kanban' ? KanbanSquare : Rows3" :aria-pressed="cheDo === c" @click="doiCheDo(c)"
          >
            {{ t(`tuyenDung.hoSo.cheDo.${c}`) }}
          </WinButton>
        </div>
        <WinButton v-if="duocSua" variant="accent" :icon="Plus" @click="themHoSo">{{ t('tuyenDung.hoSo.taoMoi') }}</WinButton>
      </div>
    </div>
    <WinInfoBar v-if="error" severity="error" :message="chuanHoaLoi(error).message" />
    <KanbanHoSo v-if="cheDo === 'kanban'" :ds="danhSach" :duoc-sua="duocSua" />
    <BangHoSo v-else :ds="danhSach" :loading="loading" />
  </div>
</template>
