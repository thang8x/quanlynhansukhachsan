<script setup lang="ts">
import { computed, ref, shallowRef } from 'vue'
import { useI18n } from 'vue-i18n'
import { CalendarDays, ChevronLeft, ChevronRight, Save, Undo2 } from 'lucide-vue-next'
import { WinButton, WinComboBox, WinDialog, WinEmptyState, WinInfoBar, WinSkeleton } from '@/components/ui'
import LuoiNghiTuan from '@/components/don-tu/LuoiNghiTuan.vue'
import { useGhiCauHinhNghiPhep, useLichNghiTuan } from '@/composables/useCauHinhNghiPhep'
import { useHoiKhiRoiTrang } from '@/composables/useHoiKhiRoiTrang'
import { useCayBoPhan } from '@/composables/useToChuc'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { sangLocalDate } from '@/utils/dinhDang'
import { congNgay, dauTuan } from '@/utils/formNghiPhep'
import { doiO, dsNgayTu, gomThayDoi, khoaO, SO_NGAY_LUOI, type ONgay, type ThayDoiNghiTuan } from '@/utils/lichNghiTuan'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Lịch nghỉ tuần (F4A.2 – module-4/05 §3.3): TBP / HR khai báo ngày nghỉ tuần cho NV xoay ca khi chưa có lịch phân ca.
 * Thay đổi gom lại, lưu một lần (mỗi NV một lệnh `khaiBaoNgayNghiTuan`); đổi tuần / bộ phận vẫn giữ thay đổi chưa lưu.
 */
const { t } = useI18n()
const thongBao = useThongBaoStore()
const homNay = sangLocalDate(new Date())
const tuNgay = ref(dauTuan(homNay))
const boPhanId = ref<number | null>(null)
const dsNgay = computed(() => dsNgayTu(tuNgay.value))

const { danhSach, loading, error } = useLichNghiTuan(() => ({
  boPhanId: boPhanId.value, tuNgay: tuNgay.value, denNgay: congNgay(tuNgay.value, SO_NGAY_LUOI - 1),
}))
const { danhSach: dsBoPhan } = useCayBoPhan()
const luaChonBoPhan = computed(() => dsBoPhan.value.map((b) => ({ value: b.id, label: `${b.ma} – ${b.ten}` })))
const ghi = useGhiCauHinhNghiPhep()

const thayDoi = shallowRef<ThayDoiNghiTuan>(new Map())
const daDoi = computed(() => thayDoi.value.size > 0)
const { moRoiTrang, roiTrang } = useHoiKhiRoiTrang(daDoi)
const loiChung = ref('')
const loiTai = computed(() => (error.value ? chuanHoaLoi(error.value).message : ''))

const doi = (nhanVienId: number, o: ONgay) => { thayDoi.value = doiO(nhanVienId, o, thayDoi.value) }
const dichTuan = (soNgay: number) => { tuNgay.value = congNgay(tuNgay.value, soNgay) }

async function luu(): Promise<void> {
  loiChung.value = ''
  for (const { nhanVienId, dsNgay: ds } of gomThayDoi(thayDoi.value)) {
    try {
      await ghi.khaiBaoNgayNghiTuanAsync(nhanVienId, ds)
      const conLai = new Map(thayDoi.value)
      for (const x of ds) conLai.delete(khoaO(nhanVienId, x.ngay))
      thayDoi.value = conLai
    } catch (e) {
      loiChung.value = chuanHoaLoi(e).message
      return
    }
  }
  thongBao.thanhCong(t('thongBao.N7018'))
}
</script>

<template>
  <div class="flex flex-col gap-4">
    <header class="flex max-w-3xl flex-col gap-1">
      <h1 class="text-2xl font-semibold text-fg">{{ t('nghiPhep.lichTuan.tieuDe') }}</h1>
      <p class="text-sm text-fg-muted">{{ t('nghiPhep.lichTuan.moTa') }}</p>
    </header>

    <div class="flex flex-wrap items-end gap-2">
      <WinComboBox
        v-model="boPhanId" :options="luaChonBoPhan" :placeholder="t('nghiPhep.lichTuan.tatCaBoPhan')" clearable
        :aria-label="t('nghiPhep.lichTuan.boPhan')" class="w-full sm:w-72"
      />
      <div class="flex gap-1">
        <WinButton :icon="ChevronLeft" @click="dichTuan(-SO_NGAY_LUOI)">{{ t('nghiPhep.lichTuan.tuanTruoc') }}</WinButton>
        <WinButton :icon="CalendarDays" @click="tuNgay = dauTuan(homNay)">{{ t('nghiPhep.lichTuan.homNay') }}</WinButton>
        <WinButton :icon-right="ChevronRight" @click="dichTuan(SO_NGAY_LUOI)">{{ t('nghiPhep.lichTuan.tuanSau') }}</WinButton>
      </div>
      <div class="ml-auto flex items-center gap-2">
        <span v-if="daDoi" class="text-sm text-fg-muted">{{ t('nghiPhep.lichTuan.chuaLuu', { n: thayDoi.size }) }}</span>
        <WinButton :icon="Undo2" :disabled="!daDoi || ghi.dangLuu.value" @click="thayDoi = new Map()">
          {{ t('nghiPhep.lichTuan.boThayDoi') }}
        </WinButton>
        <WinButton variant="accent" :icon="Save" :disabled="!daDoi" :loading="ghi.dangLuu.value" @click="luu">
          {{ t('chung.luu') }}
        </WinButton>
      </div>
    </div>

    <WinInfoBar v-if="loiChung" severity="error" :message="loiChung" />
    <WinInfoBar v-if="loiTai" severity="error" :message="loiTai" />
    <WinSkeleton v-else-if="loading && !danhSach.length" class="h-64 w-full" />
    <div v-else-if="!danhSach.length" class="win-layer">
      <WinEmptyState :title="t('nghiPhep.lichTuan.rong')" :icon="CalendarDays" />
    </div>
    <LuoiNghiTuan v-else :danh-sach="danhSach" :ds-ngay="dsNgay" :thay-doi="thayDoi" :hom-nay="homNay" @doi="doi" />

    <ul class="flex flex-wrap gap-x-5 gap-y-1 text-xs text-fg-muted">
      <li class="flex items-center gap-1.5"><span class="size-3 rounded-sm bg-accent-soft" />{{ t('nghiPhep.lichTuan.chuThich.quyUoc') }}</li>
      <li class="flex items-center gap-1.5"><span class="font-semibold text-fg" aria-hidden="true">Aa</span>{{ t('nghiPhep.lichTuan.chuThich.khaiBao') }}</li>
      <li class="flex items-center gap-1.5"><span class="size-3 rounded-sm ring-2 ring-inset ring-accent" />{{ t('nghiPhep.lichTuan.chuThich.daSua') }}</li>
      <li class="flex items-center gap-1.5"><span class="size-3 rounded-sm bg-brass-bg" />{{ t('nghiPhep.lichTuan.chuThich.khoa') }}</li>
    </ul>
  </div>

  <WinDialog
    v-model:open="moRoiTrang" :title="t('hopDong.form.roiTrang')" :message="t('thongBao.Q5007')" tone="danger"
    :confirm-text="t('hopDong.form.boThayDoi')" :cancel-text="t('hopDong.form.oLai')" @confirm="roiTrang"
  />
</template>
