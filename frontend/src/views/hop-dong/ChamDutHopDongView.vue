<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { RouterLink, useRouter } from 'vue-router'
import { ArrowLeft, ShieldAlert, XCircle } from 'lucide-vue-next'
import {
  WinButton, WinCard, WinComboBox, WinDatePicker, WinDialog, WinEmptyState, WinInfoBar, WinSkeleton, WinTextArea,
} from '@/components/ui'
import BadgeTrangThaiHopDong from '@/components/hop-dong/BadgeTrangThaiHopDong.vue'
import { useChamDutHopDong } from '@/composables/usePhuLuc'
import { useChiTietHopDong } from '@/composables/useHopDong'
import { useQuyen } from '@/composables/useQuyen'
import type { LyDoChamDutHopDong } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { LuaChon } from '@/types/ui'
import { dinhDangNgay, sangLocalDate } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Chấm dứt HĐ thủ công (05 §3.11, BR-43): chỉ "Chuyển HĐ chính thức" hoặc "Khác" – nghỉ việc phải lập QĐ thôi việc
 * (backend chặn E6016). Ngày chấm dứt nằm trong thời hạn HĐ; xác nhận Q6006, xong N6010 ⇒ về chi tiết HĐ.
 */
const props = defineProps<{ id: number }>()
const { t } = useI18n()
const router = useRouter()
const thongBao = useThongBaoStore()
const { coQuyen } = useQuyen()
const { hopDong, loading, error } = useChiTietHopDong(() => props.id)
const ghi = useChamDutHopDong()

const LY_DO: readonly LyDoChamDutHopDong[] = ['CHUYEN_CHINH_THUC', 'KHAC']
const luaChonLyDo = computed<LuaChon<LyDoChamDutHopDong>[]>(() => LY_DO.map((v) => ({ value: v, label: t(`phuLuc.lyDoChamDut.${v}`) })))
const ngay = ref(sangLocalDate(new Date()))
const lyDoLoai = ref<LyDoChamDutHopDong | null>('CHUYEN_CHINH_THUC')
const lyDo = ref('')
const daGui = ref(false)
const moXacNhan = ref(false)
const loiChung = ref('')

const loiTai = computed(() => (error.value ? chuanHoaLoi(error.value) : null))
const chamDutDuoc = computed(() => !!hopDong.value?.hanhDongDuocPhep.includes('CHAM_DUT'))
const loiNgay = computed(() => {
  const hd = hopDong.value
  if (!daGui.value || !hd) return undefined
  if (!ngay.value) return t('thongBao.E0010', { truong: t('phuLuc.chamDut.ngay') })
  return ngay.value < hd.ngayHieuLuc || (hd.ngayHetHan && ngay.value > hd.ngayHetHan) ? t('phuLuc.chamDut.ngoaiThoiHan') : undefined
})
const loiLyDoLoai = computed(() => (daGui.value && !lyDoLoai.value ? t('thongBao.E0010', { truong: t('phuLuc.chamDut.lyDoLoai') }) : undefined))
const loiLyDo = computed(() => (daGui.value && lyDoLoai.value === 'KHAC' && !lyDo.value.trim() ? t('thongBao.E6011') : undefined))

function moHoi(): void {
  daGui.value = true
  loiChung.value = ''
  if (loiNgay.value || loiLyDoLoai.value || loiLyDo.value) return
  moXacNhan.value = true
}
async function chamDut(): Promise<void> {
  const hd = hopDong.value
  if (!hd || !lyDoLoai.value) return
  try {
    await ghi.chamDutAsync({
      id: hd.id, rowVersion: hd.rowVersion, ngayChamDut: ngay.value, lyDoLoai: lyDoLoai.value, lyDo: lyDo.value.trim() || null,
    })
    thongBao.thanhCong(t('thongBao.N6010', { so: hd.soHopDong }))
    void router.push({ name: 'nhan-su.hop-dong.chi-tiet', params: { id: hd.id } })
  } catch (e) {
    loiChung.value = chuanHoaLoi(e).message
  } finally {
    moXacNhan.value = false
  }
}
const veHopDong = () => void router.push({ name: 'nhan-su.hop-dong.chi-tiet', params: { id: props.id } })
</script>

