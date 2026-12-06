import { expect, test } from '@playwright/test';
import { COMPTE_SANS_VIREMENT, route } from './routes';

// Écran « Compte » : ce que l'ancien écran affiche, le nouveau doit l'afficher.

test('affiche le compte, son IBAN et son solde', async ({ page }, testInfo) => {
  await page.goto(route(testInfo, '/accounts/ACC-0002'));

  await expect(page.getByRole('heading', { name: /Compte ACC-0002/ })).toContainText('MB76 1000 0000 0002 66');
  await expect(page.getByText('Solde :')).toContainText('49,170.56 EUR');
});

test('le relevé se termine par le solde d\'ouverture', async ({ page }, testInfo) => {
  await page.goto(route(testInfo, '/accounts/ACC-0002'));

  const releve = page.getByRole('table').filter({ has: page.getByRole('columnheader', { name: 'Libellé' }) });
  const derniere = releve.getByRole('row').last();
  await expect(derniere).toContainText("Solde d'ouverture");
  await expect(derniere).toContainText('49,170.56 EUR');
});

test('les virements émis sont paginés par vingt', async ({ page }, testInfo) => {
  await page.goto(route(testInfo, '/accounts/ACC-0001'));

  const virements = page.getByRole('table').filter({ has: page.getByRole('columnheader', { name: 'Frais' }) });
  // Une ligne d'en-tête et vingt virements.
  await expect(virements.getByRole('row')).toHaveCount(21);
});

test('un compte sans virement émis a un tableau vide', async ({ page }, testInfo) => {
  await page.goto(route(testInfo, `/accounts/${COMPTE_SANS_VIREMENT}`));

  await expect(page.getByRole('heading', { name: new RegExp(`Compte ${COMPTE_SANS_VIREMENT}`) })).toBeVisible();
  const virements = page.getByRole('table').filter({ has: page.getByRole('columnheader', { name: 'Frais' }) });
  await expect(virements.getByRole('row')).toHaveCount(1);
});
