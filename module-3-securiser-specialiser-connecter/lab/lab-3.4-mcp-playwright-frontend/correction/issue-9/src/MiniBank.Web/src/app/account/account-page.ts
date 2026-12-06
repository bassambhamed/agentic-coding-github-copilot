import { DatePipe, DecimalPipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, effect, inject, input, signal, untracked } from '@angular/core';
import { RouterLink } from '@angular/router';
import { forkJoin } from 'rxjs';
import { Account, BankApi, Statement, TransferHistoryPage } from '../api/bank-api';
import { splitReference } from '../api/reference';

type LoadState = 'loading' | 'ready' | 'error';

@Component({
  selector: 'mb-account-page',
  imports: [DatePipe, DecimalPipe, RouterLink],
  templateUrl: './account-page.html',
})
export class AccountPage {
  private readonly api = inject(BankApi);

  /** Identifiant lu dans l'URL (/accounts/:accountId). */
  readonly accountId = input.required<string>();

  protected readonly state = signal<LoadState>('loading');
  protected readonly account = signal<Account | null>(null);
  protected readonly statement = signal<Statement | null>(null);
  protected readonly notFound = signal(false);

  protected readonly historyState = signal<LoadState>('loading');
  protected readonly history = signal<TransferHistoryPage | null>(null);
  protected readonly page = signal(1);

  protected readonly splitReference = splitReference;

  constructor() {
    effect(() => {
      const id = this.accountId();
      untracked(() => this.load(id));
    });
  }

  protected load(id: string): void {
    this.state.set('loading');
    forkJoin({ account: this.api.account(id), statement: this.api.statement(id) }).subscribe({
      next: ({ account, statement }) => {
        this.account.set(account);
        this.statement.set(statement);
        this.state.set('ready');
      },
      error: (response: HttpErrorResponse) => {
        this.notFound.set(response.status === 404);
        this.state.set('error');
      },
    });
    this.loadTransfers(1);
  }

  protected loadTransfers(page: number): void {
    this.historyState.set('loading');
    this.api.transfers(this.accountId(), page).subscribe({
      next: (history) => {
        this.history.set(history);
        this.page.set(page);
        this.historyState.set('ready');
      },
      error: () => this.historyState.set('error'),
    });
  }
}
