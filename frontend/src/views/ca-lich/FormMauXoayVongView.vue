<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { WinCard, WinComboBox, WinInfoBar, WinNumberBox, WinTextArea, WinTextBox } from '@/components/ui'
import ChipCa from '@/components/ca-lich/ChipCa.vue'
import TrangFormCauHinh from '@/components/hop-dong/cau-hinh/TrangFormCauHinh.vue'
import { useBanNhapForm } from '@/composables/useBanNhapForm'
import { useBoPhanCaLich, useDanhSachCa, useGhiCaLich, useKip, useMauXoayVong } from '@/composables/useCaLich'
import { useHoiKhiRoiTrang } from '@/composables/useHoiKhiRoiTrang'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { dinhDangNgay, sangLocalDate } from '@/utils/dinhDang'
import {
  CHU_KY_TOI_DA, doiChuKy, formMauRong, formTuMau, inputMau, kiemTraMau, soNgayGiua, xemTruocKip,
  type FormMau, type TruongMau,
} from '@/utils/formCaLich'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Trình soạn mẫu xoay vòng (FR-MX-01/02, module-5/05 §3.3): chọn ca ở bảng màu rồi bấm các ngày của chu kỳ.
 * Xem trước 28 ngày tới của các kíp đang dùng mẫu (cùng công thức sinh lịch 02 §3.2).
 */
const props = defineProps<{ id?: number }>()
const { t } = useI18n()
const router = useRouter()
const thongBao = useThongBaoStore()
const laSua = computed(() => props.id !== undefined)
const veTruoc = { name: 'ca-lich.ca', query: { tab: 'mau' } }
const SO_NGAY_XEM = 28

const { danhSach, loading, error } = useMauXoayVong()
const { luaChon: dsBoPhan, macDinh, toanKs } = useBoPhanCaLich()
const banGhi = computed(() => danhSach.value.find((x) => x.id === props.id) ?? null)
const { form, daDoi, loiTruong, loi, daLuu } = useBanNhapForm<FormMau, TruongMau>(() =>
  laSua.value ? (banGhi.value ? formTuMau(banGhi.value) : null) : (toanKs.value || macDinh.value !== null ? formMauRong(macDinh.value) : null))
const { moRoiTrang, roiTrang, boQua } = useHoiKhiRoiTrang(daDoi)
const ghi = useGhiCaLich()

const boPhanId = computed(() => form.value?.boPhanId ?? null)
const { danhSach: dsCa } = useDanhSachCa(boPhanId, false)
const bangCa = computed(() => dsCa.value.filter((c) => (c.boPhanId == null || c.boPhanId === boPhanId.value) && !c.laCaHanhChinh))
const caTheoId = computed(() => new Map(dsCa.value.map((c) => [c.id, c])))
const caChon = ref<number | null>(null)

const luaChonBoPhan = computed(() => [
  ...(toanKs.value ? [{ value: 0, label: t('caLich.boPhan.dungChung') }] : []), ...dsBoPhan.value])
const boPhanChon = computed({
  get: () => form.value?.boPhanId ?? 0,
  set: (v: number | null) => { if (form.value) form.value.boPhanId = v ? v : null },
})
watch(() => form.value?.soNgayChuKy, (s) => {
  if (form.value && s !== undefined) form.value.chiTiet = doiChuKy(form.value.chiTiet, Number(s))
})

function ganNgay(i: number): void {
  const f = form.value
  if (!f) return
  f.chiTiet[i] = f.chiTiet[i] === caChon.value ? null : caChon.value
}

const { danhSach: dsKip } = useKip()
const homNay = sangLocalDate(new Date())
const xemTruoc = computed(() => {
  const f = form.value
  if (!f || !laSua.value || f.chiTiet.some((c) => c === null)) return []
  return dsKip.value.filter((k) => k.mauXoayVongId === props.id).map((k) => ({
    ma: k.ma, ca: xemTruocKip(f.chiTiet, soNgayGiua(k.ngayBatDauChuKy, homNay), SO_NGAY_XEM),
  }))
})

const ten = (k: string) => t(`caLich.mau.truong.${k}`)
const loiTai = computed(() => {
  if (error.value) return chuanHoaLoi(error.value).message
  return laSua.value && !loading.value && !banGhi.value ? t('thongBao.E0012') : ''
})
const loiChung = ref('')

async function luu(): Promise<void> {
  const f = form.value
  if (!f) return
  loiChung.value = ''
  loiTruong.value = kiemTraMau(f, ten, laSua.value)
  if (Object.keys(loiTruong.value).length) return
  try {
    const { ma, boPhanId: _bp, ...sua } = inputMau(f)
    const kq = laSua.value && banGhi.value
      ? await ghi.capNhatMauAsync({ ...sua, id: banGhi.value.id, rowVersion: banGhi.value.rowVersion })
      : await ghi.taoMauAsync(inputMau(f))
    daLuu()
    boQua()
    thongBao.thanhCong(t('thongBao.N8005', { ma: kq.mau.ma || ma }))
    for (const w of kq.canhBao) thongBao.canhBao(t(`thongBao.${w}` as never))
    void router.push(veTruoc)
  } catch (e) {
    const l = chuanHoaLoi(e)
    if (l.ma === 'MAU_DA_TON_TAI') loiTruong.value = { ma: { ma: 'E8004' } }
    else if (l.ma === 'MAU_THIEU_NGAY') loiTruong.value = { chiTiet: { ma: 'E8005' } }
    else loiChung.value = l.message
  }
}
</script>

