
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EstructurasDeDatosU2.Pilas
{
    public class Ejercicio3_SumaNumerosGrandes
    {
        public static void Ejecutar()
        {
            Console.WriteLine("--- EJERCICIO 3 DE PILAS: SUMA DE NÚMEROS GRANDES ---");

            // --- ENTRADA ---
            Console.Write("\nIngrese el primer número grande: ");
            string numeroStr1 = Console.ReadLine();

            Console.Write("Ingrese el segundo número grande: ");
            string numeroStr2 = Console.ReadLine();

            // --- PROCESO ---

            // 1. Validación: Asegurarse de que las entradas son números válidos.
            if (!EsNumeroValido(numeroStr1) || !EsNumeroValido(numeroStr2))
            {
                Console.WriteLine("\nError: Una o ambas entradas no son números válidos (solo se permiten dígitos).");
                Console.ReadKey();
                return;
            }

            // 2. Llenado de las Pilas
            Stack<int> pila1 = new Stack<int>();
            foreach (char c in numeroStr1) { pila1.Push(c - '0'); } // 'c' - '0' convierte el char a int

            Stack<int> pila2 = new Stack<int>();
            foreach (char c in numeroStr2) { pila2.Push(c - '0'); }

            Stack<int> pilaResultado = new Stack<int>();
            int acarreo = 0;

            // 3. Suma Dígito a Dígito
            while (pila1.Count > 0 || pila2.Count > 0 || acarreo > 0)
            {
                int digito1 = pila1.Count > 0 ? pila1.Pop() : 0;
                int digito2 = pila2.Count > 0 ? pila2.Pop() : 0;

                int suma = digito1 + digito2 + acarreo;

                int digitoResultado = suma % 10;
                acarreo = suma / 10;

                pilaResultado.Push(digitoResultado);
            }

            // 4. Construcción del Resultado Final
            StringBuilder resultadoFinal = new StringBuilder();
            while (pilaResultado.Count > 0)
            {
                resultadoFinal.Append(pilaResultado.Pop());
            }

            // --- SALIDA ---
            Console.WriteLine("\n--- RESULTADO DE LA SUMA ---");
            Console.WriteLine($"   {numeroStr1}");
            Console.WriteLine($"+  {numeroStr2}");
            Console.WriteLine("-----------------------------------");
            Console.WriteLine($"=  {resultadoFinal.ToString()}");

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }

        // Función auxiliar para validar que la cadena solo contenga dígitos.
        private static bool EsNumeroValido(string s)
        {
            if (string.IsNullOrEmpty(s)) return false;
            return s.All(char.IsDigit);
        }
    }
}
