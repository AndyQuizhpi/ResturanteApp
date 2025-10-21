using System;

namespace Dominio
{
    public sealed class Reserva
    {
        public int IdReserva { get; }
        public DateTime FechaHora { get; }
        public int NumPersonas { get; }
        public EstadoReserva Estado { get; private set; }
        public Mesa Mesa { get; }
        public Cliente Cliente { get; }

        // 🔹 Constructor por defecto
        public Reserva() : this(1, DateTime.Now, 1, new Mesa(), new Cliente()) { }

        // 🔹 Constructor sobrecargado (sin id, se genera aleatorio)
        public Reserva(DateTime fechaHora, int numPersonas, Mesa mesa, Cliente cliente)
            : this(new Random().Next(1, 1_000_000), fechaHora, numPersonas, mesa, cliente) { }

        // 🔹 Constructor principal
        public Reserva(int idReserva, DateTime fechaHora, int numPersonas, Mesa mesa, Cliente cliente)
        {
            if (idReserva <= 0) throw new ArgumentOutOfRangeException(nameof(idReserva));
            if (numPersonas <= 0) throw new ArgumentOutOfRangeException(nameof(numPersonas));

            Mesa = mesa ?? throw new ArgumentNullException(nameof(mesa));
            Cliente = cliente ?? throw new ArgumentNullException(nameof(cliente));

            if (numPersonas > mesa.Capacidad)
                throw new InvalidOperationException("Excede la capacidad de la mesa.");

            if (mesa.Estado == EstadoMesa.Inactiva)
                throw new InvalidOperationException("La mesa está inactiva.");

            IdReserva = idReserva;
            FechaHora = fechaHora;
            NumPersonas = numPersonas;
            Estado = EstadoReserva.Pendiente;
        }

        // 🔹 Métodos públicos
        public void confirmar()
        {
            if (Estado == EstadoReserva.Pendiente)
                Estado = EstadoReserva.Confirmada;
        }

        public void cancelar()
        {
            if (Estado != EstadoReserva.Cancelada)
                Estado = EstadoReserva.Cancelada;
        }

        // 🔹 Sobrescritura ToString() (útil para mostrar reservas)
        public override string ToString()
        {
            return $"Reserva #{IdReserva} | Cliente: {Cliente.Nombre} | Mesa: {Mesa.Numero} | Estado: {Estado}";
        }
    }
}
