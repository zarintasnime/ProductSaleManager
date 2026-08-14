import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';
import { Product, ProductPayload } from '../models/product.model';
import { ProductStats } from '../models/product-stats.model';
import { UploadResponse } from '../models/upload-response.model';

/**
 * Thin transport layer: one method per endpoint, no state and no side effects.
 * State lives in `ProductStore`, which is the only consumer of this class.
 */
@Injectable({ providedIn: 'root' })
export class ProductApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/api/products`;

  getAll(search?: string, onSale?: boolean): Observable<Product[]> {
    let params = new HttpParams();

    if (search && search.trim().length > 0) {
      params = params.set('search', search.trim());
    }

    if (onSale !== undefined) {
      params = params.set('onSale', onSale);
    }

    return this.http.get<Product[]>(this.baseUrl, { params });
  }

  getById(id: number): Observable<Product> {
    return this.http.get<Product>(`${this.baseUrl}/${id}`);
  }

  getStats(): Observable<ProductStats> {
    return this.http.get<ProductStats>(`${this.baseUrl}/stats`);
  }

  create(payload: ProductPayload): Observable<Product> {
    return this.http.post<Product>(this.baseUrl, payload);
  }

  update(id: number, payload: ProductPayload): Observable<Product> {
    return this.http.put<Product>(`${this.baseUrl}/${id}`, payload);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }

  uploadImage(id: number, file: File): Observable<UploadResponse> {
    const formData = new FormData();
    formData.append('file', file, file.name);

    return this.http.post<UploadResponse>(`${this.baseUrl}/${id}/image`, formData);
  }

  removeImage(id: number): Observable<Product> {
    return this.http.delete<Product>(`${this.baseUrl}/${id}/image`);
  }
}
