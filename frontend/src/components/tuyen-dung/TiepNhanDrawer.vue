<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { Check, X } from 'lucide-vue-next'
import { WinButton, WinComboBox, WinDatePicker, WinDrawer, WinInfoBar } from '@/components/ui'
import { useQuocTichVietNam } from '@/composables/useDanhMuc'
import { useQuyTrinhTuyenDung } from '@/composables/useQuyTrinhTuyenDung'
import { useChonNhanVienLienKet } from '@/composables/useTaiKhoan'
import { useCapBac, useCayBoPhan, useChucDanh } from '@/composables/useToChuc'
import type { ChiTietHoSoQuery, LoaiHinhLamViec, NhomLaoDong, TiepNhanUngVienMutation } from '@/graphql/generated/graphql'
import type { LuaChon } from '@/types/ui'
import { luaChonBoPhan } from '@/utils/cayBoPhan'
import { sangLocalDate } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

type HoSo = NonNullable<ChiTietHoSoQuery['chiTietHoSoTuyenDung']>
type KetQua = NonNullable<NonNullable<TiepNhanUngVienMutation['tiepNhanUngVien']>['ketQua']>

/** Mã mục kiểm tra (backend `truongConThieuDeTiepNhan`) – hiển thị ✓ / ✕ theo danh sách còn thiếu. */
const MUC = ['DE_NGHI_DONG_Y', 'GIOI_TINH', 'QUOC_TICH', 'NOI_SINH', 'DIA_CHI_THUONG_TRU', 'SO_CCCD', 'NGAY_CAP_CCCD', 'NOI_CAP_CCCD', 'DAN_TOC'] as const
const MUC_NHAN_VIEC = new Set(['DIA_CHI_THUONG_TRU', 'SO_CCCD', 'NGAY_CAP_CCCD', 'NOI_CAP_CCCD', 'DAN_TOC'])

/**
 * Tiếp nhận ứng viên (F2E.4 – 05 §3.8, 02 §8.4): kiểm tra mục bắt buộc, xác nhận công việc (điền từ đề nghị đã đồng ý),
 * tóm tắt việc hệ thống sẽ làm. Nút chỉ bật khi không còn thiếu; một transaction ở backend.
 */
const props = defineProps<{ hoSo: HoSo }>()
const open = defineModel<boolean>('open', { required: true })
const emit = defineEmits<{ boSung: [nhom: 'nhanViec' | 'hoSo']; xong: [kq: KetQua] }>()
const { t } = useI18n()
const { dangLuu, tiepNhanAsync } = useQuyTrinhTuyenDung()

const deNghi = computed(() => [...props.hoSo.deNghi].reverse().find((d) => d.trangThai === 'DONG_Y') ?? null)
const thieu = computed(() => new Set(props.hoSo.truongConThieuDeTiepNhan))
/** CCCD (số, ngày, nơi cấp) và dân tộc chỉ bắt buộc với quốc tịch Việt Nam (01 §5.3). */
const MUC_VIET_NAM = new Set(['SO_CCCD', 'NGAY_CAP_CCCD', 'NOI_CAP_CCCD', 'DAN_TOC'])
const { id: vietNam } = useQuocTichVietNam()
const mucHien = computed(() => MUC.filter((m) => !MUC_VIET_NAM.has(m) || thieu.value.has(m) || props.hoSo.quocTichId === vietNam.value))

const f = ref({ boPhanId: 0, chucDanhId: 0, capBacId: null as number | null, ngayVaoLam: '', loaiHinhLamViec: 'TOAN_THOI_GIAN' as LoaiHinhLamViec, nhomLaoDong: 'XOAY_CA' as NhomLaoDong, quanLyTrucTiepId: null as number | null })
const loi = ref('')
watch(open, (mo) => {
  if (!mo) return
  const d = deNghi.value
  f.value = {
    boPhanId: d?.boPhanId ?? props.hoSo.phieuNhuCau.boPhanId, chucDanhId: d?.chucDanhId ?? props.hoSo.phieuNhuCau.chucDanhId,
    capBacId: d?.capBacId ?? null, ngayVaoLam: d?.ngayVaoLamDuKien ?? sangLocalDate(new Date()),
    loaiHinhLamViec: d?.loaiHinhLamViec ?? 'TOAN_THOI_GIAN', nhomLaoDong: d?.nhomLaoDong ?? 'XOAY_CA', quanLyTrucTiepId: null,
  }
  loi.value = ''
})

