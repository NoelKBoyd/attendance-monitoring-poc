import { defineConfig, devices } from '@playwright/test'

// Accessibility checks run against the dev server (npm run dev) and the API, both already running.
export default defineConfig({
  testDir: './tests',
  use: { baseURL: 'http://localhost:5173' },
  projects: [
    { name: 'phone', use: { ...devices['Pixel 7'] } },        // students use phones (wireframe decision)
    { name: 'desktop', use: { ...devices['Desktop Chrome'] } }, // tutors use desktops
  ],
})
