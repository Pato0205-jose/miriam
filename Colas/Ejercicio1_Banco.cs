
using System;
using System.Collections.Generic;

namespace EstructurasDeDatosU2.Colas
{
    public class Ejercicio1_Banco
    {
        // La cola donde se almacenarán los clientes en espera.
        private static Queue<Cliente> filaDeClientes = new Queue<Cliente>();
        // Un contador para asignar turnos automáticamente.
        private static int proximoTurno = 1;

        public static void Ejecutar()
        {
            bool salir = false;
            while (!salir)
            {
                Console.Clear();
                Console.WriteLine("--- SIMULADOR DE VENTANILLA DE BANCO ---");
                MostrarFilaEspera(); // Muestra el estado actual de la fila en cada menú.
                Console.WriteLine("\n--- MENÚ ---");
                Console.WriteLine("1. Agregar Cliente a la Fila");
                Console.WriteLine("2. Atender Próximo Cliente");
                Console.WriteLine("3. Salir");
                Console.Write("Seleccione una opción: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        AgregarCliente();
                        break;
                    case "2":
                        AtenderCliente();
                        break;
                    case "3":
                        salir = true;
                        Console.WriteLine("\nCerrando la ventanilla. ¡Hasta luego!");
                        break;
                    default:
                        Console.WriteLine("\nOpción no válida. Intente de nuevo.");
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
        /// Pide los datos de un nuevo cliente y lo añade al final de la cola.
        /// </summary>
        private static void AgregarCliente()
        {
            Console.WriteLine("\n--- Agregar Nuevo Cliente ---");
            Console.Write("Nombre del cliente: ");
            string nombre = Console.ReadLine();

            Console.Write("Tipo de movimiento (Depósito, Retiro, Consulta, etc.): ");
            string tipoMovimiento = Console.ReadLine();

            // Validación básica para asegurar que los campos no estén vacíos.
            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(tipoMovimiento))
            {
                Console.WriteLine("\nError: El nombre y el tipo de movimiento no pueden estar vacíos.");
                return;
            }

            // Se crea el nuevo cliente. El turno y la hora se asignan automáticamente.
            Cliente nuevoCliente = new Cliente(proximoTurno, nombre, tipoMovimiento);
            
            // Enqueue: El método para agregar un elemento al final de la cola.
            filaDeClientes.Enqueue(nuevoCliente);

            Console.WriteLine($"\nCliente agregado exitosamente: {nuevoCliente}");
            proximoTurno++; // Se incrementa el contador de turnos para el siguiente cliente.
        }

        /// <summary>
        /// Atiende al primer cliente de la fila, lo saca y calcula su tiempo de espera.
        /// </summary>
        private static void AtenderCliente()
        {
            Console.WriteLine("\n--- Atender Próximo Cliente ---");

            // Validación: Verificar si hay alguien en la fila.
            if (filaDeClientes.Count == 0)
            {
                Console.WriteLine("No hay clientes en la fila para atender.");
                return;
            }

            // Dequeue: El método para sacar al primer elemento de la cola.
            Cliente clienteAtendido = filaDeClientes.Dequeue();

            // Calcular el tiempo de espera.
            TimeSpan tiempoEspera = DateTime.Now - clienteAtendido.HoraLlegada;

            Console.WriteLine("Cliente atendido:");
            Console.WriteLine(clienteAtendido.ToString());
            Console.WriteLine($"Tiempo de espera: {tiempoEspera.Minutes} minutos y {tiempoEspera.Seconds} segundos.");
        }

        /// <summary>
        /// Muestra todos los clientes actualmente en la fila sin modificarla.
        /// </summary>
        private static void MostrarFilaEspera()
        {
            Console.WriteLine("\n--- Fila de Espera Actual ---");
            if (filaDeClientes.Count == 0)
            {
                Console.WriteLine("La fila está vacía.");
            }
            else
            {
                // Un foreach en una cola la recorre desde el primero hasta el último sin sacar elementos.
                foreach (Cliente cliente in filaDeClientes)
                {
                    Console.WriteLine($"-> {cliente}");
                }
            }
        }
    }
}