<template>
  <div class="flex flex-col gap-4">
    <div>
      <WinButton variant="subtle" size="sm" :icon="ArrowLeft" @click="veHopDong">{{ hopDong?.soHopDong ?? t('hopDong.lap.quayLai') }}</WinButton>
    </div>

    <WinEmptyState v-if="loiTai" :icon="ShieldAlert" :title="t('hopDong.chiTiet.khongTimThay')" :description="loiTai.message" />
    <WinSkeleton v-else-if="!hopDong && loading" class="h-48 w-full" />

    <template v-else-if="hopDong">
      <header class="flex max-w-3xl flex-col gap-1">
        <div class="flex flex-wrap items-center gap-2">
          <h1 class="text-2xl font-semibold text-fg">{{ t('phuLuc.chamDut.tieuDe', { so: hopDong.soHopDong }) }}</h1>
          <BadgeTrangThaiHopDong :trang-thai="hopDong.trangThai" />
        </div>
        <p class="text-sm text-fg-muted">
          {{ hopDong.nhanVien.hoTen }} · <span class="font-mono">{{ hopDong.nhanVien.maNhanVien }}</span> ·
          {{ dinhDangNgay(hopDong.ngayHieuLuc) }} – {{ hopDong.ngayHetHan ? dinhDangNgay(hopDong.ngayHetHan) : t(`hopDong.loai.${hopDong.loai}`) }}
        </p>
        <p class="text-sm text-fg-muted">{{ t('phuLuc.chamDut.moTa') }}</p>
      </header>

      <WinInfoBar severity="info" :message="t('phuLuc.chamDut.canQd')">
        <RouterLink
          v-if="coQuyen('QUYET_DINH.QUAN_LY')"
          :to="{ name: 'nhan-su.quyet-dinh', query: { tao: 'THOI_VIEC', nhanVienId: String(hopDong.nhanVien.id) } }"
          class="text-accent hover:underline"
        >
          {{ t('phuLuc.chamDut.lapQd') }}
        </RouterLink>
      </WinInfoBar>
      <WinInfoBar v-if="!chamDutDuoc" severity="warning" :message="t('phuLuc.chamDut.khongChamDutDuoc')" />

      <WinCard class="max-w-3xl">
        <form class="flex flex-col gap-4" novalidate @submit.prevent="moHoi">
          <WinInfoBar v-if="loiChung" severity="error" :message="loiChung" />
          <div class="grid gap-4 sm:grid-cols-2">
            <WinDatePicker
              v-model="ngay" :label="t('phuLuc.chamDut.ngay')" required :min="hopDong.ngayHieuLuc"
              :max="hopDong.ngayHetHan ?? undefined" :error="loiNgay"
            />
            <WinComboBox v-model="lyDoLoai" :options="luaChonLyDo" :label="t('phuLuc.chamDut.lyDoLoai')" required :error="loiLyDoLoai" />
          </div>
          <WinTextArea
            v-model="lyDo" :label="t('phuLuc.chamDut.lyDo')" :rows="3" :maxlength="500" :required="lyDoLoai === 'KHAC'"
            :hint="t('phuLuc.chamDut.lyDoGoiY')" :error="loiLyDo"
          />
          <div class="flex justify-end gap-2 border-t border-stroke pt-4">
            <WinButton @click="veHopDong">{{ t('chung.huy') }}</WinButton>
            <WinButton type="submit" variant="accent" :icon="XCircle" :disabled="!chamDutDuoc" :loading="ghi.dangLuu.value">
              {{ t('phuLuc.chamDut.nut') }}
            </WinButton>
          </div>
        </form>
      </WinCard>
    </template>
  </div>

  <WinDialog
    v-model:open="moXacNhan" :title="t('phuLuc.chamDut.nut')" tone="danger"
    :message="t('thongBao.Q6006', { so: hopDong?.soHopDong ?? '', ngay: dinhDangNgay(ngay) })"
    :confirm-text="t('phuLuc.chamDut.nut')" :cancel-text="t('chung.huy')" :loading="ghi.dangLuu.value" @confirm="chamDut"
  />
</template>
