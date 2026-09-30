import { Component, inject } from '@angular/core';
import {
  FormBuilder,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';
import { Router } from '@angular/router';

import { AuthService } from '../../../core/auth/auth.service';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [ReactiveFormsModule],
  templateUrl: './register.html',
  styleUrl: './register.scss'
})
export class Register {
  private readonly formBuilder = inject(FormBuilder);
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);

  protected readonly registerForm =
    this.formBuilder.nonNullable.group({
      email: [
        '',
        [
          Validators.required,
          Validators.email
        ]
      ],

      displayName: [
        '',
        [
          Validators.required,
          Validators.minLength(2)
        ]
      ],

      password: [
        '',
        [
          Validators.required,
          Validators.minLength(8)
        ]
      ]
    });

  protected isSubmitting = false;
  protected errorMessage = '';

  protected submit(): void {
    if (this.registerForm.invalid) {
      this.registerForm.markAllAsTouched();
      return;
    }

    this.isSubmitting = true;
    this.errorMessage = '';

    this.authService
      .register(this.registerForm.getRawValue())
      .subscribe({
        next: () => {
          this.router.navigate(['/']);
        },

        error: error => {
          console.error('Registration failed:', error);

          this.errorMessage =
            'Unable to create the account. Please try again.';

          this.isSubmitting = false;
        }
      });
  }

  protected goToLogin(): void {
    this.router.navigate(['/login']);
  }
}