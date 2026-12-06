import { expect, test } from '@playwright/test';
import { route } from './routes';

// Écran « Nouveau virement ». Les champs sont trouvés par leur texte d'aide, présent sur les deux écrans ;
// le formulaire est envoyé par la touche Entrée, comme le ferait un utilisateur au clavier.

test('un virement accepté affiche le montant débité et les frais', async ({ page }, testInfo) => {
  await page.goto(route(testInfo, '/transfer'));

  await page.getByPlaceholder('Compte à débiter').fill('ACC-0005');
  await page.getByPlaceholder('Compte à créditer').fill('ACC-0006');
  await page.getByPlaceholder('Montant').fill('42.50');
  await page.getByPlaceholder('Montant').press('Enter');

  await expect(page.getByText('Débité : 42.50 EUR + frais')).toBeVisible();
  await expect(page.getByText('Crédité : 42.50 EUR')).toBeVisible();
  await expect(page.getByText(/^Virement VIR-/)).toBeVisible();
});

test('un virement refusé affiche la raison donnée par l\'API', async ({ page }, testInfo) => {
  await page.goto(route(testInfo, '/transfer'));

  await page.getByPlaceholder('Compte à débiter').fill('ACC-0005');
  await page.getByPlaceholder('Compte à créditer').fill('ACC-9999');
  await page.getByPlaceholder('Montant').fill('10');
  await page.getByPlaceholder('Montant').press('Enter');

  await expect(page.getByText('Compte cible introuvable')).toBeVisible();
});
