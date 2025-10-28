
using System;
using System.Collections.Generic;

namespace EstructurasDeDatosU2.Colas
{
    public class Ejercicio3_Estacionamiento
    {
        // La cola que representa los autos en el estacionamiento.
        private static Queue<Auto> estacionamiento = new Queue<Auto>();
        // Constante para el costo, fácil de modificar si cambia la tarifa.
        private const double CostoPorSegundo = 2.0;

        public static void Ejecutar()
        {
            bool salir = false;
            while (!salir)
            {
                Console.Clear();
                Console.WriteLine("--- SISTEMA DE GESTIÓN DE ESTACIONAMIENTO ---");
                MostrarEstacionados();
                Console.WriteLine("\n--- MENÚ ---");
                Console.WriteLine("1. Registrar Entrada de Auto");
                Console.WriteLine("2. Registrar Salida de Auto");
                Console.WriteLine("3. Salir");
                Console.Write("Seleccione una opción: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        RegistrarEntrada();
                        break;
                    case "2":
                        RegistrarSalida();
                        break;
                    case "3":
                        salir = true;
                        Console.WriteLine("\nCerrando el sistema...");
                        break;
                    default:
                        Console.WriteLine("\nOpción no válida.");
                        break;
                }

                if (!salir)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                }
            }
        }

        /// <summary>
        /// Registra un nuevo auto en el estacionamiento (lo encola).
        /// </summary>
        private static void RegistrarEntrada()
        {
            Console.WriteLine("\n--- Registrar Entrada ---");
            Console.Write("Placas del auto: ");
            string placas = Console.ReadLine();
            Console.Write("Nombre del propietario: ");
            string propietario = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(placas) || string.IsNullOrWhiteSpace(propietario))
            {
                Console.WriteLine("\nError: Placas y propietario no pueden estar vacíos.");
                return;
            }

            Auto nuevoAuto = new Auto(placas, propietario);
            estacionamiento.Enqueue(nuevoAuto);

            Console.WriteLine("\n¡Auto registrado exitosamente!");
            Console.WriteLine(nuevoAuto);
        }

        /// <summary>
        /// Saca al primer auto de la cola, calcula el costo y muestra un recibo.
        /// </summary>
        private static void RegistrarSalida()
        {
            Console.WriteLine("\n--- Registrar Salida ---");

            if (estacionamiento.Count == 0)
            {
                Console.WriteLine("El estacionamiento está vacío. No hay autos para retirar.");
                return;
            }

            // Dequeue saca al primer auto que entró.
            Auto autoSaliente = estacionamiento.Dequeue();
            DateTime horaSalida = DateTime.Now;

            // Cálculos de tiempo y costo
            TimeSpan tiempoEstacionado = horaSalida - autoSaliente.HoraEntrada;
            double costoTotal = tiempoEstacionado.TotalSeconds * CostoPorSegundo;

            // Mostrar el recibo completo
            Console.WriteLine("\n--- RECIBO DE SALIDA ---");
            Console.WriteLine($"Propietario:      {autoSaliente.Propietario}");
            Console.WriteLine($"Placas:           {autoSaliente.Placas}");
            Console.WriteLine("----------------------------------");
            Console.WriteLine($"Hora de Entrada:    {autoSaliente.HoraEntrada:HH:mm:ss}");
            Console.WriteLine($"Hora de Salida:     {horaSalida:HH:mm:ss}");
            Console.WriteLine($"Tiempo Total:       {tiempoEstacionado.Hours}h {tiempoEstacionado.Minutes}m {tiempoEstacionado.Seconds}s");
            Console.WriteLine("----------------------------------");
            Console.WriteLine($"Costo por Segundo:  ${CostoPorSegundo:F2}");
            Console.WriteLine($"COSTO TOTAL:        ${costoTotal:F2}");
            Console.WriteLine("----------------------------------");
        }

        /// <summary>
        /// Muestra todos los autos actualmente en el estacionamiento.
        /// </summary>
        private static void MostrarEstacionados()
        {
            Console.WriteLine("\n--- Autos Actualmente Estacionados ---");
            if (estacionamiento.Count == 0)
            {
                Console.WriteLine("El estacionamiento está vacío.");
            }
            else
            {
                Console.WriteLine("(Primero en entrar)");
                foreach (var auto in estacionamiento)
                {
                    Console.WriteLine($"  -> {auto}");
                }
                Console.WriteLine("(Último en entrar)");
            }
        }
    }
}
