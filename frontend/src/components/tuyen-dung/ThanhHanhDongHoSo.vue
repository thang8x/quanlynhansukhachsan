<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { CalendarPlus, ClipboardList, Copy, EyeOff, FilePlus2, Pencil, UserCheck, UserRound, UserX, Undo2 } from 'lucide-vue-next'
import { WinButton, WinComboBox, WinDialog } from '@/components/ui'
import DialogDatLich from './DialogDatLich.vue'
import DialogKetQuaTiepNhan from './DialogKetQuaTiepNhan.vue'
import DialogKhongTuyen from './DialogKhongTuyen.vue'
import DialogYKien from './DialogYKien.vue'
import FormDeNghi from './FormDeNghi.vue'
import FormThongTinNhanViec from './FormThongTinNhanViec.vue'
import MenuChuyenSang from './MenuChuyenSang.vue'
import TiepNhanDrawer from './TiepNhanDrawer.vue'
import { useGhiHoSo } from '@/composables/useHoSoTuyenDung'
import { useQuyTrinhTuyenDung } from '@/composables/useQuyTrinhTuyenDung'
import { usePhieuDangTuyen } from '@/composables/useTuyenDung'
import type { ChiTietHoSoQuery, TiepNhanUngVienMutation, TrangThaiHoSoTuyenDung } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { chuanHoaLoi } from '@/utils/loi'

type HoSo = NonNullable<ChiTietHoSoQuery['chiTietHoSoTuyenDung']>
type KetQua = NonNullable<NonNullable<TiepNhanUngVienMutation['tiepNhanUngVien']>['ketQua']>

/** Thanh hành động hồ sơ – nút theo `hanhDongDuocPhep`; nút chính đổi theo bước (đặt lịch → lập đề nghị → tiếp nhận). */
const props = defineProps<{ hoSo: HoSo }>()
const { t } = useI18n()
const router = useRouter()
const thongBao = useThongBaoStore()
const { chuyenAsync, saoChepAsync, anDanhAsync, dangLuu } = useGhiHoSo()
const { huyTiepNhanAsync } = useQuyTrinhTuyenDung()

const duoc = computed(() => new Set(props.hoSo.hanhDongDuocPhep))
const laHr = computed(() => props.hoSo.thongTinNhanViec !== null)
const vongKe = computed(() => Math.max(0, ...props.hoSo.phongVan.map((p) => p.vong)) + 1)
const macDinh = computed(() => ({ boPhanId: props.hoSo.phieuNhuCau.boPhanId, chucDanhId: props.hoSo.phieuNhuCau.chucDanhId }))

const mo = ref({ nhanViec: false, datLich: false, deNghi: false, tiepNhan: false, ketQua: false, loai: false, saoChep: false, anDanh: false, huyTn: false })
const ketQua = ref<KetQua | null>(null)

async function chuyen(dich: TrangThaiHoSoTuyenDung): Promise<void> {
  if (dich === 'KHONG_TUYEN') {
    mo.value.loai = true
    return
  }
  try {
    await chuyenAsync(props.hoSo.id, props.hoSo.rowVersion, dich)
    thongBao.thanhCong(t('thongBao.N5007', { ma: props.hoSo.maHoSo, trangThai: t(`tuyenDung.enum.trangThaiHoSo.${dich}`) }))
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  }
}

const phieuDich = ref<number | null>(null)
const { luaChon: luaChonPhieu } = usePhieuDangTuyen(() => mo.value.saoChep)
const luaChonPhieuKhac = computed(() => luaChonPhieu.value.filter((p) => p.value !== props.hoSo.phieuNhuCauTuyenDungId))
async function saoChep(): Promise<void> {
  if (!phieuDich.value) return
  try {
    const kq = await saoChepAsync(props.hoSo.id, phieuDich.value)
    thongBao.thanhCong(t('thongBao.N5008', { ma: kq.maHoSo }))
    mo.value.saoChep = false
    void router.push({ name: 'nhan-su.tuyen-dung.ho-so', params: { id: kq.id } })
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  }
}
async function anDanh(): Promise<void> {
  try {
    await anDanhAsync(props.hoSo.id)
    thongBao.thanhCong(t('thongBao.N5020'))
    mo.value.anDanh = false
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  }
}
async function huyTiepNhan(lyDo: string | null): Promise<void> {
  await huyTiepNhanAsync(props.hoSo.id, lyDo ?? '', props.hoSo.rowVersion)
  thongBao.thanhCong(t('thongBao.N5019'))
}
function xongTiepNhan(kq: KetQua): void {
  ketQua.value = kq
  mo.value.ketQua = true
}
function boSung(nhom: 'nhanViec' | 'hoSo'): void {
  mo.value.tiepNhan = false
  if (nhom === 'nhanViec') mo.value.nhanViec = true
  else suaHoSo()
}
/** Sửa hồ sơ mở trang riêng (không dùng drawer). */
const suaHoSo = () => router.push({ name: 'nhan-su.tuyen-dung.ho-so.sua', params: { id: props.hoSo.id } })
const chuyenTay = computed(() => props.hoSo.chuyenSangDuoc)
</script>

