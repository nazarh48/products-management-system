import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { PagedResult, Product, ProductCommand, ProductQuery } from '../models/product.models';

@Injectable({ providedIn: 'root' })
export class ProductService {
  private readonly baseUrl = `${environment.apiBaseUrl}/products`;

  constructor(private readonly http: HttpClient) {}

  getProducts(query: ProductQuery) {
    let params = new HttpParams();
    Object.entries(query).forEach(([key, value]) => {
      if (value !== undefined && value !== null && value !== '') {
        params = params.set(key, String(value));
      }
    });

    return this.http.get<PagedResult<Product>>(this.baseUrl, { params });
  }

  getProduct(id: string) {
    return this.http.get<Product>(`${this.baseUrl}/${id}`);
  }

  createProduct(command: ProductCommand) {
    return this.http.post<Product>(this.baseUrl, command);
  }

  updateProduct(id: string, command: ProductCommand) {
    return this.http.put<Product>(`${this.baseUrl}/${id}`, command);
  }

  deleteProduct(id: string) {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
