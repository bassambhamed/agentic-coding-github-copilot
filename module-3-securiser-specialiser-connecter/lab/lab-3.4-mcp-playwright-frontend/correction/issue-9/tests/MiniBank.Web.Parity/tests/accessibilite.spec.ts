import AxeBuilder from '@axe-core/playwright';
import { expect, test } from '@playwright/test';
import { COMPTE_SANS_VIREMENT, route } from './routes';

// Aucun bloquant d'accessibilité sur le nouveau frontend (WCAG 2.2 AA, règles automatisables).
// L'ancien n'est pas audité : il est remplacé.

const NIVEAUX = ['wcag2a', 'wcag2aa', 'wcag21a', 'wcag21aa', 'wcag22aa'];

test.beforeEach(({}, testInfo) => {
  test.skip(testInfo.project.name === 'ancien', 'Audit du nouveau frontend seulement');
});

for (const [nom, chemin] of [
  ['compte', '/accounts/ACC-0001'],
  ['compte sans virement', `/accounts/${COMPTE_SANS_VIREMENT}`],
  ['nouveau virement', '/transfer'],
] as const) {
  test(`écran ${nom} : aucune violation WCAG 2.2 AA détectée`, async ({ page }, testInfo) => {
    await page.goto(route(testInfo, chemin));
    await expect(page.getByRole('heading', { level: 1 })).toBeVisible();
    await expect(page.getByRole('status')).toHaveCount(0);

    const resultat = await new AxeBuilder({ page }).withTags(NIVEAUX).analyze();
    expect(resultat.violations.map((v) => `${v.id} : ${v.help}`)).toEqual([]);
  });
}

test('le formulaire de virement se remplit et s\'envoie au clavier', async ({ page }, testInfo) => {
  await page.goto(route(testInfo, '/transfer'));

  await page.getByLabel('Compte à débiter').focus();
  await page.keyboard.type('ACC-0009');
  await page.keyboard.press('Tab');
  await page.keyboard.type('ACC-0010');
  await page.keyboard.press('Tab');
  await page.keyboard.type('15');
  await page.keyboard.press('Tab');
  await page.keyboard.press('Tab');
  await expect(page.getByRole('button', { name: 'Envoyer le virement' })).toBeFocused();
  await page.keyboard.press('Enter');

  await expect(page.getByRole('status')).toContainText('Virement exécuté');
});
