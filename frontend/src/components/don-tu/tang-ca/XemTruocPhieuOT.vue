<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { ChevronDown } from 'lucide-vue-next'
import { WinInfoBar, WinSpinner } from '@/components/ui'
import BangPhanDoanOT from './BangPhanDoanOT.vue'
import ThanhTranOT from './ThanhTranOT.vue'
import type { XemTruocPhieuOtFieldsFragment } from '@/graphql/generated/graphql'
import { dinhDangNgay } from '@/utils/dinhDang'
import { thongDiepTheoMa } from '@/utils/loi'
import { laCanhBaoOT } from '@/utils/phieuOT'

/**
 * Xem trước phiếu OT (module-4/05 §3.4): mỗi NV một khối thu gọn được – phân đoạn, thanh trần ngày / tháng / năm,
 * cấp duyệt, cảnh báo W7001 / W7003. NV có lỗi tô viền đỏ và mở sẵn. `aria-live` để đọc kết quả mới.
 */
const props = defineProps<{
  xemTruoc: readonly XemTruocPhieuOtFieldsFragment[]
  dangTinh: boolean
  duDuLieu: boolean
  tenNhanVien: Readonly<Record<number, string>>
  ngayOT: string
}>()
const { t } = useI18n()
const thuGon = ref<Set<number>>(new Set())
const soLoi = computed(() => props.xemTruoc.filter((x) => x.loi.length).length)
const ten = (id: number) => props.tenNhanVien[id] ?? `#${id}`
const dongMo = (id: number) => {
  const s = new Set(thuGon.value)
  if (s.has(id)) s.delete(id)
  else s.add(id)
  thuGon.value = s
}
const loi = (x: XemTruocPhieuOtFieldsFragment) => x.loi.map((l) => thongDiepTheoMa(l.ma, l.message, l.chiTiet).noiDung)
const canhBao = (x: XemTruocPhieuOtFieldsFragment) => x.canhBao.filter(laCanhBaoOT).map((ma) => t(`thongBao.${ma}`))
const coDemNgayThuong = computed(() => props.xemTruoc.some((x) => x.phanDoan.some((d) => d.laDem && d.loaiNgay === 'NGAY_THUONG')))
</script>

<template>
  <section class="rounded-lg border border-stroke bg-subtle/40 p-4" aria-live="polite" :aria-busy="props.dangTinh">
    <header class="mb-3 flex items-center gap-2">
      <h2 class="text-sm font-semibold text-fg">{{ t('tangCa.xemTruoc.tieuDe') }}</h2>
      <WinSpinner v-if="props.dangTinh && props.duDuLieu" size="sm" />
      <span v-if="props.dangTinh && props.duDuLieu" class="text-xs text-fg-muted">{{ t('tangCa.xemTruoc.dangTinh') }}</span>
    </header>

    <p v-if="!props.duDuLieu" class="text-sm text-fg-muted">{{ t('tangCa.xemTruoc.chuaDu') }}</p>
    <div v-else class="flex flex-col gap-3">
      <WinInfoBar v-if="soLoi" severity="error" :message="t('tangCa.xemTruoc.coLoi', { n: soLoi })" />
      <article
        v-for="x in props.xemTruoc" :key="x.nhanVienId" class="rounded-lg border bg-card"
        :class="x.loi.length ? 'border-danger-fg/60' : 'border-stroke'"
      >
        <button
          type="button" class="flex w-full items-center gap-3 px-4 py-2.5 text-left focus-visible:outline-2 focus-visible:outline-accent"
          :aria-expanded="!thuGon.has(x.nhanVienId)"
          :aria-label="thuGon.has(x.nhanVienId) ? t('tangCa.xemTruoc.moRong', { nv: ten(x.nhanVienId) }) : t('tangCa.xemTruoc.thuGon', { nv: ten(x.nhanVienId) })"
          @click="dongMo(x.nhanVienId)"
        >
          <ChevronDown
            :size="16" :stroke-width="1.75" class="shrink-0 text-fg-muted transition-transform motion-reduce:transition-none"
            :class="thuGon.has(x.nhanVienId) ? '-rotate-90' : ''" aria-hidden="true"
          />
          <span class="font-semibold text-fg">{{ ten(x.nhanVienId) }}</span>
          <span class="ml-auto text-xs" :class="x.loi.length ? 'text-danger-fg' : x.canDuyetCap2 ? 'text-warning-fg' : 'text-fg-muted'">
            {{ x.loi.length ? loi(x)[0] : x.canDuyetCap2 ? t('tangCa.xemTruoc.cap2') : t('tangCa.xemTruoc.cap1') }}
          </span>
        </button>
        <div v-if="!thuGon.has(x.nhanVienId)" class="flex flex-col gap-3 border-t border-stroke px-4 py-3">
          <WinInfoBar v-for="(l, i) in loi(x).slice(1)" :key="`l${i}`" severity="error" :message="l" />
          <BangPhanDoanOT :doan="x.phanDoan" />
          <div class="flex flex-wrap gap-x-6 gap-y-2">
            <ThanhTranOT
              v-for="g in x.tran.gioNgay" :key="g.ngay" :nhan="t('tangCa.xemTruoc.tranNgay', { ngay: dinhDangNgay(g.ngay).slice(0, 5) })"
              :gio="g.gio" :tran="g.tran"
            />
            <ThanhTranOT :nhan="`${t('tangCa.xemTruoc.tranThang')} ${props.ngayOT.slice(5, 7)}`" :gio="x.tran.gioThang" :tran="x.tran.tranThang" />
            <ThanhTranOT :nhan="`${t('tangCa.xemTruoc.tranNam')} ${props.ngayOT.slice(0, 4)}`" :gio="x.tran.gioNam" :tran="x.tran.tranNam" />
          </div>
          <WinInfoBar v-for="(c, i) in canhBao(x)" :key="`c${i}`" severity="warning" :message="c" />
        </div>
      </article>
      <p v-if="coDemNgayThuong" class="text-xs text-fg-muted">{{ t('tangCa.xemTruoc.ghiChuDem') }}</p>
    </div>
  </section>
</template>
