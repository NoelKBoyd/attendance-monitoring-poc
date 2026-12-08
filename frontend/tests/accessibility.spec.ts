import AxeBuilder from '@axe-core/playwright'
import { expect, test, type Page } from '@playwright/test'

// WCAG 2.2 Level AA and everything below it
const WCAG_TAGS = ['wcag2a', 'wcag2aa', 'wcag21a', 'wcag21aa', 'wcag22aa']

async function expectNoViolations(page: Page) {
  const results = await new AxeBuilder({ page }).withTags(WCAG_TAGS).analyze()
  expect(results.violations).toEqual([])
}

async function signIn(page: Page, universityId: string) {
  await page.goto('/login')
  await page.getByLabel('University ID').fill(universityId)
  await page.getByLabel('Password').fill('DemoPass1!')
  await page.getByRole('button', { name: 'Sign in' }).click()
}

// After each navigation, wait for something on the new page first, or axe checks the old one.

test('sign in page', async ({ page }) => {
  await page.goto('/login')
  await expectNoViolations(page)
})

test('student pages', async ({ page }) => {
  await signIn(page, 'S1000001')
  await expect(page.getByRole('heading', { level: 1, name: 'Register attendance' })).toBeVisible()
  await expectNoViolations(page)

  await page.getByRole('link', { name: 'View my attendance' }).click()
  await expect(page.getByRole('heading', { name: 'Sessions', exact: true })).toBeVisible()
  await expectNoViolations(page)
})

test('tutor pages', async ({ page }) => {
  await signIn(page, 'T2000001')
  await expect(page.getByRole('heading', { level: 1, name: 'My sessions' })).toBeVisible()
  await expectNoViolations(page)

  await page.getByRole('link', { name: /DEMO101 Lab/ }).click()
  await expect(page.getByRole('table')).toBeVisible()
  await expectNoViolations(page)

  // The visually hidden "for <name>" makes each row's link name unique
  await page.getByRole('link', { name: 'Change status for Ben Student' }).click()
  await expect(page.getByRole('group', { name: 'New status' })).toBeVisible()
  await expectNoViolations(page)

  await page.goBack()
  await page.getByRole('link', { name: 'History for Alice Student' }).click()
  await expect(page.getByRole('heading', { level: 1, name: 'Correction history' })).toBeVisible()
  await expectNoViolations(page)
})
