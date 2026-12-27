<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { Plus, X } from 'lucide-vue-next'
import { WinButton, WinCard, WinCheckbox, WinComboBox, WinInfoBar, WinNumberBox, WinTextBox, WinTimePicker } from '@/components/ui'
import DaiThoiGianCa from '@/components/ca-lich/DaiThoiGianCa.vue'
import TrangFormCauHinh from '@/components/hop-dong/cau-hinh/TrangFormCauHinh.vue'
import { useBanNhapForm } from '@/composables/useBanNhapForm'
import { useBoPhanCaLich, useDanhSachCa, useGhiCaLich } from '@/composables/useCaLich'
import { useHoiKhiRoiTrang } from '@/composables/useHoiKhiRoiTrang'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { BANG_MAU_CA, formCaRong, formTuCa, inputCa, kiemTraCa, type FormCa, type TruongCa } from '@/utils/formCaLich'
import { gioChuan, gioDem, lechCongQuyDoi, quaNuaDem } from '@/utils/gioCa'
import { docSoThapPhan } from '@/utils/kiemTraForm'
import { dinhDangSo } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/** Trang thêm / sửa ca (FR-CA-01, module-5/05 §3.2). `id` có ⇒ sửa (mã khóa). Xem trước dải 24h, giờ chuẩn, giờ đêm. */
const props = defineProps<{ id?: number }>()
const { t } = useI18n()
const router = useRouter()
const thongBao = useThongBaoStore()
const laSua = computed(() => props.id !== undefined)
const veTruoc = { name: 'ca-lich.ca', query: { tab: 'ca' } }

const { danhSach, loading, error } = useDanhSachCa(null, true)
const { luaChon: dsBoPhan, macDinh, toanKs } = useBoPhanCaLich()
const banGhi = computed(() => danhSach.value.find((x) => x.id === props.id) ?? null)
const { form, daDoi, loiTruong, loi, daLuu } = useBanNhapForm<FormCa, TruongCa>(() =>
  laSua.value ? (banGhi.value ? formTuCa(banGhi.value) : null) : (toanKs.value || macDinh.value !== null ? formCaRong(macDinh.value) : null))
const { moRoiTrang, roiTrang, boQua } = useHoiKhiRoiTrang(daDoi)
const ghi = useGhiCaLich()

const loiTai = computed(() => {
  if (error.value) return chuanHoaLoi(error.value).message
  return laSua.value && !loading.value && !banGhi.value ? t('thongBao.E0012') : ''
})
const ten = (k: string) => t(`caLich.ca.truong.${k}`)
const luaChonBoPhan = computed(() => [
  ...(toanKs.value ? [{ value: 0, label: t('caLich.boPhan.dungChung') }] : []), ...dsBoPhan.value])
const boPhanChon = computed({
  get: () => form.value?.boPhanId ?? 0,
  set: (v: number | null) => { if (form.value) form.value.boPhanId = v ? v : null },
})

const doan = computed(() => (form.value && !form.value.laCaNghi ? form.value.doanGio : []))
const xem = computed(() => {
  const f = form.value
  if (!f) return null
  const gio = gioChuan(doan.value, Number(f.phutNghiGiuaCa) || 0, f.nghiGiuaCaTinhCong)
  return { gio, dem: gioDem(doan.value), quaDem: quaNuaDem(doan.value),
    lech: lechCongQuyDoi(docSoThapPhan(f.soCongQuyDoi) ?? 0, gio, f.laCaNghi) }
})

function themDoan(): void {
  form.value?.doanGio.push({ gioBatDau: '17:00', gioKetThuc: '21:00' })
}

const loiChung = ref('')
const MA_LOI_TRUONG: Record<string, TruongCa> = {
  CA_DA_TON_TAI: 'ma', DOAN_GIO_CHONG_NHAU: 'doanGio', CA_VUOT_24_GIO: 'doanGio', CA_NGHI_CO_DOAN_GIO: 'doanGio',
}

