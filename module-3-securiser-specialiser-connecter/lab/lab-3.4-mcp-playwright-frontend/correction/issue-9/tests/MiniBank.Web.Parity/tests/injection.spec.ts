import { expect, test } from '@playwright/test';
import { route } from './routes';

// Critère de l'issue : les données saisies par l'utilisateur ne sont jamais interprétées comme du HTML.
// Une référence de virement contenant une balise doit s'afficher telle quelle, sans être exécutée.

const BALISE = '<img src="x" onerror="window.__injection = true">';

test('une référence saisie s\'affiche en texte, jamais comme du HTML', async ({ page, request }, testInfo) => {
  test.fail(testInfo.project.name === 'ancien', "L'ancien frontend ne tient pas ce critère : le test doit y échouer.");

  // Une référence unique par exécution : l'historique n'est remis à zéro qu'au redémarrage de l'application.
  const reference = `${BALISE} Loyer ${testInfo.project.name}-${Date.now()}`;
  const reponse = await request.post('/api/transfers', {
    data: { sourceAccountId: 'ACC-0007', targetAccountId: 'ACC-0008', amount: 12.5, reference },
  });
  expect(reponse.status()).toBe(201);

  await page.goto(route(testInfo, '/accounts/ACC-0007'));
  const virements = page.getByRole('table').filter({ has: page.getByRole('columnheader', { name: 'Frais' }) });
  await expect(virements.getByRole('row').nth(1)).toContainText('ACC-0008');

  await expect(virements.getByText(reference)).toBeVisible();
  expect(await page.evaluate(() => (window as unknown as { __injection?: boolean }).__injection)).toBeUndefined();
  await expect(virements.locator('img')).toHaveCount(0);
});