<template>
  <div class="flex flex-wrap items-center gap-2">
    <WinButton v-if="duoc.has('TIEP_NHAN')" variant="accent" :icon="UserCheck" @click="mo.tiepNhan = true">{{ t('tuyenDung.hoSo.hanhDong.tiepNhan') }}</WinButton>
    <WinButton v-if="duoc.has('TAO_DE_NGHI')" :variant="props.hoSo.trangThai === 'PHONG_VAN' ? 'accent' : 'standard'" :icon="FilePlus2" @click="mo.deNghi = true">
      {{ t('tuyenDung.hoSo.hanhDong.lapDeNghi') }}
    </WinButton>
    <WinButton v-if="duoc.has('DAT_LICH_PHONG_VAN')" :variant="['MOI', 'SANG_LOC'].includes(props.hoSo.trangThai) ? 'accent' : 'standard'" :icon="CalendarPlus" @click="mo.datLich = true">
      {{ t('tuyenDung.hoSo.hanhDong.datLich') }}
    </WinButton>
    <WinButton v-if="laHr && ['DE_NGHI', 'NHAN_VIEC'].includes(props.hoSo.trangThai)" :icon="ClipboardList" @click="mo.nhanViec = true">
      {{ t('tuyenDung.hoSo.hanhDong.nhanViec') }}
    </WinButton>
    <WinButton v-if="duoc.has('CAP_NHAT')" :icon="Pencil" @click="suaHoSo">{{ t('tuyenDung.hoSo.hanhDong.sua') }}</WinButton>
    <WinButton v-if="duoc.has('SAO_CHEP')" variant="subtle" :icon="Copy" @click="phieuDich = null; mo.saoChep = true">{{ t('tuyenDung.hoSo.hanhDong.saoChep') }}</WinButton>
    <RouterLink v-if="props.hoSo.nhanVien" :to="{ name: 'nhan-su.nhan-vien.chi-tiet', params: { id: props.hoSo.nhanVien.id } }">
      <WinButton :icon="UserRound">{{ t('tuyenDung.hoSo.hanhDong.moNhanVien') }}</WinButton>
    </RouterLink>
    <WinButton v-if="duoc.has('HUY_TIEP_NHAN')" variant="subtle" :icon="Undo2" @click="mo.huyTn = true">{{ t('tuyenDung.hoSo.hanhDong.huyTiepNhan') }}</WinButton>
    <WinButton v-if="chuyenTay.includes('KHONG_TUYEN')" variant="subtle" :icon="UserX" @click="mo.loai = true">{{ t('tuyenDung.hoSo.hanhDong.loai') }}</WinButton>
    <WinButton v-if="duoc.has('AN_DANH')" variant="subtle" :icon="EyeOff" @click="mo.anDanh = true">{{ t('tuyenDung.hoSo.hanhDong.anDanh') }}</WinButton>
    <MenuChuyenSang :dich="chuyenTay.filter((d) => d !== 'KHONG_TUYEN')" @chon="chuyen" />
  </div>

  <FormThongTinNhanViec v-model:open="mo.nhanViec" :ho-so="props.hoSo" />
  <DialogDatLich v-model:open="mo.datLich" :ho-so-id="props.hoSo.id" :vong-ke="vongKe" />
  <FormDeNghi v-model:open="mo.deNghi" :ho-so-id="props.hoSo.id" :de-nghi="null" :mac-dinh="macDinh" />
  <TiepNhanDrawer v-model:open="mo.tiepNhan" :ho-so="props.hoSo" @bo-sung="boSung" @xong="xongTiepNhan" />
  <DialogKetQuaTiepNhan v-model:open="mo.ketQua" :ket-qua="ketQua" />
  <DialogKhongTuyen v-model:open="mo.loai" :ho-so="props.hoSo" />
  <DialogYKien
    v-model:open="mo.huyTn" :title="t('tuyenDung.tiepNhan.huy.tieuDe')" :mo-ta="t('thongBao.Q5004')" :nhan="t('tuyenDung.tiepNhan.truong.lyDo')"
    :xac-nhan="t('tuyenDung.hoSo.hanhDong.huyTiepNhan')" bat-buoc tone="danger" :thuc-hien="huyTiepNhan"
  />
  <WinDialog
    v-model:open="mo.anDanh" :title="t('tuyenDung.hoSo.dialog.anDanh')" :message="t('thongBao.Q5003')" tone="danger"
    :confirm-text="t('tuyenDung.hoSo.hanhDong.anDanh')" :cancel-text="t('chung.dong')" :loading="dangLuu" @confirm="anDanh"
  />
  <WinDialog
    v-model:open="mo.saoChep" :title="t('tuyenDung.hoSo.dialog.saoChep')" :confirm-text="t('tuyenDung.hoSo.hanhDong.saoChep')"
    :cancel-text="t('chung.dong')" :loading="dangLuu" @confirm="saoChep"
  >
    <div class="flex flex-col gap-3">
      <p class="text-fg-muted">{{ t('tuyenDung.hoSo.dialog.moTaSaoChep') }}</p>
      <WinComboBox v-model="phieuDich" :options="luaChonPhieuKhac" :label="t('tuyenDung.hoSo.dialog.phieuDich')" required />
    </div>
  </WinDialog>
</template>
