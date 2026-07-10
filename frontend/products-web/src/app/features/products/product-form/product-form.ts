import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { CanLeaveWithUnsavedChanges } from '../../../core/guards/unsaved-changes-guard';
import { ProblemDetails } from '../../../core/models/problem-details';
import { Product, ProductCommand } from '../../../core/models/product.models';
import { NotificationService } from '../../../core/services/notification.service';
import { ProductService } from '../../../core/services/product.service';

@Component({
  selector: 'app-product-form',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './product-form.html',
  styleUrl: './product-form.scss'
})
export class ProductFormComponent implements OnInit, CanLeaveWithUnsavedChanges {
  private readonly fb = inject(FormBuilder);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly products = inject(ProductService);
  private readonly notifications = inject(NotificationService);
  readonly id = this.route.snapshot.paramMap.get('id');
  readonly isEdit = !!this.id;
  readonly loading = signal(this.isEdit);
  readonly saving = signal(false);
  readonly notFound = signal(false);
  readonly apiError = signal<string | null>(null);
  readonly title = computed(() => this.isEdit ? 'Edit Product' : 'Add Product');
  private saved = false;

  readonly form = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(150)]],
    sku: ['', [Validators.required, Validators.maxLength(50)]],
    colour: ['', [Validators.required, Validators.maxLength(50)]],
    category: ['', [Validators.required, Validators.maxLength(100)]],
    description: [''],
    price: [0, [Validators.required, Validators.min(0.01)]],
    stockQuantity: [0, [Validators.required, Validators.min(0)]],
    isActive: [true]
  });

  ngOnInit(): void {
    if (!this.id) {
      return;
    }

    this.products.getProduct(this.id).subscribe({
      next: product => {
        this.patch(product);
        this.form.markAsPristine();
        this.loading.set(false);
      },
      error: (error: HttpErrorResponse) => {
        this.notFound.set(error.status === 404);
        this.apiError.set(error.status === 404 ? null : 'Product could not be loaded.');
        this.loading.set(false);
      }
    });
  }

  submit(): void {
    this.form.markAllAsTouched();
    this.apiError.set(null);
    if (this.form.invalid) {
      return;
    }

    this.saving.set(true);
    const request = this.command();
    const save = this.id ? this.products.updateProduct(this.id, request) : this.products.createProduct(request);
    save.subscribe({
      next: product => {
        this.saved = true;
        this.notifications.show(this.id ? 'Product updated.' : 'Product created.', 'success');
        void this.router.navigate(['/products', product.id]);
      },
      error: (error: HttpErrorResponse) => {
        this.mapApiErrors(error.error as ProblemDetails);
        this.saving.set(false);
      }
    });
  }

  hasUnsavedChanges(): boolean {
    return !this.saved && this.form.dirty;
  }

  private command(): ProductCommand {
    const value = this.form.getRawValue();
    return {
      ...value,
      description: value.description?.trim() ? value.description.trim() : null
    };
  }

  private patch(product: Product): void {
    this.form.patchValue({
      name: product.name,
      sku: product.sku,
      colour: product.colour,
      category: product.category,
      description: product.description ?? '',
      price: product.price,
      stockQuantity: product.stockQuantity,
      isActive: product.isActive
    });
  }

  private mapApiErrors(problem: ProblemDetails): void {
    if (problem?.errors) {
      Object.entries(problem.errors).forEach(([key, messages]) => {
        const controlName = key.charAt(0).toLowerCase() + key.slice(1);
        const control = this.form.get(controlName);
        control?.setErrors({ api: messages.join(' ') });
      });
    }

    this.apiError.set(problem?.detail ?? problem?.title ?? 'Product could not be saved.');
  }
}
