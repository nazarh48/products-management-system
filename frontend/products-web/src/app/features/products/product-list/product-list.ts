import { DatePipe, DecimalPipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { debounceTime, distinctUntilChanged } from 'rxjs';
import { ConfirmDialogComponent } from '../../../shared/components/confirm-dialog/confirm-dialog';
import { PagedResult, Product, ProductQuery } from '../../../core/models/product.models';
import { ProductService } from '../../../core/services/product.service';
import { NotificationService } from '../../../core/services/notification.service';

@Component({
  selector: 'app-product-list',
  imports: [ReactiveFormsModule, RouterLink, DecimalPipe, DatePipe, ConfirmDialogComponent],
  templateUrl: './product-list.html',
  styleUrl: './product-list.scss'
})
export class ProductListComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly products = inject(ProductService);
  private readonly notifications = inject(NotificationService);
  readonly loading = signal(true);
  readonly error = signal<string | null>(null);
  readonly result = signal<PagedResult<Product> | null>(null);
  readonly productToDelete = signal<Product | null>(null);
  readonly deleting = signal(false);
  readonly filterForm = this.fb.group({
    search: [''],
    colour: [''],
    category: [''],
    isActive: [''],
    sortBy: ['createdAtUtc'],
    sortDirection: ['desc']
  });

  readonly colours = signal<string[]>([]);
  readonly categories = signal<string[]>([]);
  private pageNumber = 1;
  private readonly pageSize = 10;

  ngOnInit(): void {
    this.loadFilters();
    this.load();
    this.filterForm.valueChanges.pipe(debounceTime(250), distinctUntilChanged()).subscribe(() => {
      this.pageNumber = 1;
      this.load();
    });
  }

  load(): void {
    this.loading.set(true);
    this.error.set(null);
    this.products.getProducts(this.query()).subscribe({
      next: result => {
        this.result.set(result);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Products could not be loaded.');
        this.loading.set(false);
      }
    });
  }

  clearFilters(): void {
    this.pageNumber = 1;
    this.filterForm.reset({ search: '', colour: '', category: '', isActive: '', sortBy: 'createdAtUtc', sortDirection: 'desc' });
  }

  nextPage(): void {
    const result = this.result();
    if (result && this.pageNumber < result.totalPages) {
      this.pageNumber += 1;
      this.load();
    }
  }

  previousPage(): void {
    if (this.pageNumber > 1) {
      this.pageNumber -= 1;
      this.load();
    }
  }

  confirmDelete(product: Product): void {
    this.productToDelete.set(product);
  }

  deleteProduct(): void {
    const product = this.productToDelete();
    if (!product) {
      return;
    }

    this.deleting.set(true);
    this.products.deleteProduct(product.id).subscribe({
      next: () => {
        this.productToDelete.set(null);
        this.deleting.set(false);
        this.notifications.show(`${product.name} deleted.`, 'success');
        this.load();
      },
      error: () => {
        this.deleting.set(false);
        this.notifications.show('Product could not be deleted.', 'error');
      }
    });
  }

  colourStyle(colour: string): string {
    const map: Record<string, string> = {
      purple: '#6d4aff',
      black: '#111827',
      white: '#f8fafc',
      blue: '#3b82f6',
      green: '#22c55e',
      red: '#ef4444',
      grey: '#64748b',
      gray: '#64748b',
      yellow: '#eab308'
    };

    return map[colour.toLowerCase()] ?? '#6d4aff';
  }

  private query(): ProductQuery {
    const value = this.filterForm.getRawValue();
    return {
      search: value.search ?? '',
      colour: value.colour ?? '',
      category: value.category ?? '',
      isActive: value.isActive === '' ? null : value.isActive === 'true',
      sortBy: value.sortBy ?? 'createdAtUtc',
      sortDirection: value.sortDirection ?? 'desc',
      pageNumber: this.pageNumber,
      pageSize: this.pageSize
    };
  }

  private loadFilters(): void {
    this.products.getProducts({ pageNumber: 1, pageSize: 100, sortBy: 'name', sortDirection: 'asc' }).subscribe(result => {
      this.colours.set([...new Set(result.items.map(product => product.colour))].sort());
      this.categories.set([...new Set(result.items.map(product => product.category))].sort());
    });
  }
}
