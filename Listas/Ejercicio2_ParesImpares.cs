
using System;
using System.Collections.Generic;

namespace EstructurasDeDatosU2.Listas
{
    public class Ejercicio2_ParesImpares
    {
        public static void Ejecutar()
        {
            // 1. Inicialización
            Random random = new Random();
            List<int> numerosOriginales = new List<int>();
            List<int> numerosPares = new List<int>();
            List<int> numerosImpares = new List<int>();

            Console.WriteLine("--- EJERCICIO 2: NÚMEROS PARES E IMPARES ---");

            // 2. Generar y llenar la lista original con 20 números aleatorios
            for (int i = 0; i < 20; i++)
            {
                numerosOriginales.Add(random.Next(1, 101)); // Números entre 1 y 100
            }

            // 3. Proceso: Clasificar los números en pares e impares
            foreach (int numero in numerosOriginales)
            {
                if (numero % 2 == 0)
                {
                    numerosPares.Add(numero); // Es par
                }
                else
                {
                    numerosImpares.Add(numero); // Es impar
                }
            }

            // 4. Salida: Mostrar el contenido de las tres listas
            Console.WriteLine("\n--- Lista Original (20 números aleatorios) ---");
            Console.WriteLine($"[{string.Join(", ", numerosOriginales)}]");

            Console.WriteLine("\n--- Lista de Números Pares ---");
            Console.WriteLine($"[{string.Join(", ", numerosPares)}]");

            Console.WriteLine("\n--- Lista de Números Impares ---");
            Console.WriteLine($"[{string.Join(", ", numerosImpares)}]");
            
            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
