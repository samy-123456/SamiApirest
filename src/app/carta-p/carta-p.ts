import { Component,signal } from '@angular/core';
import{RouterLink} from '@angular/router';

interface Producto{
  id:number;
  nombre:string;
  precio:number;

}
@Component({
  imports:[RouterLink],
  selector: 'app-carta-p',
  styleUrl: './carta-p.css',
  templateUrl: './carta-p.html',
})

export class CartaP {

  productos = signal<Producto[]>([

    { id: 1, nombre: 'Encebollado', precio: 5 },

    { id: 2, nombre: 'Seco de pollo', precio: 6.5 },

    { id: 3, nombre: 'Jugo de mora', precio: 1.5 },

  ]);

  agregar() {

  this.productos.update(productos => [

    ...productos,

    { id: productos.length + 1,

      nombre: 'Colada morada', precio: 2 },

  ]);

}

/** pendiente... agregar la funcion eliminar y agreagar  */
  eliminar(id: number) {

  this.productos.update(productos =>

    productos.filter(p => p.id !== id)

  );

}

actualizar(id: number) {

  this.productos.update(productos =>

    productos.map(p =>

      p.id === id

        ? { ...p, nombre: 'Seco de pollo', precio: 3.50 }

        : p

    )

  );

}

}

