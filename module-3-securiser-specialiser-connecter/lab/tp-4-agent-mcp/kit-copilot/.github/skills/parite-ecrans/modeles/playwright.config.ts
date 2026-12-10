import { defineConfig, devices } from '@playwright/test';

// Une seule suite, lancée sur les deux frontends : le projet « ancien » (AngularJS, servi par la gateway)
// et le projet « nouveau » (Angular). L'application (AppHost) doit tourner :
//   dotnet run --project src/MiniBank.AppHost
// Le nouveau frontend est démarré par Playwright s'il ne tourne pas déjà (ng serve, port 4200).
// Pour viser un autre déploiement du nouveau frontend : NOUVEAU_URL=<adresse> npx playwright test
const nouveauUrl = process.env['NOUVEAU_URL'];

export default defineConfig({
  testDir: './tests',
  fullyParallel: false,
  workers: 1,
  reporter: [['list'], ['html', { open: 'never' }]],
  use: {
    ...devices['Desktop Chrome'],
    locale: 'fr-FR',
    trace: 'retain-on-failure',
  },
  projects: [
    { name: 'ancien', use: { baseURL: 'http://localhost:5080' } },
    { name: 'nouveau', use: { baseURL: nouveauUrl ?? 'http://localhost:4200' } },
  ],
  webServer: nouveauUrl
    ? undefined
    : {
        command: 'npm start',
        cwd: '../../src/MiniBank.Web',
        url: 'http://localhost:4200',
        reuseExistingServer: true,
        timeout: 120_000,
      },
});
