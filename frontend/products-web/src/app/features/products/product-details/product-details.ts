import { DatePipe, DecimalPipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { ConfirmDialogComponent } from '../../../shared/components/confirm-dialog/confirm-dialog';
import { Product } from '../../../core/models/product.models';
import { NotificationService } from '../../../core/services/notification.service';
import { ProductService } from '../../../core/services/product.service';

@Component({
  selector: 'app-product-details',
  imports: [RouterLink, DecimalPipe, DatePipe, ConfirmDialogComponent],
  templateUrl: './product-details.html',
  styleUrl: './product-details.scss'
})
export class ProductDetailsComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly products = inject(ProductService);
  private readonly notifications = inject(NotificationService);
  readonly product = signal<Product | null>(null);
  readonly loading = signal(true);
  readonly notFound = signal(false);
  readonly confirmOpen = signal(false);
  readonly deleting = signal(false);
  private readonly id = this.route.snapshot.paramMap.get('id') ?? '';

  ngOnInit(): void {
    this.products.getProduct(this.id).subscribe({
      next: product => {
        this.product.set(product);
        this.loading.set(false);
      },
      error: () => {
        this.notFound.set(true);
        this.loading.set(false);
      }
    });
  }

  deleteProduct(): void {
    const product = this.product();
    if (!product) {
      return;
    }

    this.deleting.set(true);
    this.products.deleteProduct(product.id).subscribe({
      next: () => {
        this.notifications.show(`${product.name} deleted.`, 'success');
        void this.router.navigate(['/products']);
      },
      error: () => {
        this.deleting.set(false);
        this.notifications.show('Product could not be deleted.', 'error');
      }
    });
  }
}
