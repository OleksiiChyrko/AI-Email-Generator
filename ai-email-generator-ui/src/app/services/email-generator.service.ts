import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { GenerateEmailRequest } from '../models/generate-email-request';
import { GenerateEmailResponse } from '../models/generate-email-response';
import { environment } from '../../environments/environment';
import { GeneratedEmail } from '../models/generated-email';

@Injectable({
  providedIn: 'root',
})
export class EmailGeneratorService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/EmailGenerator`;
  
  getHistory() {
    return this.http.get<GeneratedEmail[]>(
      `${this.apiUrl}/history`
    );
  }
  generate(request: GenerateEmailRequest): Observable<GenerateEmailResponse> {
    return this.http.post<GenerateEmailResponse>(`${this.apiUrl}/generate`, request);
  }
}