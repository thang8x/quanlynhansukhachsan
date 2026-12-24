<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { FileSignature } from 'lucide-vue-next'
import { WinButton, WinComboBox, WinDatePicker, WinInfoBar, WinModal } from '@/components/ui'
import { useGhiPhuLuc, useLichSuInPhuLuc } from '@/composables/usePhuLuc'
import type { PhuLucChiTietFieldsFragment } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { LuaChon } from '@/types/ui'
import { dinhDangNgay, dinhDangNgayGio, sangLocalDate } from '@/utils/dinhDang'
import { khoangNgayKy, lanInMacDinh, MA_KY_SAU_NGAY_HIEU_LUC, thongBaoSauKy } from '@/utils/inVanBan'
import { chuanHoaLoi, thongDiepTheoMa } from '@/utils/loi'

/**
 * Xác nhận phụ lục đã ký (như HĐ 3C – bản cơ bản không nhận scan): chọn lần in đã ký + ngày ký thực tế.
 * Tới ngày hiệu lực ⇒ backend kích hoạt luôn (N6029); lỗi kích hoạt ⇒ giữ "Đã ký" (W6011).
 */
const props = defineProps<{ phuLuc: PhuLucChiTietFieldsFragment }>()
const open = defineModel<boolean>('open', { required: true })
const { t } = useI18n()
const thongBao = useThongBaoStore()
const ghi = useGhiPhuLuc()
const { danhSach, loading } = useLichSuInPhuLuc(() => props.phuLuc.id, open)

const homNay = sangLocalDate(new Date())
const khoang = computed(() => khoangNgayKy(props.phuLuc.ngayDuyet, homNay))
const lanInId = ref<number | null>(null)
const ngayKy = ref<string>(homNay)
const loi = ref<string | null>(null)
const xacNhan = ref(false)
const so = computed(() => props.phuLuc.soPhuLuc)

const conHieuLuc = computed(() => danhSach.value.filter((x) => x.conHieuLuc))
const luaChon = computed<LuaChon<number>[]>(() => conHieuLuc.value.map((x) => ({
  value: x.id,
  label: `${t('vanBan.banIn.lan', { n: x.lanIn })} · ${t('vanBan.banIn.ma', { ma: x.maTraCuu })}`,
  moTa: `${dinhDangNgayGio(x.ngayTao)} · ${x.tenNguoiKy}`,
})))
watch([open, danhSach], ([mo]) => {
  if (!mo) return
  loi.value = null
  xacNhan.value = false
  if (!conHieuLuc.value.some((x) => x.id === lanInId.value)) lanInId.value = lanInMacDinh(danhSach.value)?.id ?? null
}, { immediate: true })

const ngayHieuLuc = computed(() => props.phuLuc.ngayHieuLuc)
const loiNgay = computed(() => {
  const n = ngayKy.value
  if (!n) return t('vanBan.ky.ngayKyGoiY')
  return (khoang.value.min && n < khoang.value.min) || n > khoang.value.max ? t('thongBao.E6014') : undefined
})
const coTheGui = computed(() => lanInId.value !== null && !!ngayKy.value && !loiNgay.value)

async function gui(): Promise<void> {
  if (!coTheGui.value) return
  loi.value = null
  try {
    const kq = await ghi.xacNhanDaKyAsync(props.phuLuc.id, props.phuLuc.rowVersion, ngayKy.value, lanInId.value)
    const tb = thongBaoSauKy(kq, ngayHieuLuc.value, homNay)
    if (tb.kieu === 'loiKichHoat') thongBao.canhBao(t('thongBao.W6011', { lyDo: thongDiepTheoMa(tb.maLoi, '').noiDung }))
    else if (tb.kieu === 'hieuLuc') thongBao.thanhCong(t('thongBao.N6029', { so: so.value }))
    else thongBao.thanhCong(t('thongBao.N6009', { ngay: dinhDangNgay(ngayHieuLuc.value) }))
    if (kq.canhBao.includes(MA_KY_SAU_NGAY_HIEU_LUC)) thongBao.canhBao(t('thongBao.W6010'))
    open.value = false
  } catch (e) {
    loi.value = chuanHoaLoi(e).message
    xacNhan.value = false
  }
}
</script>

<template>
  <WinModal v-model:open="open" :title="t('vanBan.ky.tieuDe')" :subtitle="so" :persistent="ghi.dangLuu.value">
    <div class="flex flex-col gap-4">
      <WinInfoBar v-if="loi" severity="error" :message="loi" />
      <WinInfoBar v-if="!loading && luaChon.length === 0" severity="warning" :message="t('vanBan.ky.chuaCoBanIn')" />
      <WinComboBox v-model="lanInId" :options="luaChon" :label="t('vanBan.ky.lanIn')" required :disabled="luaChon.length === 0" />
      <WinDatePicker
        v-model="ngayKy" :label="t('vanBan.ky.ngayKy')" required :min="khoang.min" :max="khoang.max"
        :hint="loiNgay ? undefined : t('vanBan.ky.ngayKyGoiY')" :error="loiNgay"
      />
      <WinInfoBar
        v-if="ngayKy && !loiNgay" :severity="ngayKy > ngayHieuLuc ? 'warning' : 'info'"
        :message="ngayKy > ngayHieuLuc ? t('vanBan.ky.kyTre', { ngay: dinhDangNgay(ngayHieuLuc) })
          : ngayHieuLuc <= homNay ? t('vanBan.ky.hieuLucNgay') : t('vanBan.ky.hieuLucSau', { ngay: dinhDangNgay(ngayHieuLuc) })"
      />
      <p v-if="xacNhan" class="rounded-md bg-subtle-hover p-3 text-sm text-fg">
        {{ t('thongBao.Q6004', { so, ngay: dinhDangNgay(ngayKy) }) }}
      </p>
    </div>
    <template #footer>
      <WinButton variant="subtle" :disabled="ghi.dangLuu.value" @click="xacNhan ? (xacNhan = false) : (open = false)">
        {{ t('chung.huy') }}
      </WinButton>
      <WinButton
        variant="accent" :icon="FileSignature" :disabled="!coTheGui" :loading="ghi.dangLuu.value"
        @click="xacNhan ? gui() : (xacNhan = true)"
      >
        {{ t('vanBan.ky.nut') }}
      </WinButton>
    </template>
  </WinModal>
</template>
