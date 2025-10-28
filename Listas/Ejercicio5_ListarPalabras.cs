
using System;
using System.Collections.Generic;

namespace EstructurasDeDatosU2.Listas
{
    public class Ejercicio5_ListarPalabras
    {
        public static void Ejecutar()
        {
            // --- ENTRADA ---
            // Lista de palabras predefinida.
            List<string> palabras = new List<string>
            {
                "Manzana", "Banana", "Avión", "Barco", "Casa",
                "Mesa", "Silla", "Sol", "Luna", "Mar",
                "Auto", "Árbol", "Computadora", "Celular",
                "Botella", "Agua"
            };

            Console.WriteLine("--- EJERCICIO 5: AGRUPAR PALABRAS POR LETRA INICIAL ---");
            Console.WriteLine("\nLista original de palabras:");
            Console.WriteLine($"[{string.Join(", ", palabras)}]");

            // --- PROCESO ---
            // Diccionario para almacenar los grupos. La clave es la letra inicial, el valor es la lista de palabras.
            var grupos = new Dictionary<char, List<string>>();

            foreach (string palabra in palabras)
            {
                if (string.IsNullOrEmpty(palabra))
                {
                    continue; // Ignorar strings vacíos o nulos
                }

                // Obtener la primera letra y convertirla a mayúscula para agrupar sin distinguir may/min.
                char inicial = char.ToUpper(palabra[0]);

                // Verificar si ya existe una lista para esta letra inicial.
                if (!grupos.ContainsKey(inicial))
                {
                    // Si no existe, crear una nueva lista y añadirla al diccionario.
                    grupos[inicial] = new List<string>();
                }

                // Añadir la palabra actual a la lista correspondiente a su letra inicial.
                grupos[inicial].Add(palabra);
            }

            // Opcional: Ordenar alfabéticamente cada una de las listas dentro del diccionario.
            foreach (var listaDePalabras in grupos.Values)
            {
                listaDePalabras.Sort();
            }

            // --- SALIDA ---
            Console.WriteLine("\n--- PALABRAS AGRUPADAS Y ORDENADAS ---");
            foreach (var grupo in grupos)
            {
                Console.WriteLine($"\n--- Palabras que empiezan con '{grupo.Key}' ---");
                foreach (string palabra in grupo.Value)
                {
                    Console.WriteLine($"- {palabra}");
                }
            }

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
