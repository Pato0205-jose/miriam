
using System;

namespace EstructurasDeDatosU2.Colas
{
    /// <summary>
    /// Representa un automóvil en el estacionamiento.
    /// </summary>
    public class Auto
    {
        public string Placas { get; private set; }
        public string Propietario { get; private set; }
        public DateTime HoraEntrada { get; private set; }

        public Auto(string placas, string propietario)
        {
            Placas = placas;
            Propietario = propietario;
            HoraEntrada = DateTime.Now; // Se asigna la hora actual al momento de la creación.
        }

        public override string ToString()
        {
            return $"Placas: {Placas} | Propietario: {Propietario} | Entrada: {HoraEntrada:HH:mm:ss}";
        }
    }
}
