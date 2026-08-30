import { test as setup, expect } from '@playwright/test';

setup('authenticate as admin', async ({ page }) => {
  await page.route('**/api/auth/login', async (route) => {
    await route.fulfill({
      status: 200,
      contentType: 'application/json',
      body: JSON.stringify({
        userId: 'admin-1',
        email: 'instructor@tms.edu',
        displayName: 'Instructor Admin',
        roles: ['Instructor', 'Admin'],
        role: 'Instructor',
        accessToken:
          'eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJhZG1pbi0xIiwiZW1haWwiOiJpbnN0cnVjdG9yQHRtcy5lZHUiLCJyb2xlIjoiSW5zdHJ1Y3RvciIsIm5hbWUiOiJJbnN0cnVjdG9yIENvbW1hbmQgQ2VudGVyIn0.signature',
      }),
    });
  });

  await page.route('**/api/auth/me', async (route) => {
    await route.fulfill({
      status: 200,
      contentType: 'application/json',
      body: JSON.stringify({
        userId: 'admin-1',
        email: 'instructor@tms.edu',
        displayName: 'Instructor Admin',
        roles: ['Instructor', 'Admin'],
        role: 'Instructor',
      }),
    });
  });

  await page.goto('/login');
  // M10 & M12 baseline LoginRequest uses Email (with Username supported as fallback).
  await page
    .getByLabel(/email|username/i)
    .fill(
      process.env['TMS_ADMIN_EMAIL'] ??
        process.env['TMS_ADMIN_USER'] ??
        'instructor@tms.edu',
    );
  await page
    .getByLabel('Password', { exact: true })
    .fill(process.env['TMS_ADMIN_PASS'] ?? 'Password123!');
  await page.getByRole('button', { name: 'Sign In' }).click();

  // M9's InstructorDashboardComponent renders <h1>Instructor Command Center</h1>; the
  // regex matches that heading so we know post-login navigation resolved the protected route.
  await expect(
    page.getByRole('heading', { name: /command center/i }),
  ).toBeVisible();

  await page
    .context()
    .storageState({ path: 'playwright/.auth/admin.json' });
});
