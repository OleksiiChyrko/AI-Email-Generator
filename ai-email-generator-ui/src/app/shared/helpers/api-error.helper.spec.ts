/// <reference types="jasmine" />

import { getApiErrorMessage } from './api-error.helper';

describe('getApiErrorMessage', () => {
  it('should return first error from errors array', () => {
    const error = {
      error: {
        message: 'Registration failed.',
        errors: ['Password must be at least 6 characters.'],
      },
    };

    const result = getApiErrorMessage(error, 'Fallback error.');

    expect(result).toBe('Password must be at least 6 characters.');
  });

  it('should return message when errors array is empty', () => {
    const error = {
      error: {
        message: 'Invalid email or password.',
        errors: [],
      },
    };

    const result = getApiErrorMessage(error, 'Fallback error.');

    expect(result).toBe('Invalid email or password.');
  });

  it('should return fallback message when api error is missing', () => {
    const result = getApiErrorMessage({}, 'Fallback error.');

    expect(result).toBe('Fallback error.');
  });
});