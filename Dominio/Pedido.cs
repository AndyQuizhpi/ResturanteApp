using System;

namespace Dominio
{
    public sealed class Pedido
    {
        public int IdPedido { get; }
        public TipoPedido Tipo { get; }
        public DateTime FechaHora { get; }
        public EstadoPedido Estado { get; private set; }
        public decimal Total { get; private set; }

        public Cliente Cliente { get; }
        public Reserva? ReservaAsociada { get; }   // null si es delivery
        public Envio? Envio { get; private set; }  // null si es en local

        // 🔹 Constructor por defecto
        public Pedido() : this(1, TipoPedido.Delivery, DateTime.Now, new Cliente(), 0m, null) { }

        // 🔹 Constructor sobrecargado (rápido para delivery)
        public Pedido(int idPedido, DateTime fechaHora, Cliente cliente, decimal total)
            : this(idPedido, TipoPedido.Delivery, fechaHora, cliente, total, null) { }

        // 🔹 Constructor principal
        public Pedido(int idPedido, TipoPedido tipo, DateTime fechaHora, Cliente cliente, decimal total = 0m, Reserva? reserva = null)
        {
            if (idPedido <= 0) throw new ArgumentOutOfRangeException(nameof(idPedido));
            Cliente = cliente ?? throw new ArgumentNullException(nameof(cliente));

            if (tipo == TipoPedido.EnLocal && reserva is null)
                throw new ArgumentException("El pedido en local debe asociarse a una reserva.", nameof(reserva));

            IdPedido = idPedido;
            Tipo = tipo;
            FechaHora = fechaHora;
            Estado = EstadoPedido.Tomado;
            Total = total < 0 ? 0 : decimal.Round(total, 2);
            ReservaAsociada = reserva;
        }

        // 🔹 Métodos públicos
        public decimal calcularTotal() => Total;

        public void actualizarTotal(decimal nuevoTotal)
        {
            if (nuevoTotal < 0) throw new ArgumentOutOfRangeException(nameof(nuevoTotal));
            Total = decimal.Round(nuevoTotal, 2);
        }

        // 🔹 Sobrecarga de método (usa entero)
        public void actualizarTotal(int nuevoTotalEntero)
        {
            actualizarTotal((decimal)nuevoTotalEntero);
        }

        public void enviarACocina()
        {
            if (Estado == EstadoPedido.Tomado)
                Estado = EstadoPedido.EnPreparacion;
        }

        public void marcarListo()
        {
            if (Estado == EstadoPedido.EnPreparacion)
                Estado = EstadoPedido.Listo;
        }

        public void entregar()
        {
            if (Estado == EstadoPedido.Listo)
                Estado = EstadoPedido.Entregado;
        }

        public void cancelar()
        {
            if (Estado != EstadoPedido.Entregado)
                Estado = EstadoPedido.Cancelado;
        }

        public void setEnvio(Envio envio)
        {
            if (Tipo != TipoPedido.Delivery)
                throw new InvalidOperationException("Solo pedidos delivery usan envío.");

            Envio = envio ?? throw new ArgumentNullException(nameof(envio));
        }

        // 🔹 Sobrescritura ToString() para mostrar información
        public override string ToString()
        {
            return $"Pedido #{IdPedido} | Tipo: {Tipo} | Cliente: {Cliente.Nombre} | Total: ${Total} | Estado: {Estado}";
        }
    }
}
