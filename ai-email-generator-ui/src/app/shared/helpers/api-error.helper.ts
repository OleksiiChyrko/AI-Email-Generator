export function getApiErrorMessage(error: unknown, fallbackMessage: string): string {
  const apiError = error as {
    error?: {
      message?: string;
      errors?: string[];
    };
  };

  if (apiError.error?.errors?.length) {
    return apiError.error.errors[0];
  }

  return apiError.error?.message ?? fallbackMessage;
}