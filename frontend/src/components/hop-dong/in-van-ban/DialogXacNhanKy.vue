<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { FileSignature } from 'lucide-vue-next'
import { WinButton, WinComboBox, WinDatePicker, WinInfoBar, WinModal } from '@/components/ui'
import { useInKyHopDong, useLichSuInHopDong } from '@/composables/useInVanBan'
import type { HopDongChiTietFieldsFragment } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { LuaChon } from '@/types/ui'
import { dinhDangNgay, dinhDangNgayGio, sangLocalDate } from '@/utils/dinhDang'
import { khoangNgayKy, lanInMacDinh, MA_KY_SAU_NGAY_HIEU_LUC, thongBaoSauKy } from '@/utils/inVanBan'
import { chuanHoaLoi, thongDiepTheoMa } from '@/utils/loi'

/**
 * Xác nhận HĐ đã ký (API-KY-01, 05 §3.6 – bản cơ bản 3C: không tải bản scan, quyết định 2026-12-23).
 * Chọn lần in đã ký (mặc định lần mới nhất còn hiệu lực) + ngày ký thực tế; tới ngày hiệu lực ⇒ backend kích hoạt luôn.
 */
const props = defineProps<{ hopDong: HopDongChiTietFieldsFragment }>()
const open = defineModel<boolean>('open', { required: true })
const { t } = useI18n()
const thongBao = useThongBaoStore()
const ghi = useInKyHopDong()
const { danhSach, loading } = useLichSuInHopDong(() => props.hopDong.id, open)

const homNay = sangLocalDate(new Date())
const khoang = computed(() => khoangNgayKy(props.hopDong.ngayDuyet, homNay))
const lanInId = ref<number | null>(null)
const ngayKy = ref<string>(homNay)
const loi = ref<string | null>(null)
const xacNhan = ref(false)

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

const ngayHieuLuc = computed(() => props.hopDong.ngayHieuLuc)
const kyTre = computed(() => !!ngayKy.value && ngayKy.value > ngayHieuLuc.value)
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
    const kq = await ghi.xacNhanDaKyAsync(props.hopDong.id, props.hopDong.rowVersion, ngayKy.value, lanInId.value)
    const tb = thongBaoSauKy(kq, ngayHieuLuc.value, homNay)
    const ngay = dinhDangNgay(ngayHieuLuc.value)
    if (tb.kieu === 'loiKichHoat') {
      const lyDo = thongDiepTheoMa(tb.maLoi, '').noiDung
      thongBao.canhBao(t('thongBao.W6011', { lyDo }))
    } else thongBao.thanhCong(t(`thongBao.${tb.ma}`, { ngay }))
    if (kq.canhBao.includes(MA_KY_SAU_NGAY_HIEU_LUC)) thongBao.canhBao(t('thongBao.W6010'))
    open.value = false
  } catch (e) {
    loi.value = chuanHoaLoi(e).message
    xacNhan.value = false
  }
}
</script>

<template>
  <WinModal v-model:open="open" :title="t('vanBan.ky.tieuDe')" :subtitle="props.hopDong.soHopDong" :persistent="ghi.dangLuu.value">
    <div class="flex flex-col gap-4">
      <WinInfoBar v-if="loi" severity="error" :message="loi" />
      <WinInfoBar v-if="!loading && luaChon.length === 0" severity="warning" :message="t('vanBan.ky.chuaCoBanIn')" />
      <WinComboBox
        v-model="lanInId" :options="luaChon" :label="t('vanBan.ky.lanIn')" required :disabled="luaChon.length === 0"
      />
      <WinDatePicker
        v-model="ngayKy" :label="t('vanBan.ky.ngayKy')" required :min="khoang.min" :max="khoang.max"
        :hint="loiNgay ? undefined : t('vanBan.ky.ngayKyGoiY')" :error="loiNgay"
      />
      <WinInfoBar
        v-if="ngayKy && !loiNgay" :severity="kyTre ? 'warning' : 'info'"
        :message="kyTre ? t('vanBan.ky.kyTre', { ngay: dinhDangNgay(ngayHieuLuc) })
          : ngayHieuLuc <= homNay ? t('vanBan.ky.hieuLucNgay') : t('vanBan.ky.hieuLucSau', { ngay: dinhDangNgay(ngayHieuLuc) })"
      />
      <p v-if="xacNhan" class="rounded-md bg-subtle-hover p-3 text-sm text-fg">
        {{ t('thongBao.Q6004', { so: props.hopDong.soHopDong, ngay: dinhDangNgay(ngayKy) }) }}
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
