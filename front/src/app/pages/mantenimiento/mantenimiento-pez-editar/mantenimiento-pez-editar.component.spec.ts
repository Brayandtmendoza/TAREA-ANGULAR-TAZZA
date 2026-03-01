import { ComponentFixture, TestBed } from '@angular/core/testing';
import { MantenimientoPezEditarComponent } from './mantenimiento-pez-editar.component';
import { HttpClientTestingModule } from '@angular/common/http/testing';
import { FormsModule } from '@angular/forms';
import { PezService } from '../../../services/pezService';
import { CategoriaPezService } from '../../../services/CategoríaPez.service';
import { of } from 'rxjs';

describe('MantenimientoPezEditarComponent', () => {
  let component: MantenimientoPezEditarComponent;
  let fixture: ComponentFixture<MantenimientoPezEditarComponent>;

  beforeEach(async () => {
    // Creamos mocks para los servicios para evitar peticiones HTTP reales durante las pruebas
    const pezServiceMock = {
      getPeces: () => of([]),
      createPez: () => of({}),
      updatePez: () => of({}),
      deletePez: () => of({})
    };

    const categoriaServiceMock = {
      getCategorias: () => of([
        { id: 1, codigo: 'DUL', nombre_categoria: 'Agua Dulce' },
        { id: 2, codigo: 'SAL', nombre_categoria: 'Agua Salada' }
      ])
    };

    await TestBed.configureTestingModule({
      imports: [
        MantenimientoPezEditarComponent, // Componente standalone
        HttpClientTestingModule, 
        FormsModule
      ],
      providers: [
        { provide: PezService, useValue: pezServiceMock },
        { provide: CategoriaPezService, useValue: categoriaServiceMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(MantenimientoPezEditarComponent);
    component = fixture.componentInstance;
    
    // Configuramos los inputs obligatorios antes de la primera detección de cambios
    component.categorias = [];
    component.modo = 'crear';
    
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should initialize pezForm with default values when mode is "crear"', () => {
    component.modo = 'crear';
    component.ngOnChanges();
    // Verificamos que los campos coincidan con la estructura de la tabla 'pez'
    expect(component.pezForm.id).toBe(0);
    expect(component.pezForm.especie).toBe('');
    expect(component.pezForm.nombreComun).toBe('');
  });
});