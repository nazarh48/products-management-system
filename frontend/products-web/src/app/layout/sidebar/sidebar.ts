import { Component, EventEmitter, Input, Output } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';

interface NavItem {
  label: string;
  route: string;
  icon: string;
}

@Component({
  selector: 'app-sidebar',
  imports: [RouterLink, RouterLinkActive],
  templateUrl: './sidebar.html',
  styleUrl: './sidebar.scss'
})
export class SidebarComponent {
  @Input() collapsed = false;
  @Input() drawerOpen = false;
  @Output() toggleCollapsed = new EventEmitter<void>();
  @Output() closeDrawer = new EventEmitter<void>();

  readonly navItems: NavItem[] = [
    { label: 'Dashboard', route: '/dashboard', icon: 'D' },
    { label: 'Products', route: '/products', icon: 'P' },
    { label: 'Add Product', route: '/products/new', icon: '+' },
    { label: 'Inventory', route: '/inventory', icon: 'I' },
    { label: 'Profile', route: '/profile', icon: 'U' },
    { label: 'Settings', route: '/settings', icon: 'S' }
  ];
}
