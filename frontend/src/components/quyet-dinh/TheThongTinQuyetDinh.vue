<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { RouterLink } from 'vue-router'
import { ArrowRight, FileText } from 'lucide-vue-next'
import BadgeTrangThaiHopDong from '@/components/hop-dong/BadgeTrangThaiHopDong.vue'
import TheThongTin, { type DongThongTin } from '@/components/nhan-vien/TheThongTin.vue'
import type { ChiTietQuyetDinhQuery, NhomLaoDong } from '@/graphql/generated/graphql'
import { dinhDangNgay, dinhDangNgayGio, dinhDangPhanTram, dinhDangTien } from '@/utils/dinhDang'
import { coLuong, nhomTruong } from '@/utils/formQuyetDinh'

export type ChiTietQuyetDinh = NonNullable<ChiTietQuyetDinhQuery['chiTietQuyetDinh']>

/** Nội dung chi tiết quyết định: thông tin chung, giá trị cũ → mới (công tác), thông tin ký (05 §3.6). */
const props = defineProps<{ quyetDinh: ChiTietQuyetDinh }>()
const { t } = useI18n()

const nhom = computed(() => nhomTruong(props.quyetDinh.loai))
const tenNhom = (n: NhomLaoDong | null | undefined) => (n ? t(`chung.nhomLaoDong.${n}`) : null)

const thongTin = computed<DongThongTin[]>(() => {
  const qd = props.quyetDinh
  const laThoiViec = qd.loai === 'THOI_VIEC'
  const dong: DongThongTin[] = [
    { nhan: t('quyetDinh.truong.loai'), giaTri: t(`quyetDinh.loai.${qd.loai}`) },
    { nhan: t('quyetDinh.truong.nhanVien'), giaTri: `${qd.nhanVien.hoTen} (${qd.nhanVien.maNhanVien}) · ${qd.nhanVien.tenBoPhan}` },
    { nhan: t('quyetDinh.truong.soQuyetDinh'), giaTri: qd.soQuyetDinh },
    { nhan: t(laThoiViec ? 'quyetDinh.truong.ngayNghiViec' : 'quyetDinh.truong.ngayHieuLuc'), giaTri: dinhDangNgay(qd.ngayHieuLuc) },
  ]
  if (qd.ngayHetHieuLuc) dong.push({ nhan: t('quyetDinh.truong.ngayHetHieuLuc'), giaTri: dinhDangNgay(qd.ngayHetHieuLuc) })
  if (nhom.value === 'chucVu') {
    dong.push(
      { nhan: t('quyetDinh.truong.chucVu'), giaTri: qd.chucVu?.ten },
      { nhan: t('quyetDinh.truong.boPhanChucVu'), giaTri: qd.boPhanChucVu?.ten },
    )
    if (qd.laKiemNhiem) dong.push({ nhan: t('quyetDinh.nhiemKy.kiemNhiem'), giaTri: t('quyetDinh.truong.laKiemNhiem') })
  }
  if (laThoiViec) dong.push({ nhan: t('quyetDinh.truong.lyDoNghiViec'), giaTri: qd.lyDoNghiViec?.ten })
  if (nhom.value === 'tien' && qd.soTien != null) dong.push({ nhan: t('quyetDinh.truong.soTien'), giaTri: dinhDangTien(qd.soTien) })
  dong.push(
    { nhan: t(laThoiViec ? 'quyetDinh.truong.ghiChu' : 'quyetDinh.truong.noiDung'), giaTri: qd.noiDung, rong: true },
    { nhan: t('quyetDinh.chiTiet.nguoiLap'), giaTri: `${qd.nguoiTao ?? ''} · ${dinhDangNgayGio(qd.ngayTao)}` },
  )
  if (qd.lyDoHuy) dong.push({ nhan: t('quyetDinh.truong.lyDoHuy'), giaTri: qd.lyDoHuy, rong: true })
  return dong
})

const thongTinKy = computed<DongThongTin[]>(() => {
  const qd = props.quyetDinh
  return [
    { nhan: t('quyetDinh.truong.ngayKy'), giaTri: qd.ngayKy ? dinhDangNgay(qd.ngayKy) : null },
    { nhan: t('quyetDinh.truong.nguoiKy'), giaTri: qd.nguoiKy },
    { nhan: t('quyetDinh.truong.chucVuNguoiKy'), giaTri: qd.chucVuNguoiKy },
    { nhan: t('quyetDinh.chiTiet.thoiDiemApDung'), giaTri: qd.thoiDiemApDung ? dinhDangNgayGio(qd.thoiDiemApDung) : null },
    { nhan: t('quyetDinh.truong.banScan'), giaTri: qd.tenFileBanScan ?? t('quyetDinh.chiTiet.chuaCoBanScan'), rong: true },
  ]
})

