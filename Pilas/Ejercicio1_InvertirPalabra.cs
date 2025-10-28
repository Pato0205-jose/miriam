
using System;
using System.Collections.Generic;
using System.Text;

namespace EstructurasDeDatosU2.Pilas
{
    public class Ejercicio1_InvertirPalabra
    {
        public static void Ejecutar()
        {
            Console.WriteLine("--- EJERCICIO 1 DE PILAS: INVERTIR UNA PALABRA ---");

            // --- ENTRADA ---
            Console.Write("\nIngrese una palabra o frase para invertir: ");
            string palabraOriginal = Console.ReadLine();

            if (string.IsNullOrEmpty(palabraOriginal))
            {
                Console.WriteLine("No se ingresó ningún texto. Saliendo...");
                return;
            }

            // --- PROCESO ---
            // 1. Inicializar la pila de caracteres.
            Stack<char> pilaDeLetras = new Stack<char>();

            // 2. Fase de Apilado (Push): Llenar la pila con las letras de la palabra.
            foreach (char letra in palabraOriginal)
            {
                pilaDeLetras.Push(letra);
            }

            // 3. Fase de Desapilado (Pop): Construir la palabra invertida.
            StringBuilder palabraInvertidaBuilder = new StringBuilder();
            while (pilaDeLetras.Count > 0)
            {
                // Sacar la letra de la cima de la pila y agregarla al constructor de string.
                palabraInvertidaBuilder.Append(pilaDeLetras.Pop());
            }

            string palabraInvertida = palabraInvertidaBuilder.ToString();

            // --- SALIDA ---
            Console.WriteLine("\n--- RESULTADO ---");
            Console.WriteLine($"Palabra Original: {palabraOriginal}");
            Console.WriteLine($"Palabra Invertida: {palabraInvertida}");

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
