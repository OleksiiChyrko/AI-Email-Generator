/// <reference types="jasmine" />

import { TestBed } from '@angular/core/testing';
import {
  HttpClient,
  provideHttpClient,
  withInterceptors,
} from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting,
} from '@angular/common/http/testing';

import { authInterceptor } from './auth.interceptor';

describe('authInterceptor', () => {
  let http: HttpClient;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    localStorage.clear();

    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(
          withInterceptors([authInterceptor])
        ),
        provideHttpClientTesting(),
      ],
    });

    http = TestBed.inject(HttpClient);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
    localStorage.clear();
  });

  it('should add Authorization header when token exists', () => {
    localStorage.setItem(
      'ai_email_generator_token',
      'jwt-token'
    );

    http.get('/test').subscribe();

    const request = httpMock.expectOne('/test');

    expect(
      request.request.headers.get('Authorization')
    ).toBe('Bearer jwt-token');

    request.flush({});
  });

  it('should not add Authorization header when token is missing', () => {
    http.get('/test').subscribe();

    const request = httpMock.expectOne('/test');

    expect(
      request.request.headers.has('Authorization')
    ).toBeFalse();

    request.flush({});
  });
});