/** Lương & phụ cấp mới (3D) – ẩn khi thiếu quyền xem lương (backend trả null / rỗng, `anLuong`). */
const luongMoi = computed<DongThongTin[]>(() => {
  const qd = props.quyetDinh
  if (!coLuong(qd.loai) || qd.anLuong) return []
  const tien = (nhan: string, v: number | null | undefined) =>
    (v === null || v === undefined ? [] : [{ nhan: t(`phuLuc.truong.${nhan}`), giaTri: dinhDangTien(v) }])
  return [
    ...tien('luongCoBanMoi', qd.luongCoBanMoi),
    ...tien('luongHieuQuaMoi', qd.luongHieuQuaMoi),
    ...tien('luongDongBaoHiemMoi', qd.luongDongBaoHiemMoi),
    ...qd.phuCap.map((p) => ({
      nhan: p.tenLoaiPhuCap,
      giaTri: p.tyLeMoi !== null && p.tyLeMoi !== undefined ? dinhDangPhanTram(p.tyLeMoi / 100) : dinhDangTien(p.soTienMoi ?? 0),
    })),
  ]
})

/** Công tác: giá trị hiện tại của NV (hoặc giá trị lúc áp dụng) → theo quyết định; null ở "mới" = giữ nguyên. */
const thayDoi = computed(() => {
  const qd = props.quyetDinh
  const cu = qd.giaTriCu
  const giuNguyen = t('quyetDinh.truong.giuNguyen')
  return [
    { nhan: t('quyetDinh.truong.boPhanMoi'), cu: cu?.tenBoPhan, moi: qd.boPhanMoi?.ten ?? giuNguyen },
    { nhan: t('quyetDinh.truong.chucDanhMoi'), cu: cu?.tenChucDanh, moi: qd.chucDanhMoi?.ten ?? giuNguyen },
    { nhan: t('quyetDinh.truong.capBacMoi'), cu: cu?.tenCapBac, moi: qd.capBacMoi?.ten ?? giuNguyen },
    { nhan: t('quyetDinh.truong.nhomLaoDongMoi'), cu: tenNhom(cu?.nhomLaoDong), moi: tenNhom(qd.nhomLaoDongMoi) ?? giuNguyen },
  ]
})
</script>

<template>
  <div class="grid gap-4 lg:grid-cols-2">
    <TheThongTin :tieu-de="t('quyetDinh.chiTiet.thongTin')" :dong="thongTin" />
    <div class="flex flex-col gap-4">
      <section v-if="nhom === 'congTac'" class="win-layer flex flex-col gap-3 p-4" :aria-label="t('quyetDinh.chiTiet.thayDoi')">
        <h2 class="text-base font-semibold text-fg">{{ t('quyetDinh.chiTiet.thayDoi') }}</h2>
        <table class="w-full text-sm">
          <thead>
            <tr class="text-left text-xs text-fg-muted">
              <th class="pb-2 font-normal" />
              <th class="pb-2 font-normal">{{ t('quyetDinh.chiTiet.cu') }}</th>
              <th class="w-6 pb-2" />
              <th class="pb-2 font-normal">{{ t('quyetDinh.chiTiet.moi') }}</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="d in thayDoi" :key="d.nhan" class="border-t border-stroke">
              <th scope="row" class="py-2 pr-3 text-left text-xs font-normal text-fg-muted">{{ d.nhan }}</th>
              <td class="py-2 text-fg-muted">{{ d.cu || '—' }}</td>
              <td class="py-2 text-fg-subtle"><ArrowRight :size="14" aria-hidden="true" /></td>
              <td class="py-2 font-semibold text-fg">{{ d.moi }}</td>
            </tr>
          </tbody>
        </table>
      </section>
      <section
        v-if="luongMoi.length || props.quyetDinh.phuLucHopDong" class="win-layer flex flex-col gap-3 p-4"
        :aria-label="t('phuLuc.quyetDinh.nhom')"
      >
        <h2 class="text-base font-semibold text-fg">{{ t('phuLuc.quyetDinh.nhom') }}</h2>
        <dl v-if="luongMoi.length" class="grid grid-cols-[auto_1fr] gap-x-4 gap-y-1 text-sm">
          <template v-for="d in luongMoi" :key="d.nhan">
            <dt class="text-fg-muted">{{ d.nhan }}</dt>
            <dd class="text-right tabular-nums text-fg">{{ d.giaTri }}</dd>
          </template>
        </dl>
        <RouterLink
          v-if="props.quyetDinh.phuLucHopDong"
          :to="{ name: 'nhan-su.hop-dong.phu-luc.chi-tiet', params: { id: props.quyetDinh.phuLucHopDong.id } }"
          class="inline-flex items-center gap-2 text-sm text-accent hover:underline"
        >
          <FileText :size="14" aria-hidden="true" />
          {{ t('phuLuc.quyetDinh.phuLuc', { so: props.quyetDinh.phuLucHopDong.soPhuLuc }) }}
          <BadgeTrangThaiHopDong :trang-thai="props.quyetDinh.phuLucHopDong.trangThai" size="sm" />
        </RouterLink>
      </section>
      <TheThongTin :tieu-de="t('quyetDinh.chiTiet.thongTinKy')" :dong="thongTinKy" />
    </div>
  </div>
</template>
