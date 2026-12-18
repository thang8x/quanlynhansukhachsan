<script setup lang="ts">
import { computed, onBeforeUnmount, onMounted, ref, watch } from 'vue'
import { onBeforeRouteLeave, useRouter, type RouteLocationNormalized } from 'vue-router'
import { Pencil, Plus, ShieldCheck, Trash2 } from 'lucide-vue-next'
import { WinBadge, WinButton, WinDialog, WinEmptyState, WinInfoBar, WinSkeleton } from '@/components/ui'
import MaTranQuyen from '@/components/tai-khoan/MaTranQuyen.vue'
import VaiTroDrawer from '@/components/tai-khoan/VaiTroDrawer.vue'
import { useDanhSachVaiTro, useGhiVaiTro } from '@/composables/useVaiTro'
import type { VaiTroFieldsFragment } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { chuanHoaLoi } from '@/utils/loi'

/** Vai trò & ma trận phân quyền (F2C.2 – module-2/05 §3.8). Quyền `VAI_TRO.QUAN_LY`. */
const { danhSach, loading, error } = useDanhSachVaiTro()
const vaiTroId = ref<number | null>(null)
const vaiTro = computed(() => danhSach.value.find((v) => v.id === vaiTroId.value) ?? null)
const soThayDoi = ref(0)

watch(danhSach, (ds) => {
  const dau = ds[0]
  if (!vaiTro.value && dau) vaiTroId.value = dau.id
}, { immediate: true })

// ---- Chặn mất thay đổi chưa lưu: đổi vai trò, rời trang, đóng tab ----
const moCanhBao = ref(false)
let hanhDongCho: (() => void) | null = null
function canhBaoNeuCo(hanhDong: () => void): void {
  if (soThayDoi.value === 0) return hanhDong()
  hanhDongCho = hanhDong
  moCanhBao.value = true
}
function boThayDoi(): void {
  soThayDoi.value = 0
  moCanhBao.value = false
  const hd = hanhDongCho
  hanhDongCho = null
  hd?.()
}
function chonVaiTro(id: number): void {
  if (id !== vaiTroId.value) canhBaoNeuCo(() => (vaiTroId.value = id))
}

const router = useRouter()
onBeforeRouteLeave((to: RouteLocationNormalized) => {
  if (soThayDoi.value === 0) return true
  canhBaoNeuCo(() => void router.push(to.fullPath))
  return false
})
const chanDongTab = (e: BeforeUnloadEvent): void => {
  if (soThayDoi.value > 0) e.preventDefault()
}
onMounted(() => window.addEventListener('beforeunload', chanDongTab))
onBeforeUnmount(() => window.removeEventListener('beforeunload', chanDongTab))

// ---- Thêm / sửa / xóa vai trò ----
const moDrawer = ref(false)
const dangSua = ref<VaiTroFieldsFragment | null>(null)
function moForm(v: VaiTroFieldsFragment | null): void {
  dangSua.value = v
  moDrawer.value = true
}
function daLuu(v: VaiTroFieldsFragment): void {
  if (!dangSua.value) canhBaoNeuCo(() => (vaiTroId.value = v.id))
}

const { dangLuu, xoaAsync } = useGhiVaiTro()
const thongBao = useThongBaoStore()
const moXoa = ref(false)
async function xoa(): Promise<void> {
  const v = vaiTro.value
  if (!v) return
  try {
    await xoaAsync(v.id)
    thongBao.thanhCong('Đã xóa vai trò', v.tenHienThi)
    soThayDoi.value = 0
    vaiTroId.value = danhSach.value.find((x) => x.id !== v.id)?.id ?? null
  } catch (e) {
    thongBao.loi('Không xóa được vai trò', chuanHoaLoi(e).message)
  } finally {
    moXoa.value = false
  }
}
</script>

