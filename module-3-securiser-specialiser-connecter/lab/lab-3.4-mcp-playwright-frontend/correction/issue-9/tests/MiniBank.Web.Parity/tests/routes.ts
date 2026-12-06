import { TestInfo } from '@playwright/test';

/** L'ancien frontend route après « #! », le nouveau dans le chemin. */
export function route(testInfo: TestInfo, path: string): string {
  return testInfo.project.name === 'ancien' ? `/#!${path}` : path;
}

/** Un compte dont l'historique de virements est vide : sa devise n'est pas cotée par le service de change. */
export const COMPTE_SANS_VIREMENT = 'ACC-0049';
