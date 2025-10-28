
using System;
using System.Collections.Generic;
using System.Threading;

namespace EstructurasDeDatosU2.Colas
{
    /// <summary>
    /// Representa un coche en la línea de pintura.
    /// </summary>
    public class Coche
    {
        public int Id { get; private set; }
        public string Color { get; private set; }
        public string Estado { get; set; } // "En Fila" o "Pintado"

        public Coche(int id, string color)
        {
            Id = id;
            Color = color;
            Estado = "En Fila";
        }

        public override string ToString()
        {
            return $"[Coche #{Id} | Color: {Color} | Estado: {Estado}]";
        }
    }

    public class Ejercicio2_JuegoCoches
    {
        public static void Ejecutar()
        {
            // --- INICIALIZACIÓN ---
            Queue<Coche> lineaDePintura = new Queue<Coche>();
            Random random = new Random();
            List<string> coloresPosibles = new List<string> { "Rojo", "Azul", "Verde", "Negro", "Blanco", "Plata" };
            int proximoIdCoche = 1;

            Console.WriteLine("--- EJERCICIO 2 DE COLAS: JUEGO DE PINTAR COCHES ---");
            Console.WriteLine("La simulación comenzará en 3 segundos...");
            Thread.Sleep(3000);

            // --- BUCLE DE SIMULACIÓN ---
            // El juego termina cuando hay 5 coches en la fila.
            while (lineaDePintura.Count < 5)
            {
                Console.Clear();
                Console.WriteLine("--- LÍNEA DE PINTURA EN TIEMPO REAL ---");

                // 1. Pintar el primer coche de la fila, si existe.
                if (lineaDePintura.Count > 0)
                {
                    // Peek() nos permite ver el primer elemento sin sacarlo de la cola.
                    Coche cocheEnFrente = lineaDePintura.Peek();
                    cocheEnFrente.Estado = "Pintado";
                }

                // 2. Llega un nuevo coche.
                string colorAleatorio = coloresPosibles[random.Next(coloresPosibles.Count)];
                Coche nuevoCoche = new Coche(proximoIdCoche++, colorAleatorio);
                Console.WriteLine($"\n>> ¡Ha llegado un nuevo coche: Coche #{nuevoCoche.Id} de color {nuevoCoche.Color}! <<");

                // 3. El nuevo coche se forma al final de la cola.
                lineaDePintura.Enqueue(nuevoCoche);

                // 4. Mostrar el estado actual de la línea.
                MostrarFila(lineaDePintura);

                // 5. Simular el paso del tiempo.
                Thread.Sleep(2000); // Pausa de 2 segundos.
            }

            // --- FIN DE LA SIMULACIÓN ---
            Console.WriteLine("\n--------------------------------------------");
            Console.WriteLine("¡La línea de pintura está llena! El juego ha terminado.");
            Console.WriteLine("Estado final de la línea:");
            MostrarFila(lineaDePintura);
            Console.WriteLine("--------------------------------------------");

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }

        /// <summary>
        /// Muestra el estado actual de la cola de coches.
        /// </summary>
        private static void MostrarFila(Queue<Coche> fila)
        {
            Console.WriteLine("\n--- Estado de la Fila ---");
            if (fila.Count == 0)
            {
                Console.WriteLine("La línea de pintura está vacía.");
                return;
            }

            int i = 1;
            foreach (var coche in fila)
            {
                string indicador = (i == 1) ? "<- (SIENDO PINTADO)" : "";
                Console.WriteLine($"{i}. {coche} {indicador}");
                i++;
            }
        }
    }
}
