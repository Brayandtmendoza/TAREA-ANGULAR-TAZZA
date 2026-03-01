import { ChangeDetectionStrategy, Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { PezService } from '../../../services/pezService';
import { CategoriaPezService } from '../../../services/CategoríaPez.service';
import { Pez } from '../../../models/Pez';
import { CategoriaPez } from '../../../models/CategoríaPez';
import { MantenimientoPezEditarComponent } from '../mantenimiento-pez-editar/mantenimiento-pez-editar.component';

@Component({
  selector: 'app-mantenimiento-pez-list',
  standalone: true,
  imports: [MantenimientoPezEditarComponent, FormsModule],
  templateUrl: './mantenimiento-categoríapez.component.html',
  styleUrls: ['./mantenimiento-categoríapez.component.css'],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MantenimientoPezListComponent implements OnInit {
  private _pezService = inject(PezService);
  private _categoriaService = inject(CategoriaPezService);

  peces = signal<Pez[]>([]);
  pecesOriginales: Pez[] = [];
  categorias: CategoriaPez[] = [];

  mostrarModal = false;
  modoEdicion: 'crear' | 'editar' = 'crear';
  pezSeleccionado: Pez | null = null;

  filtroEspecie: string = '';
  filtroNombre: string = '';

  ngOnInit() {
    this.getAllPeces();
    this.getCategorias();
  }

  getCategorias() {
    this._categoriaService.getCategorias().subscribe({
      next: (data) => this.categorias = data,
      error: (err) => console.error('Error al cargar categorías', err)
    });
  }

  getAllPeces() {
    this._pezService.getPeces().subscribe({
      next: (data) => {
        this.pecesOriginales = data;
        this.peces.set(data);
      },
      error: (err) => console.error('Error al cargar peces', err)
    });
  }

  buscar(): void {
    const esp = this.filtroEspecie.trim().toLowerCase();
    const nom = this.filtroNombre.trim().toLowerCase();

    const filtrados = this.pecesOriginales.filter((p) => {
      return p.especie.toLowerCase().includes(esp) && 
             p.nombreComun.toLowerCase().includes(nom);
    });

    this.peces.set(filtrados);
  }

  limpiarFiltros(): void {
    this.filtroEspecie = '';
    this.filtroNombre = '';
    this.peces.set(this.pecesOriginales);
  }

  abrirAgregar(): void {
    this.modoEdicion = 'crear';
    this.pezSeleccionado = null;
    this.mostrarModal = true;
  }

  abrirEditar(pez: Pez): void {
    this.modoEdicion = 'editar';
    this.pezSeleccionado = { ...pez };
    this.mostrarModal = true;
  }

  cerrarModal(): void {
    this.mostrarModal = false;
    this.pezSeleccionado = null;
  }

  onGuardado(): void {
    this.cerrarModal();
    this.getAllPeces();
  }

  eliminarPez(pez: Pez): void {
    if (confirm(`¿Eliminar al pez ${pez.nombreComun} (${pez.especie})?`)) {
      this._pezService.deletePez(pez.id).subscribe(() => {
        this.getAllPeces();
      });
    }
  }
}
