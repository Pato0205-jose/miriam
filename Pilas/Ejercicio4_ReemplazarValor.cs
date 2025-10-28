
using System;
using System.Collections.Generic;

namespace EstructurasDeDatosU2.Pilas
{
    public class Ejercicio4_ReemplazarValor
    {
        /// <summary>
        /// Reemplaza todas las ocurrencias de un valor en una pila por un nuevo valor.
        /// </summary>
        /// <param name="pila">La pila original que se va a modificar.</param>
        /// <param name="viejo">El valor que se desea reemplazar.</param>
        /// <param name="nuevo">El nuevo valor que se insertará.</param>
        /// <returns>La pila modificada.</returns>
        public static Stack<int> Reemplazar(Stack<int> pila, int viejo, int nuevo)
        {
            // Pila auxiliar para almacenar temporalmente los elementos y mantener el orden.
            Stack<int> pilaAuxiliar = new Stack<int>();

            // 1. Trasvasar de la pila original a la auxiliar, haciendo el reemplazo.
            while (pila.Count > 0)
            {
                int elemento = pila.Pop();
                if (elemento == viejo)
                {
                    pilaAuxiliar.Push(nuevo);
                }
                else
                {
                    pilaAuxiliar.Push(elemento);
                }
            }

            // 2. Restaurar la pila original desde la auxiliar para recuperar el orden correcto.
            while (pilaAuxiliar.Count > 0)
            {
                pila.Push(pilaAuxiliar.Pop());
            }

            return pila;
        }

        // --- Método Main para demostrar el funcionamiento ---
        public static void Ejecutar()
        {
            Console.WriteLine("--- EJERCICIO 4 DE PILAS: REEMPLAZAR VALOR ---");

            // --- Ejemplo 1: El valor a reemplazar existe ---
            Console.WriteLine("\n--- Ejemplo 1: Reemplazar el 5 por 99 ---");
            Stack<int> miPila = new Stack<int>();
            miPila.Push(10);
            miPila.Push(5);
            miPila.Push(20);
            miPila.Push(5);
            miPila.Push(30);

            Console.Write("Pila Original: ");
            MostrarPila(miPila);

            // Llamada a la función
            miPila = Reemplazar(miPila, 5, 99);

            Console.Write("Pila Modificada: ");
            MostrarPila(miPila);

            // --- Ejemplo 2: El valor a reemplazar NO existe ---
            Console.WriteLine("\n--- Ejemplo 2: Reemplazar el 7 por 100 (el 7 no existe) ---");
            Console.Write("Pila Original: ");
            MostrarPila(miPila);

            // Llamada a la función
            miPila = Reemplazar(miPila, 7, 100);

            Console.Write("Pila Modificada: ");
            MostrarPila(miPila);
            
            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }

        /// <summary>
        /// Método auxiliar para mostrar el contenido de una pila sin destruirla.
        /// </summary>
        public static void MostrarPila(Stack<int> pila)
        {
            // ToArray() crea una copia en un array, que se puede imprimir sin alterar la pila.
            // El orden se ve "inverso" porque muestra desde el fondo hasta la cima.
            Console.WriteLine($"(Fondo) [ {string.Join(", ", pila.ToArray())} ] (Cima)");
        }
    }
}
