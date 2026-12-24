import { defineConfig, devices } from '@playwright/test'

/**
 * E2E Module 3 (T3F.1 – 07 §4, analyze/khai-quat-chuc-nang-dot-3f §5). Chạy: `npm run e2e`.
 * API riêng cổng 5189 (môi trường E2E, DB HotelHR_E2E, tự migrate + seed mẫu) và Vite cổng 5174 –
 * không dùng API dev 5188 / DB HotelHR_Dev. Các luồng đổi trạng thái HĐ mẫu dùng chung ⇒ chạy tuần tự.
 */
const API = 'http://localhost:5189'
const WEB = 'http://localhost:5174'

export default defineConfig({
  testDir: './e2e',
  testMatch: '**/*.e2e.ts', // tránh trùng *.spec.ts của Vitest
  fullyParallel: false,
  workers: 1,
  retries: 0,
  timeout: 60_000,
  expect: { timeout: 10_000 },
  reporter: [['list'], ['html', { open: 'never', outputFolder: 'playwright-report' }]],
  use: {
    baseURL: WEB,
    locale: 'vi-VN',
    timezoneId: 'Asia/Ho_Chi_Minh',
    trace: 'retain-on-failure',
    screenshot: 'only-on-failure',
  },
  projects: [{ name: 'chromium', use: { ...devices['Desktop Chrome'] } }],
  webServer: [
    {
      command:
        'dotnet run --project ../backend/src/HotelHR.Api --no-launch-profile --artifacts-path ../.artifacts-e2e --urls ' + API,
      url: `${API}/health`,
      env: { ASPNETCORE_ENVIRONMENT: 'E2E' },
      timeout: 240_000,
      reuseExistingServer: false,
      stdout: 'ignore',
      stderr: 'pipe',
    },
    {
      command: 'npx vite --port 5174 --strictPort --bypass-lock',
      url: WEB,
      env: { VITE_PORT: '5174', VITE_API_PROXY_TARGET: API },
      timeout: 120_000,
      reuseExistingServer: false,
    },
  ],
})
