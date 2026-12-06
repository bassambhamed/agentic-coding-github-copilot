import { DecimalPipe, KeyValuePipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { BankApi } from './api/bank-api';

@Component({
  selector: 'mb-root',
  imports: [RouterOutlet, RouterLink, RouterLinkActive, DecimalPipe, KeyValuePipe],
  templateUrl: './app.html',
})
export class App {
  protected readonly rates = signal<Record<string, number>>({});

  constructor() {
    // Les taux du bandeau sont informatifs : en cas d'erreur, le bandeau reste vide.
    inject(BankApi).rates().subscribe({ next: (snapshot) => this.rates.set(snapshot.rates) });
  }
}
