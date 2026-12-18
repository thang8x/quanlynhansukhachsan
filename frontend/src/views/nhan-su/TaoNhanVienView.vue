<script setup lang="ts">
import { computed, reactive, ref } from 'vue'
import { useRouter } from 'vue-router'
import { ArrowLeft, ArrowRight, Check } from 'lucide-vue-next'
import { WinButton, WinComboBox, WinInfoBar, WinTextBox } from '@/components/ui'
import TruongGiayToTaiChinh from '@/components/nhan-vien/TruongGiayToTaiChinh.vue'
import TruongLienHeCongViec from '@/components/nhan-vien/TruongLienHeCongViec.vue'
import TruongThongTinCaNhan from '@/components/nhan-vien/TruongThongTinCaNhan.vue'
import { useGhiNhanVien } from '@/composables/useGhiNhanVien'
import { useQuocTichVietNam } from '@/composables/useDanhMuc'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { TrangThaiNhanVien } from '@/graphql/generated/graphql'
import type { LuaChon } from '@/types/ui'
import { sangLocalDate } from '@/utils/dinhDang'
import {
  DO_DAI,
  TRUONG_THEO_MA_LOI,
  formTrong,
  kiemTraForm,
  sangBaoHiemThue,
  sangCongViec,
  sangDinhDanh,
  sangGiayTo,
  sangLienHe,
  sangNganHang,
  sangNhanThan,
  tabCuaTruong,
  type FormNhanVien,
  type LoiForm,
  type TabHoSo,
} from '@/utils/formNhanVien'
import { loiBatBuoc } from '@/utils/kiemTraForm'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Tạo NV trực tiếp (F2B.3 – chỉ dùng khởi tạo dữ liệu / ngoại lệ, D1; NV mới thường đi qua tiếp nhận ứng viên).
 * 5 bước, kiểm tra từng bước bằng cùng bộ quy tắc với form sửa (`utils/formNhanVien`).
 */
interface Buoc {
  ten: string
  tabs: readonly TabHoSo[]
}
const BUOC: readonly Buoc[] = [
  { ten: 'Thông tin cá nhân', tabs: ['dinhDanh', 'nhanThan'] },
  { ten: 'Giấy tờ & tài chính', tabs: ['giayTo', 'baoHiemThue', 'nganHang'] },
  { ten: 'Liên hệ', tabs: ['lienHe'] },
  { ten: 'Công việc', tabs: ['congViec'] },
  { ten: 'Xác nhận', tabs: [] },
]
const TAT_CA_TAB = BUOC.flatMap((b) => b.tabs)
const LUA_CHON_TRANG_THAI: LuaChon<TrangThaiNhanVien>[] = [
  { value: 'THU_VIEC', label: 'Thử việc' },
  { value: 'CHINH_THUC', label: 'Chính thức' },
]

const router = useRouter()
const thongBao = useThongBaoStore()
const { id: vietNamId } = useQuocTichVietNam()
const { dangLuu, taoAsync } = useGhiNhanVien()

const buoc = ref(0)
const form = ref<FormNhanVien>(formTrong())
const loi = reactive<LoiForm>({})
const trangThaiBanDau = ref<TrangThaiNhanVien | null>('THU_VIEC')
const lyDo = ref('')
const loiXacNhan = reactive<{ trangThai?: string; lyDo?: string }>({})
const loiChung = ref('')

const ctx = () => ({ homNay: sangLocalDate(new Date()), quocTichVietNamId: vietNamId.value })
function datLoi(moi: LoiForm): boolean {
  for (const k of Object.keys(loi) as (keyof LoiForm)[]) delete loi[k]
  Object.assign(loi, moi)
  return !Object.values(moi).some(Boolean)
}

function tiep(): void {
  const b = BUOC[buoc.value]
  if (b && datLoi(kiemTraForm(form.value, b.tabs, ctx()))) buoc.value++
}

/** Bước chứa trường bị lỗi (để nhảy về khi backend trả lỗi theo trường). */
function buocCua(truong: keyof FormNhanVien): number {
  const t = tabCuaTruong(truong)
  return Math.max(0, BUOC.findIndex((b) => b.tabs.includes(t)))
}

