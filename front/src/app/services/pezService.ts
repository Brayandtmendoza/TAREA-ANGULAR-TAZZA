import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Pez } from '../models/Pez'; 

@Injectable({
  providedIn: 'root',
})
export class PezService {
  // Puerto 7000 según tu terminal activa
  private apiUrl = 'https://localhost:7000/api/Pez';

  constructor(private http: HttpClient) {}

  getPeces(): Observable<Pez[]> {
    return this.http.get<Pez[]>(this.apiUrl);
  }

  getPez(id: number): Observable<Pez> {
    return this.http.get<Pez>(`${this.apiUrl}/${id}`);
  }

  createPez(pez: Pez): Observable<number> {
    return this.http.post<number>(this.apiUrl, pez);
  }

  updatePez(pez: Pez): Observable<boolean> {
    return this.http.put<boolean>(this.apiUrl, pez);
  }

  deletePez(id: number): Observable<boolean> {
    return this.http.delete<boolean>(`${this.apiUrl}/${id}`);
  }
}