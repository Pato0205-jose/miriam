
using System;

namespace EstructurasDeDatosU2.Listas
{
    public class Producto
    {
        public string Nombre { get; set; }
        public int Cantidad { get; set; }
        public double Precio { get; private set; }

        public Producto(string nombre, int cantidad)
        {
            Nombre = nombre;
            Cantidad = cantidad;
            // Asigna un precio aleatorio entre 10.00 y 100.00
            Precio = new Random().Next(1000, 10001) / 100.0;
        }

        public override string ToString()
        {
            // Formato para mostrar el producto de manera clara
            return $"Nombre: {Nombre}, Cantidad: {Cantidad}, Precio: ${Precio:F2}";
        }
    }
}
