<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRoute, useRouter } from 'vue-router'
import { WinCard, WinComboBox, WinInfoBar, WinTextArea } from '@/components/ui'
import ChipCa from '@/components/ca-lich/ChipCa.vue'
import TrangFormCauHinh from '@/components/hop-dong/cau-hinh/TrangFormCauHinh.vue'
import { useHoiKhiRoiTrang } from '@/composables/useHoiKhiRoiTrang'
import { useLichCuaToi, useThaoTacDoiCa, useUngVienDoiCa } from '@/composables/useLichLamViec'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { LuaChon } from '@/types/ui'
import { dinhDangNgay } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Đề nghị đổi / nhường ca (F5B.2 – module-5/05 §3.6): `?lich=&ngay=` là ca của chính người dùng. Người nhận lấy từ
 * `ungVienDoiCa` (cùng bộ phận). Đổi ca chọn thêm ca của người nhận; nhường ca chỉ người chưa có ca làm ngày đó.
 */
type Loai = 'DOI' | 'NHUONG'
const { t } = useI18n()
const route = useRoute()
const router = useRouter()
const thongBao = useThongBaoStore()
const veTruoc = { name: 'ca-nhan.lich' }

const lichId = computed(() => Number(route.query.lich) || 0)
const ngay = computed(() => (typeof route.query.ngay === 'string' ? route.query.ngay : ''))
const { danhSach: caCuaToi, loading } = useLichCuaToi(ngay, ngay)
const caA = computed(() => caCuaToi.value.find((o) => o.id === lichId.value) ?? null)
const { danhSach: ungVien } = useUngVienDoiCa(lichId)
const thaoTac = useThaoTacDoiCa()

const loai = ref<Loai>('DOI')
const nhanVienNhan = ref<number | null>(null)
const caNhan = ref<number | null>(null)
const lyDo = ref('')
const daDoi = computed(() => nhanVienNhan.value !== null || lyDo.value.trim() !== '')
const { moRoiTrang, roiTrang, boQua } = useHoiKhiRoiTrang(daDoi)

const luaChonLoai = computed<LuaChon<Loai>[]>(() => (['DOI', 'NHUONG'] as const).map((v) => ({ value: v, label: t(`lich.doiCa.loai.${v}`) })))
const luaChonNhan = computed<LuaChon<number>[]>(() => ungVien.value
  .filter((u) => loai.value === 'DOI' ? u.lich.length > 0 : !u.coCaLamNgayDo)
  .map((u) => ({ value: u.nhanVienId, label: `${u.hoTen} (${u.maNhanVien})` })))
const nguoiNhan = computed(() => ungVien.value.find((u) => u.nhanVienId === nhanVienNhan.value) ?? null)
const luaChonCaNhan = computed<LuaChon<number>[]>(() => (nguoiNhan.value?.lich ?? [])
  .map((l) => ({ value: l.id, label: `${dinhDangNgay(l.ngay)} · ${l.maCa}` })))

const hopLe = computed(() => !!caA.value && nhanVienNhan.value !== null && (loai.value === 'NHUONG' || caNhan.value !== null))
const loiTai = computed(() => (!loading.value && !caA.value ? t('thongBao.E8013') : ''))
const loiChung = ref('')

async function gui(): Promise<void> {
  if (!hopLe.value || !caA.value || nhanVienNhan.value === null) return
  loiChung.value = ''
  try {
    await thaoTac.guiAsync({
      lichLamViecId: caA.value.id!, nhanVienNhanId: nhanVienNhan.value,
      lichLamViecDoiId: loai.value === 'DOI' ? caNhan.value : null, lyDo: lyDo.value.trim() || null,
    })
    boQua()
    thongBao.thanhCong(t('thongBao.N8010', { nv: nguoiNhan.value?.hoTen ?? '' }))
    void router.push(veTruoc)
  } catch (e) {
    loiChung.value = chuanHoaLoi(e).message
  }
}
</script>

<template>
  <TrangFormCauHinh
    v-model:mo-roi-trang="moRoiTrang" :tieu-de="t('lich.doiCa.tieuDe')" :mo-ta="t('lich.doiCa.moTa')" :ve-truoc="veTruoc"
    :nhan-quay-lai="t('lich.cuaToi.tieuDe')" :dang-tai="loading && !caA" :dang-luu="thaoTac.dangLuu.value" :loi-chung="loiChung"
    :loi-tai="loiTai" :nhan-luu="t('lich.doiCa.gui')" :khoa-luu="!hopLe" @luu="gui" @roi-trang="roiTrang"
  >
    <WinCard v-if="caA" :title="t('lich.doiCa.caCuaBan')">
      <p class="flex items-center gap-2 text-sm">
        <ChipCa :ma="caA.maCa" :mau="caA.mauCa" />
        <span class="tabular-nums text-fg">{{ dinhDangNgay(caA.ngay) }}</span>
        <span class="tabular-nums text-fg-muted">{{ caA.gioCa }}</span>
      </p>
    </WinCard>
    <WinCard v-if="caA">
      <div class="grid gap-4 sm:grid-cols-2">
        <WinComboBox
          v-model="loai" :options="luaChonLoai" :label="t('lich.doiCa.truong.loai')"
          @update:model-value="nhanVienNhan = null; caNhan = null"
        />
        <WinComboBox
          v-model="nhanVienNhan" :options="luaChonNhan" :label="t('lich.doiCa.truong.nhanVienNhan')" required
          :hint="loai === 'NHUONG' ? t('lich.doiCa.goiY.nhuong') : undefined" @update:model-value="caNhan = null"
        />
        <WinComboBox
          v-if="loai === 'DOI'" v-model="caNhan" :options="luaChonCaNhan" :label="t('lich.doiCa.truong.caNhan')"
          :hint="t('lich.doiCa.goiY.caNhan')" :disabled="nhanVienNhan === null" required
        />
        <WinTextArea v-model="lyDo" :label="t('lich.doiCa.truong.lyDo')" :maxlength="500" class="sm:col-span-2" />
      </div>
      <WinInfoBar v-if="loai === 'DOI' && nguoiNhan && !nguoiNhan.lich.length" severity="info" :message="t('lich.doiCa.khongCoCaNhan')" class="mt-3" />
    </WinCard>
  </TrangFormCauHinh>
</template>
