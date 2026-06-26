/// <reference types="jasmine" />

import { TestBed } from '@angular/core/testing';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { provideHttpClient } from '@angular/common/http';
import { EmailGeneratorService } from './email-generator.service';
import { environment } from '../../environments/environment';

describe('EmailGeneratorService', () => {
  let service: EmailGeneratorService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        EmailGeneratorService,
        provideHttpClient(),
        provideHttpClientTesting(),
      ],
    });

    service = TestBed.inject(EmailGeneratorService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should generate email', () => {
    const requestBody = {
      topic: 'Follow up after interview',
      tone: 'Professional',
      length: 'Medium',
    };

    service.generate(requestBody).subscribe((response) => {
      expect(response.content).toBe('Generated email content');
    });

    const request = httpMock.expectOne(`${environment.apiUrl}/EmailGenerator/generate`);

    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual(requestBody);

    request.flush({
      content: 'Generated email content',
    });
  });
});