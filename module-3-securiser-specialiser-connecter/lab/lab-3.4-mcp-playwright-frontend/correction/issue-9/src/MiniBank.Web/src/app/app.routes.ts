import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: 'accounts/:accountId',
    title: 'Compte — MiniBank',
    loadComponent: () => import('./account/account-page').then((m) => m.AccountPage),
  },
  {
    path: 'transfer',
    title: 'Nouveau virement — MiniBank',
    loadComponent: () => import('./transfer/transfer-page').then((m) => m.TransferPage),
  },
  { path: '**', redirectTo: 'transfer' },
];
