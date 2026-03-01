import { Component, EventEmitter, inject, Input, Output, OnChanges } from '@angular/core';
import { Pez } from '../../../models/Pez';
import { CategoriaPez } from '../../../models/CategoríaPez';
import { PezService } from '../../../services/pezService'; 
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-mantenimiento-pez-editar',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './mantenimiento-pez-editar.component.html',
  styleUrls: ['./mantenimiento-pez-editar.component.css'],
})
export class MantenimientoPezEditarComponent implements OnChanges {
  @Input() pez: Pez | null = null;
  @Input() categorias: CategoriaPez[] = [];
  @Input() modo: 'crear' | 'editar' = 'crear';

  @Output() cancelado = new EventEmitter<void>();
  @Output() guardado = new EventEmitter<void>();

  private _pezService = inject(PezService);

  // Estructura sincronizada con la tabla 'pez' del SQL
  pezForm: Pez = { 
    id: 0, 
    idCategoria: 0, 
    especie: '', 
    nombreComun: '', 
    color: '', 
    edadMeses: 0, 
    peceraAsignada: '' 
  };

  ngOnChanges(): void {
    if (this.modo === 'editar' && this.pez) {
      this.pezForm = { ...this.pez };
    } else {
      this.resetForm();
    }
  }

  resetForm() {
    this.pezForm = { 
      id: 0, 
      idCategoria: 0, 
      especie: '', 
      nombreComun: '', 
      color: '', 
      edadMeses: 0, 
      peceraAsignada: '' 
    };
  }

  guardar() {
    if (this.modo === 'crear') {
      this._pezService.createPez(this.pezForm).subscribe(() => {
        this.guardado.emit();
      });
    } else {
      this._pezService.updatePez(this.pezForm).subscribe(() => {
        this.guardado.emit();
      });
    }
  }

  cancelar() {
    this.cancelado.emit();
  }
}