<template>
  <div class="grid gap-4 lg:grid-cols-[280px_1fr]">
    <nav class="win-layer h-fit p-2" aria-label="Danh sách vai trò">
      <div class="flex items-center justify-between px-2 pb-2 pt-1">
        <h2 class="text-sm font-semibold">Vai trò</h2>
        <WinButton variant="subtle" size="sm" :icon="Plus" @click="moForm(null)">Thêm</WinButton>
      </div>
      <WinSkeleton v-if="loading && !danhSach.length" :lines="6" />
      <WinInfoBar v-else-if="error" severity="error" :message="chuanHoaLoi(error).message" />
      <ul v-else class="flex flex-col gap-0.5">
        <li v-for="v in danhSach" :key="v.id">
          <button
            type="button"
            class="relative flex w-full items-center justify-between gap-2 rounded-md px-3 py-2 text-left text-sm transition-colors duration-150 hover:bg-subtle-hover"
            :class="{ 'bg-subtle-hover font-semibold': v.id === vaiTroId }"
            :aria-current="v.id === vaiTroId ? 'true' : undefined"
            @click="chonVaiTro(v.id)"
          >
            <span v-if="v.id === vaiTroId" class="absolute left-0 top-1/2 h-4 w-[3px] -translate-y-1/2 rounded-full bg-accent" aria-hidden="true" />
            <span class="flex min-w-0 items-center gap-1.5">
              <ShieldCheck v-if="v.laHeThong" :size="14" :stroke-width="1.75" class="shrink-0 text-fg-muted" aria-label="Vai trò hệ thống" />
              <span class="truncate">{{ v.tenHienThi }}</span>
            </span>
            <span class="text-xs text-fg-muted" :title="`${v.soTaiKhoan} tài khoản`">{{ v.soTaiKhoan }}</span>
          </button>
        </li>
      </ul>
    </nav>

    <WinEmptyState v-if="!vaiTro && !loading" title="Chưa chọn vai trò" class="win-layer" />
    <section v-else-if="vaiTro" class="flex min-w-0 flex-col gap-3" :aria-label="`Phân quyền ${vaiTro.tenHienThi}`">
      <header class="win-layer flex flex-wrap items-start justify-between gap-3 p-4">
        <div class="min-w-0">
          <h2 class="flex items-center gap-2 text-lg font-semibold">
            {{ vaiTro.tenHienThi }}
            <WinBadge v-if="vaiTro.laHeThong" variant="neutral" size="sm">Hệ thống</WinBadge>
          </h2>
          <p class="text-sm text-fg-muted">
            <code>{{ vaiTro.ma }}</code> · {{ vaiTro.soTaiKhoan }} tài khoản<template v-if="vaiTro.moTa"> · {{ vaiTro.moTa }}</template>
          </p>
        </div>
        <span class="flex gap-2">
          <WinButton :icon="Pencil" @click="moForm(vaiTro)">Sửa</WinButton>
          <WinButton
            v-if="!vaiTro.laHeThong"
            :icon="Trash2"
            :disabled="vaiTro.soTaiKhoan > 0"
            :title="vaiTro.soTaiKhoan > 0 ? 'Gỡ vai trò khỏi các tài khoản trước khi xóa' : undefined"
            @click="moXoa = true"
          >
            Xóa
          </WinButton>
        </span>
      </header>
      <MaTranQuyen :key="vaiTro.id" v-model:so-thay-doi="soThayDoi" :vai-tro-id="vaiTro.id" :ten-vai-tro="vaiTro.tenHienThi" />
    </section>
  </div>

  <VaiTroDrawer v-model:open="moDrawer" :vai-tro="dangSua" @da-luu="daLuu" />
  <WinDialog
    v-model:open="moCanhBao"
    title="Bỏ các thay đổi chưa lưu?"
    :message="`Bạn đã đổi ${soThayDoi} quyền nhưng chưa lưu. Nếu tiếp tục, các thay đổi này sẽ bị mất.`"
    confirm-text="Bỏ thay đổi"
    cancel-text="Ở lại"
    tone="danger"
    @confirm="boThayDoi"
  />
  <WinDialog
    v-model:open="moXoa"
    title="Xóa vai trò?"
    :message="`“${vaiTro?.tenHienThi}” và toàn bộ phân quyền của vai trò sẽ bị xóa. Thao tác không hoàn tác được.`"
    confirm-text="Xóa"
    tone="danger"
    :loading="dangLuu"
    @confirm="xoa"
  />
</template>
