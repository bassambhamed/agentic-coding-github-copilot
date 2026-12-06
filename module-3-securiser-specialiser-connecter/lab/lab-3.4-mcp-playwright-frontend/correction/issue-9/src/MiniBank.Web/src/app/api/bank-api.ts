import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

// Contrats de l'API servie par la gateway, inchangés : l'écran s'adapte à l'API, pas l'inverse.

export interface Account {
  id: string;
  customerId: string;
  iban: string;
  currency: string;
  balance: number;
  openedOn: string;
}

export interface StatementLine {
  bookedAt: string;
  label: string;
  amount: number;
  reference: string;
}

export interface Statement {
  accountId: string;
  balance: number;
  lines: StatementLine[];
  currency: string;
}

export interface FxQuote {
  from: string;
  to: string;
  rate: number;
  quotedAt: string;
  provider: string;
}

export interface Transfer {
  id: string;
  sourceAccountId: string;
  targetAccountId: string;
  amount: number;
  sourceCurrency: string;
  fee: number;
  creditedAmount: number;
  targetCurrency: string;
  reference: string;
  bookedAt: string;
  fxQuote: FxQuote | null;
}

export interface TransferHistoryPage {
  accountId: string;
  page: number;
  pageSize: number;
  hasMore: boolean;
  items: Transfer[];
}

export interface CreateTransferRequest {
  sourceAccountId: string;
  targetAccountId: string;
  amount: number;
  reference: string | null;
}

export interface RatesSnapshot {
  rates: Record<string, number>;
}

/** Réponse d'erreur de l'API (ProblemDetails, RFC 9457). */
export interface Problem {
  title?: string;
  status?: number;
}

export const HISTORY_PAGE_SIZE = 20;

@Injectable({ providedIn: 'root' })
export class BankApi {
  private readonly http = inject(HttpClient);

  account(id: string): Observable<Account> {
    return this.http.get<Account>(`/api/accounts/${encodeURIComponent(id)}`);
  }

  statement(id: string): Observable<Statement> {
    return this.http.get<Statement>(`/api/accounts/${encodeURIComponent(id)}/statement`);
  }

  transfers(accountId: string, page: number): Observable<TransferHistoryPage> {
    return this.http.get<TransferHistoryPage>('/api/transfers', {
      params: { accountId, page, pageSize: HISTORY_PAGE_SIZE },
    });
  }

  createTransfer(request: CreateTransferRequest): Observable<Transfer> {
    return this.http.post<Transfer>('/api/transfers', request);
  }

  rates(): Observable<RatesSnapshot> {
    return this.http.get<RatesSnapshot>('/api/fx/rates');
  }
}
