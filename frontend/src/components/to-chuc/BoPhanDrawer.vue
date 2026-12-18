<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'
import { WinButton, WinCheckbox, WinComboBox, WinDrawer, WinInfoBar, WinTextBox } from '@/components/ui'
import { NHAN_NHOM_LAO_DONG, useLuuToChuc } from '@/composables/useToChuc'
import type { BoPhanFieldsFragment, NhomLaoDong } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { LuaChon } from '@/types/ui'
import { hauDueVaChinhNo, luaChonBoPhan } from '@/utils/cayBoPhan'
import { loiBatBuoc, xoaLoi } from '@/utils/kiemTraForm'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Thêm / sửa bộ phận. Trưởng bộ phận KHÔNG sửa ở đây – chỉ qua QĐ bổ nhiệm (D2).
 * Ô "bộ phận cha" loại chính nó + hậu duệ (BR chống vòng lặp; backend vẫn kiểm `BO_PHAN_VONG_LAP`).
 */
const props = defineProps<{
  boPhan: BoPhanFieldsFragment | null
  tatCa: readonly BoPhanFieldsFragment[]
  /** Cha gợi ý khi thêm mới (bộ phận đang chọn trên cây). */
  chaMacDinh?: number | null
}>()
const open = defineModel<boolean>('open', { required: true })
const emit = defineEmits<{ saved: [boPhan: BoPhanFieldsFragment] }>()

const DO_DAI = { ma: 20, ten: 200 } as const
const LUA_CHON_NHOM: LuaChon<NhomLaoDong>[] = (Object.keys(NHAN_NHOM_LAO_DONG) as NhomLaoDong[]).map((k) => ({
  value: k,
  label: NHAN_NHOM_LAO_DONG[k],
}))

const form = reactive({
  ma: '',
  ten: '',
  boPhanChaId: null as number | null,
  nhomLaoDongMacDinh: 'XOAY_CA' as NhomLaoDong | null,
  vanHanh24x7: false,
  huongServiceCharge: false,
})
const loiTruong = reactive<{ ma?: string; ten?: string; boPhanChaId?: string; nhomLaoDongMacDinh?: string }>({})
const loiChung = ref('')
const { dangLuu, taoBoPhanAsync, capNhatBoPhanAsync } = useLuuToChuc()
const thongBao = useThongBaoStore()

const luaChonCha = computed(() =>
  luaChonBoPhan(props.tatCa, props.boPhan ? hauDueVaChinhNo(props.tatCa, props.boPhan.id) : new Set()),
)

watch(open, (mo) => {
  if (!mo) return
  const b = props.boPhan
  Object.assign(form, {
    ma: b?.ma ?? '',
    ten: b?.ten ?? '',
    boPhanChaId: b ? (b.boPhanChaId ?? null) : (props.chaMacDinh ?? null),
    nhomLaoDongMacDinh: b?.nhomLaoDongMacDinh ?? 'XOAY_CA',
    vanHanh24x7: b?.vanHanh24x7 ?? false,
    huongServiceCharge: b?.huongServiceCharge ?? false,
  })
  xoaLoi(loiTruong)
  loiChung.value = ''
})

const MA_LOI_THEO_TRUONG: Readonly<Record<string, keyof typeof loiTruong>> = {
  MA_BO_PHAN_DA_TON_TAI: 'ma',
  BO_PHAN_VONG_LAP: 'boPhanChaId',
  BO_PHAN_CHA_NGUNG: 'boPhanChaId',
}

async function luu(): Promise<void> {
  xoaLoi(loiTruong)
  loiChung.value = ''
  loiTruong.ma = loiBatBuoc(form.ma, DO_DAI.ma, 'mã bộ phận')
  loiTruong.ten = loiBatBuoc(form.ten, DO_DAI.ten, 'tên bộ phận')
  if (!form.nhomLaoDongMacDinh) loiTruong.nhomLaoDongMacDinh = 'Vui lòng chọn nhóm lao động.'
  const nhom = form.nhomLaoDongMacDinh
  if (Object.values(loiTruong).some(Boolean) || !nhom) return

  const duLieu = {
    ma: form.ma.trim(),
    ten: form.ten.trim(),
    boPhanChaId: form.boPhanChaId,
    nhomLaoDongMacDinh: nhom,
    vanHanh24x7: form.vanHanh24x7,
    huongServiceCharge: form.huongServiceCharge,
  }
  try {
    const kq = props.boPhan
      ? await capNhatBoPhanAsync({ ...duLieu, id: props.boPhan.id, rowVersion: props.boPhan.rowVersion })
      : await taoBoPhanAsync(duLieu)
    thongBao.thanhCong(props.boPhan ? 'Đã lưu bộ phận' : 'Đã thêm bộ phận', kq.ten)
    emit('saved', kq)
    open.value = false
  } catch (e) {
    const loi = chuanHoaLoi(e)
    const truong = MA_LOI_THEO_TRUONG[loi.ma]
    if (truong) loiTruong[truong] = loi.message
    else loiChung.value = loi.message
  }
}
</script>

<template>
  <WinDrawer
    v-model:open="open"
    :title="props.boPhan ? 'Sửa bộ phận' : 'Thêm bộ phận'"
    :subtitle="props.boPhan?.ten"
    :persistent="dangLuu"
  >
    <form id="form-bo-phan" class="flex flex-col gap-4" novalidate @submit.prevent="luu">
      <WinInfoBar v-if="loiChung" severity="error" :message="loiChung" />
      <WinTextBox v-model="form.ma" label="Mã bộ phận" required :error="loiTruong.ma" hint="VD: FO-LT" autocomplete="off" />
      <WinTextBox v-model="form.ten" label="Tên bộ phận" required :error="loiTruong.ten" autocomplete="off" />
      <WinComboBox
        v-model="form.boPhanChaId"
        :options="luaChonCha"
        label="Thuộc bộ phận"
        placeholder="(Cấp cao nhất)"
        clearable
        :error="loiTruong.boPhanChaId"
      />
      <WinComboBox
        v-model="form.nhomLaoDongMacDinh"
        :options="LUA_CHON_NHOM"
        label="Nhóm lao động mặc định"
        required
        :error="loiTruong.nhomLaoDongMacDinh"
        hint="Áp cho nhân viên mới của bộ phận; có thể đổi trên từng hồ sơ."
      />
      <WinCheckbox v-model="form.vanHanh24x7" label="Vận hành 24/7" />
      <WinCheckbox v-model="form.huongServiceCharge" label="Hưởng phí dịch vụ (Service charge)" />
      <WinInfoBar
        v-if="props.boPhan"
        severity="info"
        message="Trưởng bộ phận được gán qua quyết định bổ nhiệm, không sửa trực tiếp tại đây."
      />
    </form>
    <template #footer>
      <WinButton :disabled="dangLuu" @click="open = false">Hủy</WinButton>
      <WinButton variant="accent" type="submit" form="form-bo-phan" :loading="dangLuu">Lưu</WinButton>
    </template>
  </WinDrawer>
</template>
