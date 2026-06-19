using System;
using System.Collections.Generic;
using System.Text;

namespace parcialprogramacion
{
    public static class Parcial
    {
        public static void Ejercicios()
        {
            var ruta = @"C:\Users\Estudiante\DatosRecuperacion.txt";

            if(File.Exists(ruta)) {
                var contenido =  File.ReadAllText(ruta);
                var stream = new System.IO.StreamWriter(contenido,true);

                //1.Cantidad de productos.           
                int cantidadProductos = contenido.Count();
                stream.WriteLine($"Cantidad de productos: {cantidadProductos}");

                //2.Cantidad de productos distintos.
                int cantidadProductosDistintos = contenido.Distinct().Count();
                stream.WriteLine($"Cantidad de productos distintos: {cantidadProductosDistintos}");

                //3.Ordenar Alfabéticamente en forma descendente la lista y mostrarla.
                var productosOrdenados = contenido.OrderByDescending(p => p).ToList();
                foreach (var producto in productosOrdenados)
                {
                    stream.WriteLine(producto);
                }

                //4.Mostrar una lista que contenga los productos que comiencen con "C" y termina con "a",
                var productosFiltrados = contenido.Where(p => p.StartsWith("C") && p.EndsWith("a")).ToList();
                foreach (var producto in productosFiltrados)
                {
                    stream.WriteLine(producto);
                }


                //5.Mostrar el primero de la lista anterior.
                var primerProducto = productosFiltrados.FirstOrDefault();
                stream.WriteLine($"Primer producto que comienza con 'C' y termina con 'a': {primerProducto}"); ; 

                //6.Ordenar la lista en forma Ascendente listarla mostrando el índice de cada uno.
                var ListaConIndice = contenido.OrderBy(p => p).Select((producto, indice) => new { Producto = producto, Indice = indice }).ToList();
                foreach (var item in ListaConIndice)
                {
                    stream.WriteLine($"Índice: {item.Indice}, Producto: {item.Producto}");
                }

                stream.Dispose();
            }

        }
}
}
