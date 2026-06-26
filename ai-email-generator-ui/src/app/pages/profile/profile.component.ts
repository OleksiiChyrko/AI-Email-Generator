import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { UserProfile } from '../../models/user-profile';
import { ErrorMessageComponent } from '../../shared/components/error-message/error-message.component';
import { DashboardNavComponent } from '../../shared/components/dashboard-nav/dashboard-nav.component';

@Component({
  selector: 'app-profile',
  imports: [CommonModule, ErrorMessageComponent, DashboardNavComponent],
  templateUrl: './profile.component.html',
  styleUrl: './profile.component.scss',
})
export class ProfileComponent implements OnInit {
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);

  profile: UserProfile | null = null;
  errorMessage = '';
  isLoading = true;

  ngOnInit(): void {
    this.authService.getProfile().subscribe({
      next: (profile) => {
        this.profile = profile;
        this.isLoading = false;
      },
      error: () => {
        this.errorMessage = 'Failed to load profile.';
        this.isLoading = false;
      },
    });
  }

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }
}