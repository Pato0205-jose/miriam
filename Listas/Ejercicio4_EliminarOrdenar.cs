
using System;
using System.Collections.Generic;
using System.Linq;

namespace EstructurasDeDatosU2.Listas
{
    // Clase específica para este ejercicio para no interferir con el Ejercicio 1
    public class Articulo
    {
        public int Clave { get; set; }
        public string Nombre { get; set; }
        public double Precio { get; set; }

        public override string ToString()
        {
            return $"Clave: {Clave.ToString().PadRight(5)} | Nombre: {Nombre.PadRight(20)} | Precio: ${Precio:F2}";
        }
    }

    public class Ejercicio4_EliminarOrdenar
    {
        // La lista se declara estática para que sea accesible y persista entre llamadas a los métodos del menú.
        private static List<Articulo> inventario;

        public static void Ejecutar()
        {
            // Inicializar y poblar el inventario con datos de ejemplo
            inventario = new List<Articulo>
            {
                new Articulo { Clave = 101, Nombre = "Laptop Dell XPS", Precio = 25000.50 },
                new Articulo { Clave = 105, Nombre = "Monitor Samsung 4K", Precio = 8500.00 },
                new Articulo { Clave = 102, Nombre = "Teclado Mecánico RGB", Precio = 2100.75 },
                new Articulo { Clave = 104, Nombre = "Mouse Logitech MX", Precio = 1800.00 },
                new Articulo { Clave = 103, Nombre = "Webcam HD C920", Precio = 1550.25 }
            };

            bool salir = false;
            while (!salir)
            {
                Console.Clear();
                Console.WriteLine("--- EJERCICIO 4: GESTIÓN AVANZADA DE INVENTARIO ---");
                MostrarInventario();
                Console.WriteLine("\n--- MENÚ DE OPCIONES ---");
                Console.WriteLine("1. Eliminar un artículo por clave");
                Console.WriteLine("2. Ordenar inventario por nombre");
                Console.WriteLine("3. Calcular costo total del inventario");
                Console.WriteLine("4. Salir");
                Console.Write("Seleccione una opción: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        EliminarArticulo();
                        break;
                    case "2":
                        OrdenarPorNombre();
                        break;
                    case "3":
                        CalcularCostoTotal();
                        break;
                    case "4":
                        salir = true;
                        Console.WriteLine("\nSaliendo del programa...");
                        break;
                    default:
                        Console.WriteLine("\nOpción no válida. Intente de nuevo.");
                        break;
                }

                if (!salir)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                }
            }
        }

        private static void MostrarInventario()
        {
            Console.WriteLine("\n--- INVENTARIO ACTUAL ---");
            if (inventario.Count == 0)
            {
                Console.WriteLine("El inventario está vacío.");
                return;
            }
            foreach (var articulo in inventario)
            {
                Console.WriteLine(articulo);
            }
        }

        private static void EliminarArticulo()
        {
            Console.Write("\nIngrese la clave del artículo a eliminar: ");
            if (int.TryParse(Console.ReadLine(), out int claveAEliminar))
            {
                int itemsEliminados = inventario.RemoveAll(a => a.Clave == claveAEliminar);

                if (itemsEliminados > 0)
                {
                    Console.WriteLine("\nArtículo(s) con clave " + claveAEliminar + " eliminado(s) exitosamente.");
                }
                else
                {
                    Console.WriteLine("\nNo se encontró ningún artículo con esa clave.");
                }
            }
            else
            {
                Console.WriteLine("\nClave no válida. Debe ser un número entero.");
            }
        }

        private static void OrdenarPorNombre()
        {
            // Usamos LINQ para ordenar la lista y la reasignamos.
            inventario = inventario.OrderBy(a => a.Nombre).ToList();
            Console.WriteLine("\nInventario ordenado alfabéticamente por nombre.");
        }

        private static void CalcularCostoTotal()
        {
            // Usamos LINQ para sumar los precios de todos los artículos.
            double costoTotal = inventario.Sum(a => a.Precio);
            Console.WriteLine($"\nEl costo total del inventario es: ${costoTotal:F2}");
        }
    }
}
