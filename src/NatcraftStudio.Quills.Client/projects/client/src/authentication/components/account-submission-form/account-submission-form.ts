import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInput } from '@angular/material/input';
import { AccountApiClient, AccountRequirementResponse } from '../../../apis/system/accounts';
import { AccountForm } from '../../forms/account.form';
import { Observable, tap } from 'rxjs';
import { FormsModule, ReactiveFormsModule } from "@angular/forms";
import { SnackbarService } from '@nat/ui';
import { HttpErrorResponse } from '@angular/common/http';

@Component({
  selector: 'nat-account-submission-form',
  imports: [
    CommonModule,
    MatInput,
    MatFormFieldModule,
    MatButtonModule,
    FormsModule,
    ReactiveFormsModule
],
  templateUrl: './account-submission-form.html',
  styleUrl: './account-submission-form.scss',
})
export class AccountSubmissionForm implements OnInit {
  readonly snackbar = inject(SnackbarService);
  readonly client = inject(AccountApiClient);
  form: AccountForm | undefined;
  data: Observable<AccountRequirementResponse> | undefined;

  ngOnInit(): void {
    this.data = this.client.getAccountRequirementEndpoint()
      .pipe(
        tap((requirements: AccountRequirementResponse) => this.form = new AccountForm(requirements))
      )
  }

  submit() {
    if (this.form)  {
      var request = this.form.toRequest;
      this.client.createAccountEndpoint(request)
        .subscribe({
          next: () => {
            this.snackbar.notify("Account saved successfully");
            window.location.reload()
          },
          error: (response: HttpErrorResponse) => {
            this.snackbar.notify(`Error: ${response.error.detail}`)
          }
      })
    }
  }
}
