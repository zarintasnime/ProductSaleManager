/** The error envelope every failing API endpoint returns. */
export interface ApiErrorResponse {
  status: number;
  title: string;
  message: string;
  errors?: Record<string, string[]>;
  traceId?: string;
}

/** Normalised error the UI can display without inspecting HTTP internals. */
export interface AppError {
  status: number;
  message: string;
  /** Field name -> validation messages, when the API returned any. */
  fieldErrors: Record<string, string[]>;
}