<template>
  <TrangFormCauHinh
    v-model:mo-roi-trang="moRoiTrang" :tieu-de="laSua ? t('caLich.mau.form.sua') : t('caLich.mau.form.tao')"
    :mo-ta="t('caLich.mau.form.moTa')" :ve-truoc="veTruoc" :nhan-quay-lai="t('caLich.tieuDe')"
    :dang-tai="!form && !loiTai" :dang-luu="ghi.dangLuu.value" :loi-chung="loiChung" :loi-tai="loiTai"
    @luu="luu" @roi-trang="roiTrang"
  >
    <template v-if="form">
      <WinCard>
        <div class="grid gap-4 sm:grid-cols-2">
          <WinTextBox
            v-model="form.ma" :label="ten('ma')" :hint="t('caLich.mau.goiY.ma')" :error="loi.ma" :maxlength="20"
            :readonly="laSua" required
          />
          <WinTextBox v-model="form.ten" :label="ten('ten')" :error="loi.ten" :maxlength="200" required />
          <WinComboBox v-model="boPhanChon" :options="luaChonBoPhan" :label="ten('boPhanId')" :disabled="laSua" />
          <WinNumberBox
            v-model="form.soNgayChuKy" :label="ten('soNgayChuKy')" :hint="t('caLich.mau.goiY.chuKy', { toiDa: CHU_KY_TOI_DA })"
            :error="loi.soNgayChuKy" :min="1" :max="CHU_KY_TOI_DA" spin :suffix="t('chung.donVi.ngay')" required
          />
          <WinTextArea v-model="form.moTa" :label="ten('moTa')" :error="loi.moTa" :maxlength="500" class="sm:col-span-2" />
        </div>
      </WinCard>

      <WinCard :title="t('caLich.mau.form.chuoi')" :subtitle="t('caLich.mau.goiY.chonCa')">
        <div class="flex flex-col gap-4">
          <div role="radiogroup" :aria-label="t('caLich.mau.bangCa')" class="flex flex-wrap gap-2">
            <button
              v-for="c in bangCa" :key="c.id" type="button" role="radio" :aria-checked="caChon === c.id"
              class="flex items-center gap-2 rounded-md border px-2 py-1 text-sm transition-colors duration-150 hover:bg-subtle"
              :class="caChon === c.id ? 'border-accent bg-accent-soft' : 'border-stroke'" @click="caChon = c.id"
            >
              <ChipCa :ma="c.ma" :mau="c.mauHienThi" :la-ca-nghi="c.laCaNghi" />
              <span class="text-fg">{{ c.ten }}</span>
            </button>
          </div>
          <ol class="grid grid-cols-[repeat(auto-fill,minmax(3.5rem,1fr))] gap-2" :aria-label="ten('chiTiet')">
            <li v-for="(caId, i) in form.chiTiet" :key="i">
              <button
                type="button" class="flex w-full flex-col items-center gap-1 rounded-md border border-stroke p-1.5 transition-colors
                  duration-150 hover:bg-subtle focus-visible:outline-2 focus-visible:outline-accent"
                :aria-label="caId ? `${t('caLich.mau.ngay', { n: i + 1 })}: ${caTheoId.get(caId)?.ma ?? ''}` : t('caLich.mau.ngayTrong', { n: i + 1 })"
                @click="ganNgay(i)"
              >
                <span class="text-[11px] tabular-nums text-fg-muted">{{ i + 1 }}</span>
                <ChipCa
                  :ma="caId ? caTheoId.get(caId)?.ma ?? '?' : null" :mau="caId ? caTheoId.get(caId)?.mauHienThi : null"
                  :la-ca-nghi="caId ? caTheoId.get(caId)?.laCaNghi ?? false : false" rong
                />
              </button>
            </li>
          </ol>
          <WinInfoBar v-if="loi.chiTiet" severity="error" :message="loi.chiTiet" />
        </div>
      </WinCard>

      <WinCard v-if="laSua" :title="t('caLich.mau.xemTruoc.tieuDe')" :subtitle="dinhDangNgay(homNay)">
        <p v-if="!xemTruoc.length" class="text-sm text-fg-muted">{{ t('caLich.mau.xemTruoc.rong') }}</p>
        <div v-else class="overflow-x-auto">
          <div v-for="k in xemTruoc" :key="k.ma" class="flex items-center gap-1 py-0.5">
            <span class="w-20 shrink-0 text-xs font-semibold text-fg-muted">{{ t('caLich.mau.xemTruoc.kip', { ma: k.ma }) }}</span>
            <ChipCa
              v-for="(caId, i) in k.ca" :key="i" :ma="caId ? caTheoId.get(caId)?.ma ?? '?' : null"
              :mau="caId ? caTheoId.get(caId)?.mauHienThi : null" :la-ca-nghi="caId ? caTheoId.get(caId)?.laCaNghi ?? false : false"
            />
          </div>
        </div>
      </WinCard>
    </template>
  </TrangFormCauHinh>
</template>
