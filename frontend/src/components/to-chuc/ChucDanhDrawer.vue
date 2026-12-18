<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'
import { WinButton, WinComboBox, WinDrawer, WinInfoBar, WinTextBox } from '@/components/ui'
import { NHAN_TRINH_DO, useLuuToChuc } from '@/composables/useToChuc'
import type { BoPhanFieldsFragment, ChucDanhFieldsFragment, TrinhDoYeuCau } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { LuaChon } from '@/types/ui'
import { luaChonBoPhan } from '@/utils/cayBoPhan'
import { loiBatBuoc, xoaLoi } from '@/utils/kiemTraForm'
import { chuanHoaLoi } from '@/utils/loi'

/** Thêm / sửa chức danh. Số ngày thử việc tối đa suy ra từ trình độ (Điều 25 BLLĐ) – backend tính. */
const props = defineProps<{ chucDanh: ChucDanhFieldsFragment | null; dsBoPhan: readonly BoPhanFieldsFragment[] }>()
const open = defineModel<boolean>('open', { required: true })

const DO_DAI = { ma: 20, ten: 200 } as const
const LUA_CHON_TRINH_DO: LuaChon<TrinhDoYeuCau>[] = (Object.keys(NHAN_TRINH_DO) as TrinhDoYeuCau[]).map((k) => ({
  value: k,
  label: NHAN_TRINH_DO[k],
}))

const form = reactive({ ma: '', ten: '', boPhanId: null as number | null, trinhDoYeuCau: null as TrinhDoYeuCau | null })
const loiTruong = reactive<{ ma?: string; ten?: string; boPhanId?: string; trinhDoYeuCau?: string }>({})
const loiChung = ref('')
const { dangLuu, taoChucDanhAsync, capNhatChucDanhAsync } = useLuuToChuc()
const thongBao = useThongBaoStore()
const luaChonBp = computed(() => luaChonBoPhan(props.dsBoPhan))

watch(open, (mo) => {
  if (!mo) return
  const c = props.chucDanh
  Object.assign(form, {
    ma: c?.ma ?? '',
    ten: c?.ten ?? '',
    boPhanId: c?.boPhanId ?? null,
    trinhDoYeuCau: c?.trinhDoYeuCau ?? 'PHO_THONG',
  })
  xoaLoi(loiTruong)
  loiChung.value = ''
})

const MA_LOI_THEO_TRUONG: Readonly<Record<string, keyof typeof loiTruong>> = {
  MA_CHUC_DANH_DA_TON_TAI: 'ma',
  BO_PHAN_DA_NGUNG: 'boPhanId',
  BO_PHAN_KHONG_TON_TAI: 'boPhanId',
}

async function luu(): Promise<void> {
  xoaLoi(loiTruong)
  loiChung.value = ''
  loiTruong.ma = loiBatBuoc(form.ma, DO_DAI.ma, 'mã chức danh')
  loiTruong.ten = loiBatBuoc(form.ten, DO_DAI.ten, 'tên chức danh')
  if (form.boPhanId == null) loiTruong.boPhanId = 'Vui lòng chọn bộ phận.'
  if (!form.trinhDoYeuCau) loiTruong.trinhDoYeuCau = 'Vui lòng chọn trình độ.'
  const { boPhanId, trinhDoYeuCau } = form
  if (Object.values(loiTruong).some(Boolean) || boPhanId == null || !trinhDoYeuCau) return

  const duLieu = { ma: form.ma.trim(), ten: form.ten.trim(), boPhanId, trinhDoYeuCau }
  try {
    const kq = props.chucDanh
      ? await capNhatChucDanhAsync({ ...duLieu, id: props.chucDanh.id, rowVersion: props.chucDanh.rowVersion })
      : await taoChucDanhAsync(duLieu)
    thongBao.thanhCong(props.chucDanh ? 'Đã lưu chức danh' : 'Đã thêm chức danh', kq.ten)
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
  <WinDrawer v-model:open="open" :title="props.chucDanh ? 'Sửa chức danh' : 'Thêm chức danh'" :subtitle="props.chucDanh?.ten" :persistent="dangLuu">
    <form id="form-chuc-danh" class="flex flex-col gap-4" novalidate @submit.prevent="luu">
      <WinInfoBar v-if="loiChung" severity="error" :message="loiChung" />
      <WinTextBox v-model="form.ma" label="Mã chức danh" required :error="loiTruong.ma" hint="VD: FO-NVLT" autocomplete="off" />
      <WinTextBox v-model="form.ten" label="Tên chức danh" required :error="loiTruong.ten" autocomplete="off" />
      <WinComboBox
        v-model="form.boPhanId"
        :options="luaChonBp"
        label="Bộ phận"
        required
        :error="loiTruong.boPhanId"
        hint="Bộ phận con dùng được chức danh của bộ phận cấp trên."
      />
      <WinComboBox
        v-model="form.trinhDoYeuCau"
        :options="LUA_CHON_TRINH_DO"
        label="Trình độ yêu cầu"
        required
        :error="loiTruong.trinhDoYeuCau"
        hint="Quyết định thời gian thử việc tối đa: 60 / 30 / 6 ngày làm việc."
      />
    </form>
    <template #footer>
      <WinButton :disabled="dangLuu" @click="open = false">Hủy</WinButton>
      <WinButton variant="accent" type="submit" form="form-chuc-danh" :loading="dangLuu">Lưu</WinButton>
    </template>
  </WinDrawer>
</template>
