
using System;
using System.Collections.Generic;

namespace EstructurasDeDatosU2.Listas
{
    public class Ejercicio3_AprobadosReprobados
    {
        public static void Ejecutar()
        {
            // 1. Inicialización de las listas
            var todosLosAlumnos = new List<(string Nombre, double Calificacion)>();
            var alumnosAprobados = new List<(string Nombre, double Calificacion)>();
            var alumnosReprobados = new List<(string Nombre, double Calificacion)>();

            Console.WriteLine("--- EJERCICIO 3: ALUMNOS APROBADOS Y REPROBADOS ---");

            // 2. Proceso de captura de datos
            while (true)
            {
                Console.Write("\nIngrese el nombre del alumno (o presione Enter para finalizar): ");
                string nombre = Console.ReadLine();

                // Condición de parada
                if (string.IsNullOrWhiteSpace(nombre))
                {
                    break;
                }

                Console.Write($"Ingrese la calificación de {nombre}: ");
                string inputCalificacion = Console.ReadLine();

                // Validación de la calificación
                if (double.TryParse(inputCalificacion, out double calificacion) && calificacion >= 0 && calificacion <= 10)
                {
                    todosLosAlumnos.Add((nombre, calificacion));
                    Console.WriteLine("Alumno agregado.");
                }
                else
                {
                    Console.WriteLine("Error: La calificación debe ser un número entre 0 y 10.");
                }
            }

            // 3. Proceso de clasificación
            foreach (var alumno in todosLosAlumnos)
            {
                if (alumno.Calificacion >= 7.0)
                {
                    alumnosAprobados.Add(alumno);
                }
                else
                {
                    alumnosReprobados.Add(alumno);
                }
            }

            // 4. Salida de resultados
            Console.Clear();
            Console.WriteLine("\n--- RESULTADOS FINALES ---");

            Console.WriteLine("\n--- Alumnos Aprobados (Calificación >= 7.0) ---");
            if (alumnosAprobados.Count > 0)
            {
                foreach (var alumno in alumnosAprobados)
                {
                    Console.WriteLine($"- Nombre: {alumno.Nombre}, Calificación: {alumno.Calificacion}");
                }
            }
            else
            {
                Console.WriteLine("No hay alumnos aprobados.");
            }

            Console.WriteLine("\n--- Alumnos Reprobados (Calificación < 7.0) ---");
            if (alumnosReprobados.Count > 0)
            {
                foreach (var alumno in alumnosReprobados)
                {
                    Console.WriteLine($"- Nombre: {alumno.Nombre}, Calificación: {alumno.Calificacion}");
                }
            }
            else
            {
                Console.WriteLine("No hay alumnos reprobados.");
            }

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
