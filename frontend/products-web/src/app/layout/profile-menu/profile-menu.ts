import { Component, ElementRef, HostListener, ViewChild, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../core/auth/auth.service';
import { ThemeService } from '../../core/services/theme.service';

@Component({
  selector: 'app-profile-menu',
  imports: [RouterLink],
  templateUrl: './profile-menu.html',
  styleUrl: './profile-menu.scss'
})
export class ProfileMenuComponent {
  readonly open = signal(false);
  @ViewChild('menuButton') menuButton?: ElementRef<HTMLButtonElement>;

  constructor(readonly auth: AuthService, readonly theme: ThemeService, private readonly elementRef: ElementRef<HTMLElement>) {}

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent): void {
    if (!this.elementRef.nativeElement.contains(event.target as Node)) {
      this.open.set(false);
    }
  }

  @HostListener('document:keydown.escape')
  onEscape(): void {
    if (this.open()) {
      this.open.set(false);
      this.menuButton?.nativeElement.focus();
    }
  }

  logout(): void {
    this.open.set(false);
    this.auth.logout();
  }
}
