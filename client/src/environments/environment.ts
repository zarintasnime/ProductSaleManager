/**
 * Production settings. The development build swaps this file for
 * `environment.development.ts` (see `fileReplacements` in angular.json).
 */
export const environment = {
  production: true,
  apiBaseUrl: 'http://localhost:5113',
} as const;
