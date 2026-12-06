import { DecimalPipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, input, OnInit, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { BankApi, Problem, Transfer } from '../api/bank-api';

@Component({
  selector: 'mb-transfer-page',
  imports: [ReactiveFormsModule, DecimalPipe],
  templateUrl: './transfer-page.html',
})
export class TransferPage implements OnInit {
  private readonly api = inject(BankApi);

  /** Compte à débiter prérempli par le lien « Nouveau virement depuis ce compte » (?from=). */
  readonly from = input<string>();

  protected readonly form = new FormGroup({
    sourceAccountId: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
    targetAccountId: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
    amount: new FormControl<number | null>(null, [Validators.required, Validators.min(0.01)]),
    reference: new FormControl('', { nonNullable: true }),
  });

  protected readonly sending = signal(false);
  protected readonly result = signal<Transfer | null>(null);
  protected readonly error = signal<string | null>(null);

  ngOnInit(): void {
    const from = this.from();
    if (from) {
      this.form.controls.sourceAccountId.setValue(from);
    }
  }

  protected submit(): void {
    if (this.form.invalid || this.sending()) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();
    this.sending.set(true);
    this.result.set(null);
    this.error.set(null);

    this.api
      .createTransfer({
        sourceAccountId: value.sourceAccountId.trim(),
        targetAccountId: value.targetAccountId.trim(),
        amount: value.amount ?? 0,
        reference: value.reference.trim() || null,
      })
      .subscribe({
        next: (created) => {
          this.result.set(created);
          this.sending.set(false);
        },
        error: (response: HttpErrorResponse) => {
          const problem = (response.error ?? {}) as Problem;
          this.error.set(problem.title ?? 'Le virement a échoué');
          this.sending.set(false);
        },
      });
  }
}
