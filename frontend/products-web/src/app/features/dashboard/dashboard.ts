import { DecimalPipe } from '@angular/common';
import { Component, OnInit, computed, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { BaseChartDirective } from 'ng2-charts';
import { ChartConfiguration } from 'chart.js';
import { DashboardSummary } from '../../core/models/product.models';
import { DashboardService } from '../../core/services/dashboard.service';
import { ThemeService } from '../../core/services/theme.service';

@Component({
  selector: 'app-dashboard',
  imports: [RouterLink, BaseChartDirective, DecimalPipe],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.scss'
})
export class DashboardComponent implements OnInit {
  readonly loading = signal(true);
  readonly error = signal<string | null>(null);
  readonly summary = signal<DashboardSummary | null>(null);

  readonly colourChart = computed<ChartConfiguration<'doughnut'>['data']>(() => {
    const values = this.summary()?.productsByColour ?? [];
    return {
      labels: values.map(item => item.label),
      datasets: [{ data: values.map(item => item.count), backgroundColor: ['#6d4aff', '#111827', '#f8fafc', '#3b82f6', '#22c55e', '#ef4444', '#64748b', '#eab308'] }]
    };
  });

  readonly categoryChart = computed<ChartConfiguration<'bar'>['data']>(() => {
    const values = this.summary()?.productsByCategory ?? [];
    return {
      labels: values.map(item => item.label),
      datasets: [{ data: values.map(item => item.count), backgroundColor: '#6d4aff', borderRadius: 6 }]
    };
  });

  readonly chartOptions = computed<ChartConfiguration['options']>(() => ({
    responsive: true,
    maintainAspectRatio: false,
    plugins: { legend: { labels: { color: this.theme.mode() === 'dark' ? '#e5e7eb' : '#111827' } } },
    scales: {
      x: { ticks: { color: this.theme.mode() === 'dark' ? '#cbd5e1' : '#475569' }, grid: { color: 'rgba(148, 163, 184, 0.16)' } },
      y: { ticks: { color: this.theme.mode() === 'dark' ? '#cbd5e1' : '#475569' }, grid: { color: 'rgba(148, 163, 184, 0.16)' } }
    }
  }));

  constructor(private readonly dashboard: DashboardService, readonly theme: ThemeService) {}

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.error.set(null);
    this.dashboard.getSummary().subscribe({
      next: summary => {
        this.summary.set(summary);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Dashboard data could not be loaded.');
        this.loading.set(false);
      }
    });
  }
}
