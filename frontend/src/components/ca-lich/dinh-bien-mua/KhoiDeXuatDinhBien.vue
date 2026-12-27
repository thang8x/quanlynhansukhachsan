<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { Calculator } from 'lucide-vue-next'
import { WinButton, WinCard, WinCheckbox, WinComboBox, WinInfoBar, WinSkeleton } from '@/components/ui'
import ChipCa from '@/components/ca-lich/ChipCa.vue'
import { useDeXuatDinhBien, useGhiDinhBienMua } from '@/composables/useDinhBienMua'
import { useQuyen } from '@/composables/useQuyen'
import type { LoaiNgay } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { LuaChon } from '@/types/ui'
import { dinhDangSo } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Định biên đề xuất (API-DB-08/09, BR-DX-01..04): tính theo yêu cầu cho bộ phận × mùa × năm; ô chênh với hiện hành được
 * chọn sẵn. Áp dụng chỉ HR toàn KS (Q-M5-43) – BE ghi đúng các ô gửi lên và nhật ký.
 */
const props = defineProps<{ boPhanId: number | null; muaKinhDoanhId: number | null }>()
const LOAI: readonly LoaiNgay[] = ['NGAY_THUONG', 'CUOI_TUAN', 'NGAY_LE']
const { t } = useI18n()
const thongBao = useThongBaoStore()
const { phamVi } = useQuyen()
const apDungDuoc = computed(() => phamVi('CA.QUAN_LY') === 'TOAN_KHACH_SAN')
const namNay = new Date().getFullYear()
const nam = ref(namNay)
const luaChonNam = computed<LuaChon<number>[]>(() => [namNay - 1, namNay, namNay + 1].map((n) => ({ value: n, label: String(n) })))
const bat = ref(false)
watch(() => [props.boPhanId, props.muaKinhDoanhId, nam.value], () => { bat.value = false })
const { deXuat, loading, error } = useDeXuatDinhBien(() => props.boPhanId, () => props.muaKinhDoanhId, nam, bat)
const ghi = useGhiDinhBienMua()

const khoa = (caId: number, loai: LoaiNgay) => `${caId}-${loai}`
const oTheoKhoa = computed(() => new Map((deXuat.value?.o ?? []).map((o) => [khoa(o.caId, o.loaiNgay), o])))
const chon = ref<Record<string, boolean>>({})
watch(deXuat, (d) => {
  chon.value = Object.fromEntries((d?.o ?? []).map((o) => [khoa(o.caId, o.loaiNgay), o.soNgay > 0 && o.deXuat !== (o.hienHanh ?? 0)]))
})
const soChon = computed(() => Object.values(chon.value).filter(Boolean).length)
const loi = computed(() => (bat.value && error.value ? chuanHoaLoi(error.value).message : ''))

async function apDung(): Promise<void> {
  const d = deXuat.value
  if (!d || props.boPhanId === null) return
  const dong = d.o.filter((o) => chon.value[khoa(o.caId, o.loaiNgay)]).map((o) => ({ caId: o.caId, loaiNgay: o.loaiNgay, soNguoi: o.deXuat }))
  try {
    await ghi.apDungDeXuatAsync(props.boPhanId, props.muaKinhDoanhId, dong)
    thongBao.thanhCong(t('thongBao.N8060'))
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  }
}
const chenh = (de: number, hien: number | null | undefined) => de - (hien ?? 0)
</script>

