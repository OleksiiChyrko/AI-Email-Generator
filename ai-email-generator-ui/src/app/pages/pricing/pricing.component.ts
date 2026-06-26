import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { RouterLink } from '@angular/router';
import { DashboardNavComponent } from '../../shared/components/dashboard-nav/dashboard-nav.component';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-pricing',
  imports: [CommonModule, RouterLink, DashboardNavComponent],
  templateUrl: './pricing.component.html',
  styleUrl: './pricing.component.scss',
})
export class PricingComponent {
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);

logout(): void {
  this.authService.logout();
  this.router.navigate(['/login']);
}
  showUpgradeMessage = false;
  
  upgrade(): void {
    this.showUpgradeMessage = true;
  }
}