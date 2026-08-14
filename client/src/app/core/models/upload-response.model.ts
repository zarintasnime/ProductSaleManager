/** Returned by `POST /api/products/{id}/image`. */
export interface UploadResponse {
  fileName: string;
  url: string;
}
