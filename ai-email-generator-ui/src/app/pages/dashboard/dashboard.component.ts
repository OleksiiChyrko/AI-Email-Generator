import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';

import { EmailGeneratorService } from '../../services/email-generator.service';
import { AuthService } from '../../services/auth.service';

import { getApiErrorMessage } from '../../shared/helpers/api-error.helper';
import { ErrorMessageComponent } from '../../shared/components/error-message/error-message.component';
import { DashboardNavComponent } from '../../shared/components/dashboard-nav/dashboard-nav.component';
import { LoadingSpinnerComponent } from '../../shared/components/loading-spinner/loading-spinner.component';
import { ToastService } from '../../shared/services/toast.service';

import { GeneratedEmail } from '../../models/generated-email';

@Component({
  selector: 'app-dashboard',
  imports: [
    CommonModule,
    FormsModule,
    ErrorMessageComponent,
    DashboardNavComponent,
    LoadingSpinnerComponent,
  ],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss',
})
export class DashboardComponent implements OnInit {
  private readonly emailGeneratorService = inject(EmailGeneratorService);
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);
  private readonly toastService = inject(ToastService);

  topic = '';
  tone = 'Professional';
  length = 'Medium';

  result = '';
  errorMessage = '';
  isLoading = false;

  tones = ['Professional', 'Friendly', 'Persuasive', 'Casual'];
  lengths = ['Short', 'Medium', 'Long'];

  history: GeneratedEmail[] = [];
  selectedHistoryId: number | null = null;

  ngOnInit(): void {
    this.loadHistory();
  }

  logout(): void {
    this.authService.logout();
    this.toastService.info('You have been logged out.');
    this.router.navigate(['/login']);
  }

  loadHistory(selectLatest = false): void {
    this.emailGeneratorService.getHistory().subscribe({
      next: (history) => {
        this.history = history;

        if (selectLatest && history.length > 0) {
          this.selectedHistoryId = history[0].id;
        }

        if (!selectLatest && this.selectedHistoryId === null && history.length > 0) {
          this.selectedHistoryId = history[0].id;
        }
      },
      error: () => {
        this.history = [];
        this.selectedHistoryId = null;
      },
    });
  }

  generate(): void {
    this.errorMessage = '';
    this.result = '';
    this.selectedHistoryId = null;

    if (!this.topic.trim()) {
      this.errorMessage = 'Please enter an email topic.';
      return;
    }

    this.isLoading = true;

    this.emailGeneratorService
      .generate({
        topic: this.topic,
        tone: this.tone,
        length: this.length,
      })
      .subscribe({
        next: (response) => {
          this.result = response.content;
          this.isLoading = false;

          this.toastService.success('Email generated successfully.');
          this.loadHistory(true);
        },
        error: (error) => {
          this.errorMessage = getApiErrorMessage(
            error,
            'Failed to generate email. Please try again.'
          );

          this.isLoading = false;
        },
      });
  }

  openHistoryItem(email: GeneratedEmail): void {
    this.selectedHistoryId = email.id;

    this.result = email.content;
    this.topic = email.topic;
    this.tone = email.tone;
    this.length = email.length;

    this.toastService.info('History item opened.');
  }

  copyResult(): void {
    if (!this.result) {
      return;
    }

    navigator.clipboard.writeText(this.result);
    this.toastService.success('Email copied to clipboard.');
  }
}