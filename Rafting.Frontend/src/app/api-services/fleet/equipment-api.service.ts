import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import { CreatedResponse } from '../../core/models/created-response';
import {
  CreateEquipmentCommand,
  ListEquipmentRequest,
  ListEquipmentResponse,
  UpdateEquipmentCommand
} from './fleet-api.model';

/** Oprema agencije (samo vlasnik). Agenciju određuje backend iz tokena. */
@Injectable({ providedIn: 'root' })
export class EquipmentApiService {
  private readonly baseUrl = `${environment.apiUrl}/Equipment`;
  private http = inject(HttpClient);

  /** GET /Equipment?category=&condition=&size=&paging.page=&paging.pageSize= */
  list(request?: ListEquipmentRequest): Observable<ListEquipmentResponse> {
    const params = request ? buildHttpParams(request) : undefined;
    return this.http.get<ListEquipmentResponse>(this.baseUrl, { params });
  }

  /** POST /Equipment → 201 { id } */
  create(payload: CreateEquipmentCommand): Observable<CreatedResponse> {
    return this.http.post<CreatedResponse>(this.baseUrl, payload);
  }

  /** PUT /Equipment/{id} → 204 */
  update(id: number, payload: UpdateEquipmentCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  /** DELETE /Equipment/{id} → 204 (soft delete) */
  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}