const { danhSach: boPhan } = useCayBoPhan(true)
const { danhSach: chucDanh } = useChucDanh(() => f.value.boPhanId || null, true)
const { danhSach: capBac } = useCapBac()
const { tuKhoa, luaChon: luaChonNv } = useChonNhanVienLienKet()
const luaChonBp = computed(() => luaChonBoPhan(boPhan.value))
const luaChonCd = computed<LuaChon<number>[]>(() => chucDanh.value.map((c) => ({ value: c.id, label: c.ten })))
const luaChonCb = computed<LuaChon<number>[]>(() => capBac.value.map((c) => ({ value: c.id, label: t('chung.capBac', { bac: c.bac, ten: c.ten }) })))
const luaChonNhom = computed<LuaChon<NhomLaoDong>[]>(() => (['XOAY_CA', 'BO'] as const).map((n) => ({ value: n, label: t(`chung.nhomLaoDong.${n}`) })))
const luaChonLoaiHinh = computed<LuaChon<LoaiHinhLamViec>[]>(() =>
  (['TOAN_THOI_GIAN', 'BAN_THOI_GIAN', 'THOI_VU'] as const).map((l) => ({ value: l, label: t(`tuyenDung.enum.loaiHinh.${l}`) })))

const p = computed(() => props.hoSo.phieuNhuCau)
const buoc = computed(() => [
  props.hoSo.nhanVienCu ? t('tuyenDung.tiepNhan.buoc.taiTuyen', { ma: props.hoSo.nhanVienCu.maNhanVien }) : t('tuyenDung.tiepNhan.buoc.nhanVienMoi'),
  ...(props.hoSo.chungChi.length ? [t('tuyenDung.tiepNhan.buoc.chungChi', { so: props.hoSo.chungChi.length })] : []),
  ...(props.hoSo.tep.length ? [t('tuyenDung.tiepNhan.buoc.tep', { so: props.hoSo.tep.length })] : []),
  t('tuyenDung.tiepNhan.buoc.quyetDinh'),
  t('tuyenDung.tiepNhan.buoc.phieu', { truoc: p.value.soDaTiepNhan, sau: p.value.soDaTiepNhan + 1, tong: p.value.soLuong }),
])

async function tiepNhan(): Promise<void> {
  loi.value = ''
  try {
    const kq = await tiepNhanAsync({
      hoSoTuyenDungId: props.hoSo.id, boPhanId: f.value.boPhanId, chucDanhId: f.value.chucDanhId, capBacId: f.value.capBacId,
      quanLyTrucTiepId: f.value.quanLyTrucTiepId, ngayVaoLam: f.value.ngayVaoLam, loaiHinhLamViec: f.value.loaiHinhLamViec,
      nhomLaoDong: f.value.nhomLaoDong, rowVersionHoSo: props.hoSo.rowVersion, rowVersionPhieu: p.value.rowVersion,
    })
    open.value = false
    emit('xong', kq)
  } catch (e) {
    loi.value = chuanHoaLoi(e).message
  }
}
</script>

