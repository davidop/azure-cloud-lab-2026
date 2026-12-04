import { defineConfig } from '@playwright/test';
import { dirname, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const root = resolve(dirname(fileURLToPath(import.meta.url)), '..');
const allowed = ['workspaces/david-gsd', 'workspaces/jorge-speckit', 'demos/david-gsd', 'demos/jorge-speckit'];
const workspace = process.env.TASKFORGE_WORKSPACE || 'workspaces/david-gsd';
if (!allowed.includes(workspace)) throw new Error('TASKFORGE_WORKSPACE no permitido: ' + workspace);

const managedUrl = process.env.TASKFORGE_MANAGED_URL;
const managed = {'workspaces/david-gsd':'http://127.0.0.1:5174','workspaces/jorge-speckit':'http://127.0.0.1:5175'};
if (managedUrl && managed[workspace] !== managedUrl) throw new Error('Managed endpoint not allowed');
const baseURL = managedUrl || 'http://127.0.0.1:5173';

export default defineConfig({
  testDir: '.',
  testMatch: 'acceptance.spec.js',
  timeout: 20000,
  fullyParallel: false,
  workers: 1,
  reporter: process.env.CI ? [['github'], ['html', { open: 'never' }]] : 'list',
  use: {
    baseURL,
    headless: true,
    browserName: 'chromium',
    trace: 'retain-on-failure',
    screenshot: 'only-on-failure',
  },
  webServer: managedUrl ? undefined : {
    command: 'npm run dev -- --strictPort',
    cwd: resolve(root, workspace),
    url: 'http://127.0.0.1:5173',
    reuseExistingServer: !process.env.CI,
    timeout: 45000,
  },
});
