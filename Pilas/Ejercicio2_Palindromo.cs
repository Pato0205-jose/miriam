
using System;
using System.Collections.Generic;
using System.Text;

namespace EstructurasDeDatosU2.Pilas
{
    public class Ejercicio2_Palindromo
    {
        public static void Ejecutar()
        {
            Console.WriteLine("--- EJERCICIO 2 DE PILAS: VERIFICADOR DE PALÍNDROMOS ---");

            // --- ENTRADA ---
            Console.Write("\nIngrese una palabra o frase para verificar si es un palíndromo: ");
            string entradaOriginal = Console.ReadLine();

            // --- PROCESO ---

            // 1. Validación y Normalización: limpiar la entrada de espacios, puntuación y mayúsculas.
            StringBuilder entradaLimpiaBuilder = new StringBuilder();
            foreach (char c in entradaOriginal)
            {
                if (char.IsLetter(c))
                {
                    entradaLimpiaBuilder.Append(char.ToLower(c));
                }
            }
            string entradaLimpia = entradaLimpiaBuilder.ToString();

            // Si después de limpiar no queda nada, no es un palíndromo.
            if (string.IsNullOrEmpty(entradaLimpia))
            {
                Console.WriteLine("\nLa entrada no contiene letras válidas.");
                Console.ReadKey();
                return;
            }

            // 2. Fase de Apilado (Push): Llenar la pila con la cadena limpia.
            Stack<char> pila = new Stack<char>();
            foreach (char c in entradaLimpia)
            {
                pila.Push(c);
            }

            // 3. Fase de Comparación (Pop)
            bool esPalindromo = true; // Asumimos que es un palíndromo hasta que se demuestre lo contrario.
            foreach (char c in entradaLimpia)
            {
                // Comparamos el caracter actual de la cadena limpia con el que está en la cima de la pila.
                if (c != pila.Pop())
                {
                    // Si en algún momento no coinciden, no es un palíndromo.
                    esPalindromo = false;
                    break; // No es necesario seguir comparando.
                }
            }

            // --- SALIDA ---
            Console.WriteLine("\n--- RESULTADO ---");
            if (esPalindromo)
            {
                Console.WriteLine($"La frase \"{entradaOriginal}\" SÍ es un palíndromo.");
            }
            else
            {
                Console.WriteLine($"La frase \"{entradaOriginal}\" NO es un palíndromo.");
            }

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
