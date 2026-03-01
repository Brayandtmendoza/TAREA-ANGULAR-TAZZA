import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { CategoriaPez } from '../models/CategoríaPez'; 

@Injectable({
  providedIn: 'root',
})
export class CategoriaPezService {
  // IMPORTANTE: Asegúrate de que el puerto sea el mismo que el de PezService
  private apiUrl = 'https://localhost:7000/api/CategoriaPez';

  constructor(private http: HttpClient) {}

  getCategorias(): Observable<CategoriaPez[]> {
    return this.http.get<CategoriaPez[]>(this.apiUrl);
  }
}