<template>
  <WinCard :title="t('dinhBienMua.dinhBien.deXuat.tieuDe')" :subtitle="t('dinhBienMua.dinhBien.deXuat.moTa', { nam })">
    <div class="flex flex-col gap-4">
      <div class="flex flex-wrap items-end gap-3">
        <WinComboBox v-model="nam" :options="luaChonNam" :label="t('dinhBienMua.dinhBien.deXuat.nam')" class="w-40" />
        <WinButton :icon="Calculator" :loading="loading" :disabled="boPhanId === null" @click="bat = true">
          {{ t('dinhBienMua.dinhBien.deXuat.tinh') }}
        </WinButton>
      </div>
      <WinInfoBar v-if="loi" severity="warning" :message="loi" />
      <WinSkeleton v-else-if="bat && loading && !deXuat" :lines="4" />
      <template v-else-if="bat && deXuat">
        <WinInfoBar v-for="w in deXuat.canhBao" :key="w" severity="warning" :message="t(`thongBao.${w}` as never)" />
        <div class="overflow-x-auto rounded-lg border border-stroke">
          <table class="w-full text-sm">
            <caption class="sr-only">{{ t('dinhBienMua.dinhBien.deXuat.tieuDe') }}</caption>
            <thead>
              <tr class="border-b border-stroke bg-subtle text-left text-xs font-semibold text-fg-muted">
                <th scope="col" class="px-4 py-2">{{ t('caLich.dinhBien.ca') }}</th>
                <th v-for="l in LOAI" :key="l" scope="col" class="px-4 py-2 text-right">{{ t(`caLich.dinhBien.loaiNgay.${l}`) }}</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="c in deXuat.ca" :key="c.id" class="border-b border-stroke last:border-b-0">
                <th scope="row" class="px-4 py-2 text-left font-normal">
                  <span class="inline-flex items-center gap-2"><ChipCa :ma="c.ma" :mau="c.mauHienThi" />{{ c.ten }}</span>
                </th>
                <td v-for="l in LOAI" :key="l" class="px-4 py-2 text-right align-top">
                  <template v-if="oTheoKhoa.get(khoa(c.id, l))">
                    <div class="flex items-center justify-end gap-2">
                      <span class="text-xs tabular-nums text-fg-muted" :title="t('dinhBienMua.dinhBien.deXuat.hienHanh')">
                        {{ oTheoKhoa.get(khoa(c.id, l))!.hienHanh ?? '—' }} →
                      </span>
                      <span class="text-base font-semibold tabular-nums text-fg" :title="t('dinhBienMua.dinhBien.deXuat.deXuat')">
                        {{ oTheoKhoa.get(khoa(c.id, l))!.deXuat }}
                      </span>
                      <WinCheckbox
                        v-if="apDungDuoc" v-model="chon[khoa(c.id, l)]"
                        :aria-label="`${t('dinhBienMua.dinhBien.deXuat.chonO')} ${c.ma} – ${t(`caLich.dinhBien.loaiNgay.${l}`)}`"
                      />
                    </div>
                    <div class="text-xs tabular-nums text-fg-subtle">
                      {{ t('dinhBienMua.dinhBien.deXuat.soNgay', { n: oTheoKhoa.get(khoa(c.id, l))!.soNgay }) }}
                      <span v-if="chenh(oTheoKhoa.get(khoa(c.id, l))!.deXuat, oTheoKhoa.get(khoa(c.id, l))!.hienHanh) !== 0">
                        · {{ chenh(oTheoKhoa.get(khoa(c.id, l))!.deXuat, oTheoKhoa.get(khoa(c.id, l))!.hienHanh) > 0 ? '+' : '' }}{{
                          chenh(oTheoKhoa.get(khoa(c.id, l))!.deXuat, oTheoKhoa.get(khoa(c.id, l))!.hienHanh) }}
                      </span>
                    </div>
                  </template>
                </td>
              </tr>
            </tbody>
          </table>
        </div>
        <section class="rounded-lg border border-stroke px-4 py-3" :aria-label="t('dinhBienMua.dinhBien.deXuat.khaNang.tieuDe')">
          <h3 class="text-sm font-semibold text-fg">{{ t('dinhBienMua.dinhBien.deXuat.khaNang.tieuDe') }}</h3>
          <p class="text-xs text-fg-muted">{{ t('dinhBienMua.dinhBien.deXuat.khaNang.moTa', { n: deXuat.khaNang.soNhanVien }) }}</p>
          <dl class="mt-2 grid grid-cols-3 gap-3 text-sm">
            <div><dt class="text-xs text-fg-muted">{{ t('dinhBienMua.dinhBien.deXuat.khaNang.can') }}</dt>
              <dd class="text-lg font-semibold tabular-nums">{{ dinhDangSo(deXuat.khaNang.canMoiTuan) }}</dd></div>
            <div><dt class="text-xs text-fg-muted">{{ t('dinhBienMua.dinhBien.deXuat.khaNang.co') }}</dt>
              <dd class="text-lg font-semibold tabular-nums">{{ dinhDangSo(deXuat.khaNang.coMoiTuan) }}</dd></div>
            <div><dt class="text-xs text-fg-muted">{{ t('dinhBienMua.dinhBien.deXuat.khaNang.thieu') }}</dt>
              <dd class="text-lg font-semibold tabular-nums" :class="deXuat.khaNang.thieuMoiTuan > 0 ? 'text-warning-fg' : 'text-success-fg'">
                {{ dinhDangSo(deXuat.khaNang.thieuMoiTuan) }}
                <span class="text-xs font-normal text-fg-muted">({{ dinhDangSo(deXuat.khaNang.tyLeThieu) }} %)</span>
              </dd></div>
          </dl>
          <p class="mt-1 text-xs text-fg-subtle">{{ t('dinhBienMua.dinhBien.deXuat.khaNang.donVi') }}</p>
        </section>
        <div class="flex items-center justify-end gap-3">
          <p v-if="!apDungDuoc" class="text-sm text-fg-muted">{{ t('dinhBienMua.dinhBien.deXuat.chiHR') }}</p>
          <WinButton v-else variant="accent" :disabled="!soChon" :loading="ghi.dangLuu.value" @click="apDung">
            {{ t('dinhBienMua.dinhBien.deXuat.apDung', { n: soChon }) }}
          </WinButton>
        </div>
      </template>
    </div>
  </WinCard>
</template>
