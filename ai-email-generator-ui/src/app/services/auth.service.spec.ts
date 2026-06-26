/// <reference types="jasmine" />

import { TestBed } from '@angular/core/testing';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { provideHttpClient } from '@angular/common/http';

import { AuthService } from './auth.service';

describe('AuthService', () => {
  let service: AuthService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    localStorage.clear();

    TestBed.configureTestingModule({
      providers: [
        AuthService,
        provideHttpClient(),
        provideHttpClientTesting(),
      ],
    });

    service = TestBed.inject(AuthService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
    localStorage.clear();
  });

  it('should login and save session to localStorage', () => {
    service.login({ email: 'test@test.com', password: '123456' }).subscribe((response) => {
      expect(response.token).toBe('jwt-token');
      expect(response.email).toBe('test@test.com');
    });

    const request = httpMock.expectOne('http://localhost:5030/api/Auth/login');

    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual({
      email: 'test@test.com',
      password: '123456',
    });

    request.flush({
      token: 'jwt-token',
      email: 'test@test.com',
    });

    expect(localStorage.getItem('ai_email_generator_token')).toBe('jwt-token');
    expect(localStorage.getItem('ai_email_generator_email')).toBe('test@test.com');
  });

  it('should register and save session to localStorage', () => {
    service.register({ email: 'new@test.com', password: '123456z' }).subscribe((response) => {
      expect(response.token).toBe('new-token');
      expect(response.email).toBe('new@test.com');
    });

    const request = httpMock.expectOne('http://localhost:5030/api/Auth/register');

    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual({
      email: 'new@test.com',
      password: '123456z',
    });

    request.flush({
      token: 'new-token',
      email: 'new@test.com',
    });

    expect(localStorage.getItem('ai_email_generator_token')).toBe('new-token');
    expect(localStorage.getItem('ai_email_generator_email')).toBe('new@test.com');
  });

  it('should clear session on logout', () => {
    localStorage.setItem('ai_email_generator_token', 'token');
    localStorage.setItem('ai_email_generator_email', 'test@test.com');

    service.logout();

    expect(localStorage.getItem('ai_email_generator_token')).toBeNull();
    expect(localStorage.getItem('ai_email_generator_email')).toBeNull();
  });

  it('should return authentication state from token', () => {
    expect(service.isAuthenticated()).toBeFalse();

    localStorage.setItem('ai_email_generator_token', 'token');

    expect(service.isAuthenticated()).toBeTrue();
  });
});