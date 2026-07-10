import { Component } from '@angular/core';
import { ThemeMode, ThemeService } from '../../core/services/theme.service';

@Component({
  selector: 'app-settings',
  templateUrl: './settings.html',
  styleUrl: './settings.scss'
})
export class SettingsComponent {
  constructor(readonly theme: ThemeService) {}

  setTheme(mode: ThemeMode): void {
    this.theme.setMode(mode);
  }
}
