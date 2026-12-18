<script setup lang="ts">
import { computed, onBeforeUnmount, onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'
import { KeyRound, LogOut } from 'lucide-vue-next'
import { WinDialog } from '@/components/ui'
import { useXacThucStore } from '@/stores/useXacThucStore'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { THONG_DIEP } from '@/utils/thongDiep'

/** Avatar chữ cái đầu → flyout Acrylic: thông tin tài khoản · Đổi mật khẩu · Đăng xuất (xác nhận). */
const xacThuc = useXacThucStore()
const thongBao = useThongBaoStore()
const router = useRouter()

const mo = ref(false)
const xacNhanDangXuat = ref(false)
const dangDangXuat = ref(false)
const goc = ref<HTMLElement | null>(null)

const nguoiDung = computed(() => xacThuc.nguoiDung)
const chuCaiDau = computed(() => {
  const tu = (nguoiDung.value?.hoTen ?? '').trim().split(/\s+/).filter(Boolean)
  const dau = tu.length > 1 ? `${tu[0]?.[0] ?? ''}${tu[tu.length - 1]?.[0] ?? ''}` : (tu[0]?.slice(0, 2) ?? '?')
  return dau.toUpperCase()
})
const tenNgan = computed(() => nguoiDung.value?.hoTen.trim().split(/\s+/).slice(-2).join(' ') ?? '')

function dongKhiBamNgoai(e: MouseEvent): void {
  if (mo.value && goc.value && e.target instanceof Node && !goc.value.contains(e.target)) mo.value = false
}
function dongKhiEsc(e: KeyboardEvent): void {
  if (e.key === 'Escape') mo.value = false
}
onMounted(() => {
  document.addEventListener('mousedown', dongKhiBamNgoai)
  document.addEventListener('keydown', dongKhiEsc)
})
onBeforeUnmount(() => {
  document.removeEventListener('mousedown', dongKhiBamNgoai)
  document.removeEventListener('keydown', dongKhiEsc)
})

function doiMatKhau(): void {
  mo.value = false
  void router.push({ name: 'doi-mat-khau' })
}

async function dangXuat(): Promise<void> {
  dangDangXuat.value = true
  try {
    await xacThuc.dangXuat()
    thongBao.thongTin(THONG_DIEP.daDangXuat)
  } finally {
    dangDangXuat.value = false
    xacNhanDangXuat.value = false
  }
}
</script>

<template>
  <div ref="goc" class="relative">
    <button
      type="button"
      class="flex h-8 items-center gap-2 rounded-md px-1.5 transition-colors duration-150 hover:bg-subtle-hover"
      :aria-expanded="mo"
      aria-haspopup="dialog"
      aria-label="Tài khoản"
      @click="mo = !mo"
    >
      <span class="grid size-7 place-items-center rounded-full bg-accent text-xs font-semibold text-fg-on-accent dark:text-black">
        {{ chuCaiDau }}
      </span>
      <span class="hidden max-w-40 truncate text-sm md:inline">{{ tenNgan }}</span>
    </button>

    <div
      v-if="mo && nguoiDung"
      role="dialog"
      aria-label="Thông tin tài khoản"
      class="win-acrylic absolute right-0 top-full z-50 mt-1 w-72 rounded-lg border border-stroke p-2 shadow-flyout"
    >
      <div class="flex items-center gap-3 px-2 py-2">
        <span class="grid size-10 shrink-0 place-items-center rounded-full bg-accent text-sm font-semibold text-fg-on-accent dark:text-black">
          {{ chuCaiDau }}
        </span>
        <div class="min-w-0">
          <p class="truncate font-semibold">{{ nguoiDung.hoTen }}</p>
          <p class="truncate text-xs text-fg-muted">{{ nguoiDung.tenDangNhap }}</p>
        </div>
      </div>
      <dl class="mx-2 mb-2 grid grid-cols-[auto_1fr] gap-x-3 gap-y-1 border-t border-stroke pt-2 text-xs">
        <dt class="text-fg-muted">Vai trò</dt>
        <dd class="truncate">{{ nguoiDung.vaiTroHienThi.join(', ') || '—' }}</dd>
        <template v-if="nguoiDung.tenBoPhan">
          <dt class="text-fg-muted">Bộ phận</dt>
          <dd class="truncate">{{ nguoiDung.tenBoPhan }}</dd>
        </template>
      </dl>
      <div class="flex flex-col border-t border-stroke pt-1">
        <button type="button" class="flex h-9 items-center gap-3 rounded-md px-2 text-sm hover:bg-subtle-hover" @click="doiMatKhau">
          <KeyRound :size="16" :stroke-width="1.75" aria-hidden="true" /> Đổi mật khẩu
        </button>
        <button
          type="button"
          class="flex h-9 items-center gap-3 rounded-md px-2 text-sm hover:bg-subtle-hover"
          @click="((mo = false), (xacNhanDangXuat = true))"
        >
          <LogOut :size="16" :stroke-width="1.75" aria-hidden="true" /> Đăng xuất
        </button>
      </div>
    </div>

    <WinDialog
      v-model:open="xacNhanDangXuat"
      title="Đăng xuất?"
      message="Bạn sẽ cần đăng nhập lại để tiếp tục làm việc."
      confirm-text="Đăng xuất"
      :loading="dangDangXuat"
      @confirm="dangXuat"
    />
  </div>
</template>
