using System;
using EstructurasDeDatosU2.Listas;

namespace EstructurasDeDatosU2.Menus
{
    public static class MenuListas
    {
        public static void Mostrar()
        {
            int opcion = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("=== MENU LISTAS ===");
                Console.WriteLine("1. Productos disponibles y retirados");
                Console.WriteLine("2. Pares e Impares");
                Console.WriteLine("3. Aprobados y Reprobados");
                Console.WriteLine("4. Eliminar y ordenar productos");
                Console.WriteLine("5. Listar palabras por letra");
                Console.WriteLine("6. Volver");
                Console.Write("Opción: ");
                int.TryParse(Console.ReadLine(), out opcion);

                switch (opcion)
                {
                    case 1: Ejercicio1_Productos.Ejecutar(); break;
                    case 2: Ejercicio2_ParesImpares.Ejecutar(); break;
                    case 3: Ejercicio3_AprobadosReprobados.Ejecutar(); break;
                    case 4: Ejercicio4_EliminarOrdenar.Ejecutar(); break;
                    case 5: Ejercicio5_ListarPalabras.Ejecutar(); break;
                }
            } while (opcion != 6);
        }
    }
}
