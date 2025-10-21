using System;

namespace Dominio
{
    public sealed class Pago : IPagoProcesable
    {
        public int IdPago { get; }
        public MetodoPago Metodo { get; }
        public decimal Monto { get; }
        public decimal Propina { get; }
        public EstadoPago Estado { get; private set; }

        public Pedido Pedido { get; }

        // 🔹 Constructor por defecto
        public Pago() : this(1, MetodoPago.Efectivo, 0m, new Pedido(), 0m) { }

        // 🔹 Constructor sobrecargado (sin propina explícita)
        public Pago(int idPago, MetodoPago metodo, decimal monto, Pedido pedido)
            : this(idPago, metodo, monto, pedido, 0m) { }

        // 🔹 Constructor principal
        public Pago(int idPago, MetodoPago metodo, decimal monto, Pedido pedido, decimal propina = 0m)
        {
            if (idPago <= 0) throw new ArgumentOutOfRangeException(nameof(idPago));
            if (monto < 0) throw new ArgumentOutOfRangeException(nameof(monto));
            if (propina < 0) throw new ArgumentOutOfRangeException(nameof(propina));
            Pedido = pedido ?? throw new ArgumentNullException(nameof(pedido));

            IdPago = idPago;
            Metodo = metodo;
            Monto = decimal.Round(monto, 2);
            Propina = decimal.Round(propina, 2);
            Estado = EstadoPago.Pendiente;
        }

        // 🔹 Implementación de la interfaz IPagoProcesable
        public bool procesar()
        {
            if (Estado != EstadoPago.Pendiente) return false;
            // simulación de proceso exitoso
            Estado = EstadoPago.Aprobado;
            return true;
        }

        public bool reversar()
        {
            if (Estado != EstadoPago.Aprobado) return false;
            Estado = EstadoPago.Reversado;
            return true;
        }

        // 🔹 Método extra (opcional) para mostrar datos del pago
        public override string ToString()
        {
            return $"Pago #{IdPago} | Método: {Metodo} | Monto: ${Monto} | Propina: ${Propina} | Estado: {Estado}";
        }
    }
}