<template>
  <WinDrawer v-model:open="open" width="720px" :persistent="dangLuu" :title="t('tuyenDung.tiepNhan.tieuDe', { ma: props.hoSo.maHoSo, ten: props.hoSo.hoTen })">
    <div class="flex flex-col gap-6">
      <WinInfoBar v-if="loi" severity="error" :message="loi" />
      <WinInfoBar
        v-if="props.hoSo.nhanVienCu" severity="warning"
        :message="t('thongBao.W5002', { ten: props.hoSo.nhanVienCu.hoTen, ma: props.hoSo.nhanVienCu.maNhanVien })"
      />
      <section class="flex flex-col gap-2">
        <h3 class="text-base font-semibold text-fg">{{ t('tuyenDung.tiepNhan.kiemTra') }}</h3>
        <p v-if="thieu.size === 0" class="text-sm text-success-fg">{{ t('tuyenDung.tiepNhan.du') }}</p>
        <ul class="grid gap-x-6 gap-y-1.5 sm:grid-cols-2">
          <li v-for="m in mucHien" :key="m" class="flex items-center gap-2 text-sm">
            <X v-if="thieu.has(m)" :size="15" :stroke-width="2.25" class="shrink-0 text-danger-fg" aria-hidden="true" />
            <Check v-else :size="15" :stroke-width="2.25" class="shrink-0 text-success-fg" aria-hidden="true" />
            <span :class="thieu.has(m) ? 'text-fg' : 'text-fg-muted'">{{ t(`tuyenDung.truongTiepNhan.${m}`) }}</span>
            <button
              v-if="thieu.has(m) && m !== 'DE_NGHI_DONG_Y'" type="button" class="ml-auto text-xs text-accent hover:underline"
              @click="emit('boSung', MUC_NHAN_VIEC.has(m) ? 'nhanViec' : 'hoSo')"
            >
              {{ t('tuyenDung.tiepNhan.boSung') }}
            </button>
          </li>
        </ul>
      </section>
      <section class="flex flex-col gap-3">
        <h3 class="text-base font-semibold text-fg">{{ t('tuyenDung.tiepNhan.congViec') }}</h3>
        <div class="grid gap-4 sm:grid-cols-3">
          <WinComboBox :model-value="f.boPhanId" :options="luaChonBp" :label="t('tuyenDung.tiepNhan.truong.boPhanId')" required @update:model-value="(v) => { f.boPhanId = v ?? 0; f.chucDanhId = 0 }" />
          <WinComboBox v-model="f.chucDanhId" :options="luaChonCd" :label="t('tuyenDung.tiepNhan.truong.chucDanhId')" required />
          <WinComboBox v-model="f.capBacId" :options="luaChonCb" :label="t('tuyenDung.tiepNhan.truong.capBacId')" clearable />
          <WinDatePicker v-model="f.ngayVaoLam" :label="t('tuyenDung.tiepNhan.truong.ngayVaoLam')" required />
          <WinComboBox v-model="f.loaiHinhLamViec" :options="luaChonLoaiHinh" :label="t('tuyenDung.tiepNhan.truong.loaiHinhLamViec')" required />
          <WinComboBox v-model="f.nhomLaoDong" :options="luaChonNhom" :label="t('tuyenDung.tiepNhan.truong.nhomLaoDong')" required />
          <WinComboBox v-model="f.quanLyTrucTiepId" :options="luaChonNv" :label="t('tuyenDung.tiepNhan.truong.quanLyTrucTiepId')" clearable class="sm:col-span-3" @tim-kiem="tuKhoa = $event" />
        </div>
      </section>
      <section class="rounded-lg bg-subtle p-4">
        <h3 class="text-sm font-semibold text-fg">{{ t('tuyenDung.tiepNhan.seLam') }}</h3>
        <ul class="mt-1 list-disc pl-5 text-sm text-fg-muted">
          <li v-for="b in buoc" :key="b">{{ b }}</li>
        </ul>
      </section>
    </div>
    <template #footer>
      <WinButton :disabled="dangLuu" @click="open = false">{{ t('chung.huy') }}</WinButton>
      <WinButton variant="accent" :loading="dangLuu" :disabled="thieu.size > 0 || !f.boPhanId || !f.chucDanhId || !f.ngayVaoLam" @click="tiepNhan">
        {{ t('tuyenDung.tiepNhan.nut') }}
      </WinButton>
    </template>
  </WinDrawer>
</template>
