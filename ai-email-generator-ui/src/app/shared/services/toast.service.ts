import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

export type ToastType = 'success' | 'error' | 'info';

export interface Toast {
  message: string;
  type: ToastType;
}

@Injectable({
  providedIn: 'root',
})
export class ToastService {
  private readonly toastSubject = new BehaviorSubject<Toast | null>(null);

  toast$ = this.toastSubject.asObservable();

  success(message: string): void {
    this.show({ message, type: 'success' });
  }

  error(message: string): void {
    this.show({ message, type: 'error' });
  }

  info(message: string): void {
    this.show({ message, type: 'info' });
  }

  private show(toast: Toast): void {
    this.toastSubject.next(toast);

    setTimeout(() => {
      this.toastSubject.next(null);
    }, 3000);
  }
}