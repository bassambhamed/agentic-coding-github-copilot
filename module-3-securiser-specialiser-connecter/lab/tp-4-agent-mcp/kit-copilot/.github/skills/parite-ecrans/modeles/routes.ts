import { TestInfo } from '@playwright/test';

/**
 * Une même route pour les deux frontends : l'ancien route après « #! », le nouveau dans le chemin.
 * Exemple : await page.goto(route(testInfo, '/accounts/ACC-0002'));
 */
export function route(testInfo: TestInfo, path: string): string {
  return testInfo.project.name === 'ancien' ? `/#!${path}` : path;
}

/** Vrai pour le projet de l'ancien frontend : sert à marquer un défaut de l'ancien, avec test.fail(). */
export function estAncien(testInfo: TestInfo): boolean {
  return testInfo.project.name === 'ancien';
}
