import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { catchError, throwError } from 'rxjs';

import { ApiErrorResponse, AppError } from '../models/api-error.model';

/**
 * Turns every HTTP failure into a single `AppError` shape, so components and
 * the store never have to reason about `HttpErrorResponse` themselves.
 */
export const apiErrorInterceptor: HttpInterceptorFn = (request, next) =>
  next(request).pipe(catchError((error: HttpErrorResponse) => throwError(() => toAppError(error))));

function toAppError(error: HttpErrorResponse): AppError {
  if (error.status === 0) {
    return {
      status: 0,
      message: 'Cannot reach the API. Start the server and try again.',
      fieldErrors: {},
    };
  }

  const body = error.error as ApiErrorResponse | string | null;

  if (body && typeof body === 'object' && typeof body.message === 'string') {
    return {
      status: error.status,
      message: firstFieldMessage(body) ?? body.message,
      fieldErrors: body.errors ?? {},
    };
  }

  return {
    status: error.status,
    message: typeof body === 'string' && body.length > 0 ? body : defaultMessage(error.status),
    fieldErrors: {},
  };
}

function firstFieldMessage(body: ApiErrorResponse): string | null {
  const groups = Object.values(body.errors ?? {});
  const messages = groups.flat().filter((message) => message.length > 0);

  return messages.length > 0 ? messages[0] : null;
}

function defaultMessage(status: number): string {
  switch (status) {
    case 400:
      return 'The request was rejected. Check the highlighted fields.';
    case 404:
      return 'That item no longer exists.';
    case 409:
      return 'Someone else changed this item. Reload and try again.';
    default:
      return 'The server ran into a problem. Try again in a moment.';
  }
}
