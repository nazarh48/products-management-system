import { Component, EventEmitter, Output, computed, inject } from '@angular/core';
import { NavigationEnd, Router } from '@angular/router';
import { filter, map, startWith } from 'rxjs';
import { toSignal } from '@angular/core/rxjs-interop';
import { ThemeService } from '../../core/services/theme.service';
import { ProfileMenuComponent } from '../profile-menu/profile-menu';

@Component({
  selector: 'app-header',
  imports: [ProfileMenuComponent],
  templateUrl: './header.html',
  styleUrl: './header.scss'
})
export class HeaderComponent {
  private readonly router = inject(Router);
  readonly theme = inject(ThemeService);
  @Output() openMenu = new EventEmitter<void>();

  private readonly routeUrl = toSignal(
    this.router.events.pipe(
      filter((event): event is NavigationEnd => event instanceof NavigationEnd),
      map(event => event.urlAfterRedirects),
      startWith(this.router.url)
    ),
    { initialValue: this.router.url }
  );

  readonly title = computed(() => {
    const url = this.routeUrl();
    if (url.includes('/products/new')) return 'Add Product';
    if (url.includes('/edit')) return 'Edit Product';
    if (url.includes('/products/')) return 'Product Details';
    if (url.includes('/products')) return 'Products';
    if (url.includes('/inventory')) return 'Inventory';
    if (url.includes('/profile')) return 'Profile';
    if (url.includes('/settings')) return 'Settings';
    return 'Dashboard';
  });
}
