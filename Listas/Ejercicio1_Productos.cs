
using System;
using System.Collections.Generic;
using System.Linq;

namespace EstructurasDeDatosU2.Listas
{
    public class Ejercicio1_Productos
    {
        // Listas estáticas para que sean accesibles desde los métodos del menú
        private static List<Producto> productosDisponibles = new List<Producto>();
        private static List<Producto> productosRetirados = new List<Producto>();

        public static void Ejecutar()
        {
            bool salir = false;
            while (!salir)
            {
                Console.Clear();
                Console.WriteLine("--- GESTIÓN DE INVENTARIO ---");
                Console.WriteLine("1. Agregar Producto al Inventario");
                Console.WriteLine("2. Retirar Producto del Inventario");
                Console.WriteLine("3. Mostrar Productos (Disponibles y Retirados)");
                Console.WriteLine("4. Salir");
                Console.WriteLine("-----------------------------");
                Console.Write("Seleccione una opción: ");

                string input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        AgregarProducto();
                        break;
                    case "2":
                        RetirarProducto();
                        break;
                    case "3":
                        MostrarProductos();
                        break;
                    case "4":
                        salir = true;
                        Console.WriteLine("\nSaliendo del programa...");
                        break;
                    default:
                        Console.WriteLine("\nOpción no válida. Por favor, intente de nuevo.");
                        break;
                }

                if (!salir)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                }
            }
        }

        private static void AgregarProducto()
        {
            Console.Clear();
            Console.WriteLine("--- AGREGAR NUEVO PRODUCTO ---");

            Console.Write("Nombre del producto: ");
            string nombre = Console.ReadLine();

            // Validación para el nombre
            if (string.IsNullOrWhiteSpace(nombre))
            {
                Console.WriteLine("El nombre no puede estar vacío.");
                return;
            }

            Console.Write("Cantidad inicial: ");
            if (int.TryParse(Console.ReadLine(), out int cantidad) && cantidad > 0)
            {
                Producto nuevoProducto = new Producto(nombre, cantidad);
                productosDisponibles.Add(nuevoProducto);
                Console.WriteLine("\n¡Producto agregado exitosamente!");
                Console.WriteLine(nuevoProducto.ToString());
            }
            else
            {
                Console.WriteLine("Cantidad no válida. Debe ser un número entero positivo.");
            }
        }

        private static void RetirarProducto()
        {
            Console.Clear();
            Console.WriteLine("--- RETIRAR PRODUCTO DEL INVENTARIO ---");

            if (productosDisponibles.Count == 0)
            {
                Console.WriteLine("No hay productos disponibles para retirar.");
                return;
            }

            Console.Write("Nombre del producto a retirar: ");
            string nombre = Console.ReadLine();

            // Buscar el producto en la lista de disponibles (ignorando mayúsculas/minúsculas)
            Producto productoARetirar = productosDisponibles.FirstOrDefault(p => p.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));

            if (productoARetirar != null)
            {
                // Mover el producto de una lista a otra
                productosDisponibles.Remove(productoARetirar);
                productosRetirados.Add(productoARetirar);
                Console.WriteLine("\n¡Producto retirado exitosamente!");
                Console.WriteLine(productoARetirar.ToString());
            }
            else
            {
                Console.WriteLine($"\nNo se encontró ningún producto con el nombre '{nombre}' en el inventario disponible.");
            }
        }

        private static void MostrarProductos()
        {
            Console.Clear();
            Console.WriteLine("--- INVENTARIO ACTUAL ---");

            Console.WriteLine("\n--- Productos Disponibles ---");
            if (productosDisponibles.Count > 0)
            {
                foreach (var producto in productosDisponibles)
                {
                    Console.WriteLine($"- {producto}");
                }
            }
            else
            {
                Console.WriteLine("No hay productos disponibles.");
            }

            Console.WriteLine("\n--- Productos Retirados ---");
            if (productosRetirados.Count > 0)
            {
                foreach (var producto in productosRetirados)
                {
                    Console.WriteLine($"- {producto}");
                }
            }
            else
            {
                Console.WriteLine("No hay productos retirados.");
            }
        }
    }
}