async function luu(): Promise<void> {
  const f = form.value
  if (!f) return
  loiChung.value = ''
  loiTruong.value = kiemTraCa(f, ten, laSua.value)
  if (Object.keys(loiTruong.value).length) return
  try {
    const input = inputCa(f)
    const kq = laSua.value && banGhi.value
      ? await ghi.capNhatCaAsync({ ...(({ ma: _ma, ...x }) => x)(input), id: banGhi.value.id, rowVersion: banGhi.value.rowVersion })
      : await ghi.taoCaAsync(input)
    daLuu()
    boQua()
    thongBao.thanhCong(t('thongBao.N8004', { ma: kq.ca.ma }))
    for (const w of kq.canhBao) thongBao.canhBao(t(`thongBao.${w}` as never))
    void router.push(veTruoc)
  } catch (e) {
    const l = chuanHoaLoi(e)
    const truong = MA_LOI_TRUONG[l.ma]
    if (truong && l.maThongBao) loiTruong.value = { [truong]: { ma: l.maThongBao } }
    else loiChung.value = l.message
  }
}
</script>

<template>
  <TrangFormCauHinh
    v-model:mo-roi-trang="moRoiTrang" :tieu-de="laSua ? t('caLich.ca.form.sua') : t('caLich.ca.form.tao')"
    :mo-ta="t('caLich.ca.form.moTa')" :ve-truoc="veTruoc" :nhan-quay-lai="t('caLich.tieuDe')"
    :dang-tai="!form && !loiTai" :dang-luu="ghi.dangLuu.value" :loi-chung="loiChung" :loi-tai="loiTai"
    @luu="luu" @roi-trang="roiTrang"
  >
    <template v-if="form">
      <WinCard :title="t('caLich.ca.form.thongTin')">
        <div class="grid gap-4 sm:grid-cols-2">
          <WinTextBox
            v-model="form.ma" :label="ten('ma')" :hint="laSua ? t('caLich.ca.goiY.maBatBien') : t('caLich.ca.goiY.ma')"
            :error="loi.ma" :maxlength="10" :readonly="laSua" required
          />
          <WinTextBox v-model="form.ten" :label="ten('ten')" :error="loi.ten" :maxlength="100" required />
          <WinComboBox v-model="boPhanChon" :options="luaChonBoPhan" :label="ten('boPhanId')" :hint="t('caLich.ca.goiY.boPhan')" />
          <WinNumberBox
            v-model="form.soCongQuyDoi" :label="ten('soCongQuyDoi')" :hint="t('caLich.ca.goiY.cong')" :error="loi.soCongQuyDoi"
            :decimals="2" :step="0.5" :min="0" :max="3" required
          />
          <div class="flex flex-col gap-2 sm:col-span-2">
            <WinCheckbox v-model="form.laCaNghi" :label="ten('laCaNghi')" />
            <WinCheckbox v-if="toanKs && !form.laCaNghi" v-model="form.laCaHanhChinh" :label="ten('laCaHanhChinh')" />
            <p v-if="toanKs && !form.laCaNghi && form.laCaHanhChinh" class="text-xs text-fg-muted">{{ t('caLich.ca.goiY.hanhChinh') }}</p>
          </div>
          <fieldset class="flex flex-col gap-2 sm:col-span-2">
            <legend class="mb-1 text-sm font-semibold text-fg">{{ ten('mauHienThi') }}</legend>
            <div class="flex flex-wrap gap-2">
              <button
                v-for="m in BANG_MAU_CA" :key="m" type="button"
                class="size-7 rounded-md ring-offset-2 ring-offset-card focus-visible:outline-2 focus-visible:outline-accent"
                :class="form.mauHienThi === m ? 'ring-2 ring-fg' : ''" :style="{ backgroundColor: m }"
                :aria-label="m" :aria-pressed="form.mauHienThi === m" @click="form.mauHienThi = m"
              />
            </div>
          </fieldset>
        </div>
      </WinCard>

      <WinCard v-if="!form.laCaNghi" :title="t('caLich.ca.form.gio')">
        <div class="flex flex-col gap-4">
          <div v-for="(d, i) in form.doanGio" :key="i" class="grid items-end gap-3 sm:grid-cols-[7rem_1fr_1fr_auto]">
            <span class="pb-2 text-sm font-semibold text-fg-muted">{{ t('caLich.ca.truong.doan', { n: i + 1 }) }}</span>
            <WinTimePicker v-model="d.gioBatDau" :label="ten('tu')" :buoc="15" required />
            <WinTimePicker v-model="d.gioKetThuc" :label="ten('den')" :buoc="15" required />
            <WinButton
              v-if="i > 0" variant="subtle" icon-only :icon="X" :aria-label="t('caLich.ca.boDoan')" :title="t('caLich.ca.boDoan')"
              @click="form.doanGio.splice(i, 1)"
            />
          </div>
          <WinInfoBar v-if="loi.doanGio" severity="error" :message="loi.doanGio" />
          <WinButton v-if="form.doanGio.length < 2" variant="subtle" :icon="Plus" class="self-start" @click="themDoan">
            {{ t('caLich.ca.themDoan') }}
          </WinButton>
          <div class="grid gap-4 sm:grid-cols-3">
            <WinNumberBox
              v-model="form.phutNghiGiuaCa" :label="ten('phutNghiGiuaCa')" :error="loi.phutNghiGiuaCa" :min="0" :max="240"
              :step="15" spin :suffix="t('chung.donVi.phut')"
            />
            <WinNumberBox
              v-model="form.dungSaiDiMuonPhut" :label="ten('dungSaiDiMuonPhut')" :error="loi.dungSaiDiMuonPhut"
              :hint="t('caLich.ca.goiY.dungSai')" :min="0" :max="120" spin :suffix="t('chung.donVi.phut')"
            />
            <WinNumberBox
              v-model="form.dungSaiVeSomPhut" :label="ten('dungSaiVeSomPhut')" :error="loi.dungSaiVeSomPhut"
              :min="0" :max="120" spin :suffix="t('chung.donVi.phut')"
            />
          </div>
          <WinCheckbox v-model="form.nghiGiuaCaTinhCong" :label="ten('nghiGiuaCaTinhCong')" />
        </div>
      </WinCard>
    </template>

    <template #tom-tat>
      <section v-if="form && xem" class="flex flex-col gap-3" aria-live="polite">
        <h2 class="text-sm font-semibold text-fg">{{ t('caLich.ca.xemTruoc.tieuDe') }}</h2>
        <DaiThoiGianCa :doan-gio="doan" :mau="form.mauHienThi" :la-ca-nghi="form.laCaNghi" hien-moc />
        <dl class="grid grid-cols-[1fr_auto] gap-x-4 gap-y-1 text-sm">
          <dt class="text-fg-muted">{{ t('caLich.ca.xemTruoc.gioChuan') }}</dt>
          <dd class="text-right font-semibold tabular-nums">{{ dinhDangSo(xem.gio) }} {{ t('chung.donVi.gio') }}</dd>
          <dt class="text-fg-muted">{{ t('caLich.ca.xemTruoc.gioDem') }}</dt>
          <dd class="text-right tabular-nums">{{ dinhDangSo(xem.dem) }} {{ t('chung.donVi.gio') }}</dd>
          <dt class="text-fg-muted">{{ t('caLich.ca.xemTruoc.quaDem') }}</dt>
          <dd class="text-right">{{ xem.quaDem ? t('caLich.ca.xemTruoc.co') : t('caLich.ca.xemTruoc.khong') }}</dd>
        </dl>
        <WinInfoBar v-if="xem.lech" severity="warning" :message="t('thongBao.W8001')" />
      </section>
    </template>
  </TrangFormCauHinh>
</template>
