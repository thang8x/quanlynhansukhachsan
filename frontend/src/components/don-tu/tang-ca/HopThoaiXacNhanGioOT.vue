<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinButton, WinDialog, WinInfoBar, WinTextArea, WinTimePicker } from '@/components/ui'
import BangPhanDoanOT from './BangPhanDoanOT.vue'
import { useGoiYGioOT } from '@/composables/useChamCong'
import { useThaoTacPhieuOT, type PhieuTomTat } from '@/composables/usePhieuOT'
import { chuanHoaLoi } from '@/utils/loi'
import type { XuLyLoi } from '@/composables/useDonNghi'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { dinhDangSo } from '@/utils/dinhDang'
import { catPhanDoan, gioCuaThoiDiem, khoangGio, khoangThucTe, tongPhanDoan } from '@/utils/phieuOT'

/**
 * Xác nhận giờ thực tế (module-4/05 §3.5): hai ô giờ mặc định bằng khoảng đã duyệt, xem trước phân đoạn bằng cách cắt
 * phân đoạn đã duyệt (ước tính – backend phân đoạn lại khi lưu). Ngoài khoảng duyệt ⇒ E7017, bấm xác nhận không gửi.
 */
const props = defineProps<{ phieu: PhieuTomTat; xuLyLoi: XuLyLoi }>()
const mo = defineModel<boolean>('open', { required: true })
const emit = defineEmits<{ daXuLy: [] }>()
const { t } = useI18n()
const thongBao = useThongBaoStore()
const thaoTac = useThaoTacPhieuOT()
const gioBatDau = ref(gioCuaThoiDiem(props.phieu.thoiDiemBatDau))
const gioKetThuc = ref(gioCuaThoiDiem(props.phieu.thoiDiemKetThuc))
const loi = ref('')
// M5 (5C): gợi ý giờ từ giờ quét; lệch giờ quét > 5' ⇒ BE trả E8022 ⇒ bắt buộc ghi chú (W8020 / W8021 báo sau lưu).
const ghiChu = ref('')
const canGhiChu = ref(false)
const { goiY } = useGoiYGioOT(() => props.phieu.id)
function apDungGoiY(): void {
  if (goiY.value?.gioBatDauGoiY) gioBatDau.value = goiY.value.gioBatDauGoiY.slice(0, 5)
  if (goiY.value?.gioKetThucGoiY) gioKetThuc.value = goiY.value.gioKetThucGoiY.slice(0, 5)
}
const CANH_BAO_GIO_QUET = ['W8020', 'W8021']

const khoang = computed(() => khoangThucTe(props.phieu.thoiDiemBatDau, props.phieu.thoiDiemKetThuc, gioBatDau.value, gioKetThuc.value))
const doanMoi = computed(() => (khoang.value ? catPhanDoan(props.phieu.phanDoan, khoang.value.tu, khoang.value.den) : []))
const tong = computed(() => tongPhanDoan(doanMoi.value))
const loiKhoang = computed(() => (gioBatDau.value && gioKetThuc.value && !khoang.value ? t('thongBao.E7017') : ''))

async function xacNhan(): Promise<void> {
  if (!khoang.value) return
  loi.value = ''
  try {
    if (canGhiChu.value && !ghiChu.value.trim()) {
      loi.value = t('thongBao.E8022')
      return
    }
    const kq = await thaoTac.xacNhanGioAsync(props.phieu.id, props.phieu.rowVersion, gioBatDau.value, gioKetThuc.value, ghiChu.value)
    thongBao.thanhCong(t('thongBao.N7008', { gio: dinhDangSo(kq.phieu.gioCongNhan ?? kq.phieu.soGio) }))
    for (const cb of kq.canhBao.filter((c) => CANH_BAO_GIO_QUET.includes(c))) thongBao.canhBao(t('thongBao.' + cb))
    mo.value = false
    emit('daXuLy')
  } catch (e) {
    if (chuanHoaLoi(e).ma === 'THIEU_GHI_CHU_LECH_GIO') canGhiChu.value = true
    props.xuLyLoi(e, (m) => (loi.value = m))
  }
}
</script>

<template>
  <WinDialog
    v-model:open="mo" :title="t('tangCa.thaoTac.tieuDeXacNhan')" :confirm-text="t('tangCa.thaoTac.xacNhanGio')"
    :cancel-text="t('chung.dong')" :loading="thaoTac.dangLuu.value" @confirm="xacNhan"
  >
    <div class="flex flex-col gap-4">
      <p class="text-fg-muted">
        {{ t('tangCa.thaoTac.moTaXacNhan', { khoang: khoangGio(props.phieu.thoiDiemBatDau, props.phieu.thoiDiemKetThuc) }) }}
      </p>
      <WinInfoBar v-if="loi" severity="error" :message="loi" />
      <div v-if="goiY" class="flex flex-wrap items-center gap-2 rounded-md border border-stroke bg-subtle px-3 py-2 text-sm">
        <span class="text-fg-muted">{{ t('chamCong.goiY.gioQuet') }}</span>
        <span class="tabular-nums text-fg">
          {{ goiY.vaoThucTe ? gioCuaThoiDiem(goiY.vaoThucTe) : '—' }} – {{ goiY.raThucTe ? gioCuaThoiDiem(goiY.raThucTe) : '—' }}
        </span>
        <WinButton v-if="goiY.gioBatDauGoiY" class="ml-auto" size="sm" variant="subtle" @click="apDungGoiY">
          {{ t('chamCong.goiY.apDung', { tu: goiY.gioBatDauGoiY.slice(0, 5), den: goiY.gioKetThucGoiY?.slice(0, 5) ?? '' }) }}
        </WinButton>
        <span v-else class="ml-auto text-xs text-warning-fg">{{ t('thongBao.W8021') }}</span>
      </div>
      <div class="grid grid-cols-2 gap-3">
        <WinTimePicker v-model="gioBatDau" :label="t('tangCa.thaoTac.gioBatDauThucTe')" required />
        <WinTimePicker v-model="gioKetThuc" :label="t('tangCa.thaoTac.gioKetThucThucTe')" :error="loiKhoang || undefined" required />
      </div>
      <WinTextArea v-model="ghiChu" :label="t('chamCong.goiY.ghiChu')" :required="canGhiChu" :maxlength="1000" :rows="2" />
      <section v-if="khoang" class="flex flex-col gap-2">
        <h3 class="flex items-baseline justify-between text-sm font-semibold text-fg">
          {{ t('tangCa.thaoTac.phanDoanMoi') }}
          <span class="tabular-nums">{{ t('donTu.donViSo.gio', { n: dinhDangSo(tong.soGio) }) }}</span>
        </h3>
        <BangPhanDoanOT :doan="doanMoi" />
        <p class="text-xs text-fg-muted">{{ t('tangCa.thaoTac.uocTinh') }}</p>
      </section>
    </div>
  </WinDialog>
</template>