async function tao(): Promise<void> {
  loiChung.value = ''
  loiXacNhan.trangThai = trangThaiBanDau.value ? undefined : 'Vui lòng chọn trạng thái.'
  loiXacNhan.lyDo = loiBatBuoc(lyDo.value, DO_DAI.lyDo, 'lý do tạo trực tiếp')
  if (loiXacNhan.trangThai || loiXacNhan.lyDo || !trangThaiBanDau.value) return
  // Kiểm tra lại toàn bộ (người dùng có thể đã quay lại sửa bước trước).
  const tatCa = kiemTraForm(form.value, TAT_CA_TAB, ctx())
  if (!datLoi(tatCa)) {
    const dau = Object.keys(tatCa)[0] as keyof FormNhanVien
    buoc.value = buocCua(dau)
    return
  }
  const f = form.value
  try {
    const nv = await taoAsync({
      dinhDanh: sangDinhDanh(f),
      nhanThan: sangNhanThan(f),
      giayTo: sangGiayTo(f),
      baoHiemThue: sangBaoHiemThue(f),
      lienHe: sangLienHe(f),
      nganHang: sangNganHang(f),
      congViec: sangCongViec(f),
      trangThaiBanDau: trangThaiBanDau.value,
      lyDoKhoiTao: lyDo.value.trim(),
    })
    thongBao.thanhCong('Đã tạo nhân viên', `${nv.maNhanVien} · ${nv.hoTen}`)
    void router.replace({ name: 'nhan-su.nhan-vien.chi-tiet', params: { id: nv.id } })
  } catch (e) {
    const l = chuanHoaLoi(e)
    const truong = TRUONG_THEO_MA_LOI[l.ma]
    if (truong) {
      loi[truong] = l.message
      buoc.value = buocCua(truong)
    } else loiChung.value = l.message
  }
}

const laCuoi = computed(() => buoc.value === BUOC.length - 1)
</script>

<template>
  <div class="mx-auto flex w-full max-w-3xl flex-col gap-4">
    <ol class="flex flex-wrap gap-2" aria-label="Các bước">
      <li
        v-for="(b, i) in BUOC"
        :key="b.ten"
        class="flex items-center gap-2 rounded-md px-2.5 py-1 text-sm"
        :class="i === buoc ? 'bg-accent-soft font-semibold text-accent' : i < buoc ? 'text-fg' : 'text-fg-subtle'"
        :aria-current="i === buoc ? 'step' : undefined"
      >
        <span
          class="flex size-5 items-center justify-center rounded-full text-xs"
          :class="i < buoc ? 'bg-accent text-white' : 'border border-current'"
        >
          <Check v-if="i < buoc" :size="12" :stroke-width="2" />
          <template v-else>{{ i + 1 }}</template>
        </span>
        {{ b.ten }}
      </li>
    </ol>

    <WinInfoBar
      severity="info"
      message="Chỉ tạo trực tiếp khi khởi tạo dữ liệu hoặc trường hợp ngoại lệ; nhân viên mới thông thường được tạo khi tiếp nhận ứng viên."
    />

    <form class="win-layer flex flex-col gap-6 p-5" novalidate @submit.prevent="laCuoi ? tao() : tiep()">
      <WinInfoBar v-if="loiChung" severity="error" :message="loiChung" />
      <TruongThongTinCaNhan v-if="buoc === 0" v-model:form="form" :tabs="BUOC[0]?.tabs ?? []" :loi="loi" />
      <TruongGiayToTaiChinh v-else-if="buoc === 1" v-model:form="form" :tabs="BUOC[1]?.tabs ?? []" :loi="loi" />
      <TruongLienHeCongViec v-else-if="buoc === 2 || buoc === 3" v-model:form="form" :tabs="BUOC[buoc]?.tabs ?? []" :loi="loi" />
      <fieldset v-else class="grid gap-4">
        <legend class="mb-2 text-sm font-semibold text-fg">Xác nhận</legend>
        <p class="text-sm text-fg-muted">
          Tạo hồ sơ <strong class="text-fg">{{ form.hoTen || '—' }}</strong>. Mã nhân viên được sinh tự động khi lưu.
        </p>
        <WinComboBox v-model="trangThaiBanDau" :options="LUA_CHON_TRANG_THAI" label="Trạng thái ban đầu" required :error="loiXacNhan.trangThai" />
        <WinTextBox
          v-model="lyDo"
          label="Lý do tạo trực tiếp"
          required
          :maxlength="DO_DAI.lyDo"
          :error="loiXacNhan.lyDo"
          hint="Ghi vào nhật ký kiểm toán. VD: Nhập dữ liệu ban đầu khi triển khai."
        />
      </fieldset>

      <div class="flex flex-wrap justify-between gap-2 border-t border-stroke pt-4">
        <WinButton v-if="buoc > 0" :icon="ArrowLeft" :disabled="dangLuu" @click="buoc--">Quay lại</WinButton>
        <WinButton v-else :disabled="dangLuu" @click="router.push({ name: 'nhan-su.nhan-vien' })">Hủy</WinButton>
        <WinButton v-if="!laCuoi" type="submit" variant="accent" :icon-right="ArrowRight">Tiếp</WinButton>
        <WinButton v-else type="submit" variant="accent" :icon="Check" :loading="dangLuu">Tạo nhân viên</WinButton>
      </div>
    </form>
  </div>
</template>
