using System;
using EstructurasDeDatosU2.Colas;

namespace EstructurasDeDatosU2.Menus
{
    public static class MenuColas
    {
        public static void Mostrar()
        {
            int opcion = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("=== MENU COLAS ===");
                Console.WriteLine("1. Ventanilla Banco");
                Console.WriteLine("2. Juego Pintar Coches");
                Console.WriteLine("3. Estacionamiento");
                Console.WriteLine("4. Volver");
                Console.Write("Opción: ");
                int.TryParse(Console.ReadLine(), out opcion);

                switch (opcion)
                {
                    case 1: Ejercicio1_Banco.Ejecutar(); break;
                    case 2: Ejercicio2_JuegoCoches.Ejecutar(); break;
                    case 3: Ejercicio3_Estacionamiento.Ejecutar(); break;
                }
            } while (opcion != 4);
        }
    }
}
