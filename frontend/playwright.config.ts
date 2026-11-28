import { defineConfig, devices } from '@playwright/test';

const isRunningInContinuousIntegration = Boolean(process.env['CI']);
const frontendBaseUrl = 'http://localhost:4200';

export default defineConfig({
  testDir: './e2e',
  fullyParallel: true,
  forbidOnly: isRunningInContinuousIntegration,
  retries: isRunningInContinuousIntegration ? 2 : 0,
  reporter: isRunningInContinuousIntegration ? [['github'], ['html', { open: 'never' }]] : 'list',
  use: {
    baseURL: frontendBaseUrl,
    trace: 'retain-on-failure',
  },
  projects: [{ name: 'chromium', use: { ...devices['Desktop Chrome'] } }],
  webServer: {
    command: 'npm start',
    url: frontendBaseUrl,
    reuseExistingServer: !isRunningInContinuousIntegration,
    timeout: 120_000,
  },
});
