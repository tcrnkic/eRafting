import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import { CreatedResponse } from '../../core/models/created-response';
import {
  CreateBoatCommand,
  GetBoatQueryDto,
  ListBoatsRequest,
  ListBoatsResponse,
  UpdateBoatCommand
} from './fleet-api.model';

/** Čamci agencije (samo vlasnik). Agenciju određuje backend iz tokena. */
@Injectable({ providedIn: 'root' })
export class BoatsApiService {
  private readonly baseUrl = `${environment.apiUrl}/Boats`;
  private http = inject(HttpClient);

  /** GET /Boats?search=&type=&condition=&paging.page=&paging.pageSize= */
  list(request?: ListBoatsRequest): Observable<ListBoatsResponse> {
    const params = request ? buildHttpParams(request) : undefined;
    return this.http.get<ListBoatsResponse>(this.baseUrl, { params });
  }

  /** GET /Boats/{id} */
  get(id: number): Observable<GetBoatQueryDto> {
    return this.http.get<GetBoatQueryDto>(`${this.baseUrl}/${id}`);
  }

  /** POST /Boats → 201 { id } */
  create(payload: CreateBoatCommand): Observable<CreatedResponse> {
    return this.http.post<CreatedResponse>(this.baseUrl, payload);
  }

  /** PUT /Boats/{id} → 204 */
  update(id: number, payload: UpdateBoatCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  /** DELETE /Boats/{id} → 204 (soft delete) */
  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}