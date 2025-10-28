
using System;

namespace EstructurasDeDatosU2.Colas
{
    /// <summary>
    /// Representa a un cliente en la fila del banco.
    /// </summary>
    public class Cliente
    {
        public int Turno { get; private set; }
        public string Nombre { get; private set; }
        public string TipoMovimiento { get; private set; }
        public DateTime HoraLlegada { get; private set; }

        /// <summary>
        /// Constructor para crear un nuevo cliente.
        /// </summary>
        public Cliente(int turno, string nombre, string tipoMovimiento)
        {
            Turno = turno;
            Nombre = nombre;
            TipoMovimiento = tipoMovimiento;
            HoraLlegada = DateTime.Now; // La hora se asigna automáticamente al crear el cliente.
        }

        /// <summary>
        /// Devuelve una representación en string del cliente para mostrarla fácilmente.
        /// </summary>
        public override string ToString()
        {
            return $"Turno: {Turno} | Nombre: {Nombre} | Movimiento: {TipoMovimiento} | Llegada: {HoraLlegada:HH:mm:ss}";
        }
    }
}
