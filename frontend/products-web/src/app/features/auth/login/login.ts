import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../../core/auth/auth.service';
import { ProblemDetails } from '../../../core/models/problem-details';
import { ThemeService } from '../../../core/services/theme.service';

@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule],
  templateUrl: './login.html',
  styleUrl: './login.scss'
})
export class LoginComponent {
  private readonly fb = inject(FormBuilder);
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  readonly theme = inject(ThemeService);
  readonly loading = signal(false);
  readonly showPassword = signal(false);
  readonly error = signal<string | null>(null);
  readonly form = this.fb.nonNullable.group({
    email: ['admin@products.local', [Validators.required, Validators.email]],
    password: ['Admin123!', [Validators.required]],
    remember: [true]
  });

  submit(): void {
    this.form.markAllAsTouched();
    this.error.set(null);

    if (this.form.invalid) {
      return;
    }

    const value = this.form.getRawValue();
    this.loading.set(true);
    this.auth.login({ email: value.email, password: value.password }, value.remember).subscribe({
      next: () => void this.router.navigateByUrl(this.auth.redirectUrl || '/dashboard'),
      error: (error: HttpErrorResponse) => {
        const problem = error.error as ProblemDetails;
        this.error.set(problem?.detail ?? 'Invalid credentials.');
        this.loading.set(false);
      }
    });
  }
}
