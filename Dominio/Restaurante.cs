using System;
using System.Collections.Generic;
using System.Linq;

namespace Dominio
{
    public sealed class Restaurante
    {
        // Colecciones genéricas
        public Dictionary<int, Mesa> Mesas { get; } = new();
        public List<Reserva> Reservas { get; } = new();
        public List<Pedido> Pedidos { get; } = new();
        public List<Pago> Pagos { get; } = new();
        public List<Factura> Facturas { get; } = new();

        // ─────────────────────────────────────────────────────────────────────
        // Constructores
        // ─────────────────────────────────────────────────────────────────────
        public Restaurante() { }

        // Sobrecargado: crea con un conjunto inicial de mesas
        public Restaurante(IEnumerable<Mesa> mesasIniciales)
        {
            if (mesasIniciales is null) return;
            foreach (var m in mesasIniciales)
                AgregarMesa(m);
        }

        // ─────────────────────────────────────────────────────────────────────
        // Mesas
        // ─────────────────────────────────────────────────────────────────────
        public void AgregarMesa(Mesa mesa)
        {
            if (mesa is null) throw new ArgumentNullException(nameof(mesa));
            if (Mesas.ContainsKey(mesa.Numero)) throw new InvalidOperationException("Ya existe una mesa con ese número.");
            Mesas.Add(mesa.Numero, mesa);
        }

        public Mesa ObtenerMesa(int numeroMesa)
        {
            if (!Mesas.TryGetValue(numeroMesa, out var mesa))
                throw new KeyNotFoundException("Mesa no encontrada.");
            return mesa;
        }

        // LINQ: mesas disponibles en fecha/hora exacta (no considera rangos)
        public IEnumerable<Mesa> MesasDisponibles(DateTime fechaHora)
            => Mesas.Values
                    .Where(m => m.Estado != EstadoMesa.Inactiva
                                && !Reservas.Any(r => r.Mesa.Numero == m.Numero
                                                   && r.FechaHora == fechaHora
                                                   && r.Estado != EstadoReserva.Cancelada))
                    .OrderBy(m => m.Numero);

        // ─────────────────────────────────────────────────────────────────────
        // Reservas
        // ─────────────────────────────────────────────────────────────────────
        // Principal
        public Reserva CrearReserva(int idReserva, DateTime fechaHora, int numPersonas, int numeroMesa, Cliente cliente)
        {
            var mesa = ObtenerMesa(numeroMesa);

            // Valida ocupación exacta
            bool ocupada = Reservas.Any(r => r.Mesa.Numero == numeroMesa
                                          && r.FechaHora == fechaHora
                                          && r.Estado != EstadoReserva.Cancelada);
            if (ocupada) throw new InvalidOperationException("La mesa ya está reservada para ese horario.");

            var reserva = new Reserva(idReserva, fechaHora, numPersonas, mesa, cliente);
            Reservas.Add(reserva);
            return reserva;
        }

        // Sobrecargada (ID autogenerado)
        public Reserva CrearReserva(DateTime fechaHora, int numPersonas, int numeroMesa, Cliente cliente)
            => CrearReserva(new Random().Next(1, 1_000_000), fechaHora, numPersonas, numeroMesa, cliente);

        public bool CancelarReserva(int idReserva)
        {
            var r = Reservas.FirstOrDefault(x => x.IdReserva == idReserva);
            if (r is null) return false;
            r.cancelar();
            return true;
        }

        // LINQ: reservas por día
        public IEnumerable<Reserva> ObtenerReservasPorFecha(DateTime fecha)
            => Reservas.Where(r => r.FechaHora.Date == fecha.Date)
                       .OrderBy(r => r.FechaHora);

        // ─────────────────────────────────────────────────────────────────────
        // Pedidos
        // ─────────────────────────────────────────────────────────────────────
        // En local (requiere reserva)
        public Pedido CrearPedidoEnLocal(int idPedido, DateTime fechaHora, Cliente cliente, decimal total, Reserva reserva)
        {
            var p = new Pedido(idPedido, TipoPedido.EnLocal, fechaHora, cliente, total, reserva);
            Pedidos.Add(p);
            return p;
        }

        // Delivery (opcionalmente con envío)
        public Pedido CrearPedidoDelivery(int idPedido, DateTime fechaHora, Cliente cliente, decimal total, Envio? envio = null)
        {
            var p = new Pedido(idPedido, TipoPedido.Delivery, fechaHora, cliente, total, null);
            if (envio != null) p.setEnvio(envio);
            Pedidos.Add(p);
            return p;
        }

        // Sobrecargado simple para delivery
        public Pedido CrearPedidoDelivery(DateTime fechaHora, Cliente cliente, decimal total)
            => CrearPedidoDelivery(new Random().Next(1, 1_000_000), fechaHora, cliente, total, null);

        // LINQ: pedidos por cliente
        public IEnumerable<Pedido> ObtenerPedidosPorCliente(int idCliente)
            => Pedidos.Where(p => p.Cliente.Id == idCliente)
                      .OrderByDescending(p => p.FechaHora);

        // ─────────────────────────────────────────────────────────────────────
        // Pagos y facturas
        // ─────────────────────────────────────────────────────────────────────
        public Pago CrearPago(int idPago, MetodoPago metodo, decimal monto, Pedido pedido, decimal propina = 0m)
        {
            var pago = new Pago(idPago, metodo, monto, pedido, propina);
            Pagos.Add(pago);
            return pago;
        }

        // Procesa pago y emite factura (flujo típico)
        public Factura ProcesarPagoYFacturar(Pago pago, string numeroFactura)
        {
            if (pago is null) throw new ArgumentNullException(nameof(pago));
            if (string.IsNullOrWhiteSpace(numeroFactura)) throw new ArgumentException("Número de factura requerido.", nameof(numeroFactura));

            var ok = pago.procesar();
            if (!ok) throw new InvalidOperationException("No se pudo procesar el pago.");

            // impuestos simples 12% para demo
            var subtotal = pago.Monto;
            var impuestos = decimal.Round(subtotal * 0.12m, 2);
            var factura = new Factura(new Random().Next(1, 1_000_000), numeroFactura, DateTime.Now, subtotal, impuestos, pago);
            Facturas.Add(factura);
            return factura;
        }

        // LINQ: total facturado en un día
        public decimal TotalFacturadoPorDia(DateTime fecha)
            => Facturas.Where(f => f.FechaHora.Date == fecha.Date)
                       .Sum(f => f.Total);

        // LINQ: top N mesas por uso (por cantidad de reservas)
        public IEnumerable<(int NumeroMesa, int CantReservas)> TopMesasPorUso(int topN = 3)
            => Reservas.GroupBy(r => r.Mesa.Numero)
                       .Select(g => (NumeroMesa: g.Key, CantReservas: g.Count()))
                       .OrderByDescending(x => x.CantReservas)
                       .Take(topN);

        // ─────────────────────────────────────────────────────────────────────
        // Utilidades
        // ─────────────────────────────────────────────────────────────────────
        public override string ToString()
        {
            return $"Restaurante | Mesas:{Mesas.Count} Reservas:{Reservas.Count} Pedidos:{Pedidos.Count} Pagos:{Pagos.Count} Facturas:{Facturas.Count}";
        }
    }
}
