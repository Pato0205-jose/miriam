using System;
using EstructurasDeDatosU2.Pilas;

namespace EstructurasDeDatosU2.Menus
{
    public static class MenuPilas
    {
        public static void Mostrar()
        {
            int opcion = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("=== MENU PILAS ===");
                Console.WriteLine("1. Invertir palabra");
                Console.WriteLine("2. Palíndromo");
                Console.WriteLine("3. Suma de números grandes");
                Console.WriteLine("4. Reemplazar valor");
                Console.WriteLine("5. Volver");
                Console.Write("Opción: ");
                int.TryParse(Console.ReadLine(), out opcion);

                switch (opcion)
                {
                    case 1: Ejercicio1_InvertirPalabra.Ejecutar(); break;
                    case 2: Ejercicio2_Palindromo.Ejecutar(); break;
                    case 3: Ejercicio3_SumaNumerosGrandes.Ejecutar(); break;
                    case 4: Ejercicio4_ReemplazarValor.Ejecutar(); break;
                }
            } while (opcion != 5);
        }
    }
}
