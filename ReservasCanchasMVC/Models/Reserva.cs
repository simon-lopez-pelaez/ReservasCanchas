using System;

namespace ReservasCanchasMVC.Models
{
    public class Reserva
    {
        public int Id { get; set; }
        public string NombreCliente { get; set; } = string.Empty;
        public string TipoCancha { get; set; } = string.Empty;
        public DateTime FechaReserva { get; set; }
        public bool Confirmada { get; set; }
    }
}
