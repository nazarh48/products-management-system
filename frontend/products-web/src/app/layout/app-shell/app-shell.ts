import { Component, HostListener, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { HeaderComponent } from '../header/header';
import { SidebarComponent } from '../sidebar/sidebar';

@Component({
  selector: 'app-shell',
  imports: [RouterOutlet, HeaderComponent, SidebarComponent],
  templateUrl: './app-shell.html',
  styleUrl: './app-shell.scss'
})
export class AppShellComponent {
  readonly collapsed = signal(false);
  readonly drawerOpen = signal(false);

  @HostListener('window:resize')
  onResize(): void {
    if (window.innerWidth > 900) {
      this.drawerOpen.set(false);
    }
  }
}
