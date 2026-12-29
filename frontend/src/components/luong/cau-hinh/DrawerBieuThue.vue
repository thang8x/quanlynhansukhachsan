<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { Plus, Trash2 } from 'lucide-vue-next'
import { WinButton, WinDatePicker, WinDrawer, WinInfoBar, WinNumberBox } from '@/components/ui'
import { useGhiCauHinhLuong } from '@/composables/useCauHinhLuong'
import type { PhienBanBieuThueFieldsFragment } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { dinhDangNgay, dinhDangTien } from '@/utils/dinhDang'
import { SO_BAC_THUE_TOI_DA, kiemTraBieuThue, sangInputBacThue, type DongBacThue } from '@/utils/formLuong'
import { docSoTien } from '@/utils/formQuyetDinh'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Drawer lưới bậc thuế (FR-CH-02): `mau` = phiên bản để chép bậc; `suaNgay` = sửa đúng phiên bản chưa dùng (khóa ngày).
 * Người dùng nhập "Đến" + thuế suất; "Từ" tự nối theo bậc trước, bậc cuối không trần (kiểm phía client E9004).
 */
const props = defineProps<{ mau: PhienBanBieuThueFieldsFragment | null; suaNgay: string | null }>()
const open = defineModel<boolean>('open', { required: true })
const { t } = useI18n()
const thongBao = useThongBaoStore()
const ghi = useGhiCauHinhLuong()

const ngay = ref('')
const dong = ref<DongBacThue[]>([])
const loi = ref('')
watch(open, (v) => {
  if (!v) return
  ngay.value = props.suaNgay ?? ''
  dong.value = (props.mau?.bac ?? []).map((b) => ({ thuNhapDen: b.thuNhapDen == null ? '' : String(b.thuNhapDen), thueSuat: String(b.thueSuat) }))
  if (!dong.value.length) dong.value = [{ thuNhapDen: '', thueSuat: '' }]
  loi.value = ''
}, { immediate: true })

/** "Từ" của từng bậc theo "Đến" bậc trước – chỉ để hiển thị. */
const tu = computed(() => dong.value.map((_, i) => (i === 0 ? 0 : docSoTien(dong.value[i - 1]!.thuNhapDen))))

function themBac(): void {
  if (dong.value.length < SO_BAC_THUE_TOI_DA) dong.value.push({ thuNhapDen: '', thueSuat: '' })
}

async function luu(): Promise<void> {
  const ma = kiemTraBieuThue(ngay.value, dong.value)
  if (ma) {
    loi.value = ma === 'E0010' ? t('thongBao.E0010', { truong: t('luong.cauHinh.bieuThue.ngayHieuLuc') }) : t(`thongBao.${ma}`)
    return
  }
  loi.value = ''
  try {
    const kq = await ghi.luuBieuThueAsync(ngay.value, sangInputBacThue(dong.value))
    thongBao.thanhCong(t('thongBao.N9011', { ngay: dinhDangNgay(kq.ngayHieuLuc) }))
    open.value = false
  } catch (e) {
    loi.value = chuanHoaLoi(e).message
  }
}
</script>

<template>
  <WinDrawer
    v-model:open="open" width="640px" :persistent="ghi.dangLuu.value"
    :title="suaNgay ? t('luong.cauHinh.bieuThue.suaPhienBan') : t('luong.cauHinh.bieuThue.taoMoi')"
    :subtitle="t('luong.cauHinh.bieuThue.tieuDeForm')"
  >
    <form class="flex flex-col gap-4" novalidate @submit.prevent="luu">
      <WinInfoBar v-if="loi" severity="error" :message="loi" />
      <WinDatePicker
        v-model="ngay" :label="t('luong.cauHinh.bieuThue.ngayHieuLuc')" :hint="t('luong.cauHinh.bieuThue.goiY')"
        :disabled="suaNgay !== null" required
      />
      <table class="w-full text-sm">
        <thead>
          <tr class="border-b border-stroke text-left text-xs text-fg-muted">
            <th scope="col" class="w-12 py-2 font-medium">{{ t('luong.cauHinh.bieuThue.cot.bac') }}</th>
            <th scope="col" class="py-2 text-right font-medium">{{ t('luong.cauHinh.bieuThue.cot.tu') }}</th>
            <th scope="col" class="w-44 py-2 pl-3 font-medium">{{ t('luong.cauHinh.bieuThue.cot.den') }}</th>
            <th scope="col" class="w-28 py-2 pl-3 font-medium">{{ t('luong.cauHinh.bieuThue.cot.thueSuat') }}</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="(d, i) in dong" :key="i" class="border-b border-stroke/60 align-middle">
            <td class="py-2 tabular-nums">{{ i + 1 }}</td>
            <td class="py-2 text-right tabular-nums text-fg-muted">{{ dinhDangTien(tu[i] ?? null) }}</td>
            <td class="py-2 pl-3">
              <span v-if="i === dong.length - 1" class="text-fg-muted">{{ t('luong.cauHinh.bieuThue.khongTran') }}</span>
              <WinNumberBox v-else v-model="d.thuNhapDen" :suffix="t('chung.donVi.tien')" :aria-label="`${t('luong.cauHinh.bieuThue.cot.den')} ${i + 1}`" />
            </td>
            <td class="py-2 pl-3">
              <WinNumberBox v-model="d.thueSuat" :decimals="2" :min="0" :max="100" suffix="%" :aria-label="`${t('luong.cauHinh.bieuThue.cot.thueSuat')} ${i + 1}`" />
            </td>
          </tr>
        </tbody>
      </table>
      <div class="flex gap-2">
        <WinButton size="sm" :icon="Plus" :disabled="dong.length >= SO_BAC_THUE_TOI_DA" @click="themBac">
          {{ t('luong.cauHinh.bieuThue.themBac') }}
        </WinButton>
        <WinButton size="sm" variant="subtle" :icon="Trash2" :disabled="dong.length <= 1" @click="dong.pop()">
          {{ t('luong.cauHinh.bieuThue.xoaBac') }}
        </WinButton>
      </div>
    </form>
    <template #footer>
      <WinButton :disabled="ghi.dangLuu.value" @click="open = false">{{ t('chung.huy') }}</WinButton>
      <WinButton variant="accent" :loading="ghi.dangLuu.value" @click="luu">{{ t('chung.luu') }}</WinButton>
    </template>
  </WinDrawer>
</template>
