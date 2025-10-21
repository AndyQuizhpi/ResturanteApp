using System;
using Dominio;
using Xunit;

namespace Pruebas
{
    public class PagosYFacturasTests
    {
        [Fact]
        public void ProcesarPagoYFacturar_GeneraFacturaConImpuesto()
        {
            var rest = new Restaurante();

            var mesa = new Mesa(1, 1, 4);
            rest.AgregarMesa(mesa);

            var cliente = new Cliente(1, "Luis", "", "", true);
            var fecha = DateTime.Today.AddHours(19);

            var reserva = rest.CrearReserva(1, fecha, 2, 1, cliente);
            reserva.confirmar();

            var pedido = rest.CrearPedidoEnLocal(10, DateTime.Now, cliente, 20.00m, reserva);
            pedido.enviarACocina(); pedido.marcarListo(); pedido.entregar();

            var pago = rest.CrearPago(100, MetodoPago.Tarjeta, 20.00m, pedido, 0m);

            var factura = rest.ProcesarPagoYFacturar(pago, "F-00099");

            Assert.NotNull(factura);
            Assert.Equal("F-00099", factura.Numero);
            Assert.Equal(20.00m, factura.Subtotal);
            Assert.Equal(2.40m, factura.Impuestos);   // 12% de 20.00
            Assert.Equal(22.40m, factura.Total);
        }

        [Fact]
        public void Pago_ProcesarYReversar_CambiaEstados()
        {
            var cliente = new Cliente(1, "Ana", "", "", false);
            var pedido = new Pedido(1, TipoPedido.Delivery, DateTime.Now, cliente, 10m, null);
            var pago = new Pago(1, MetodoPago.Efectivo, 10m, pedido);

            Assert.True(pago.procesar());
            Assert.Equal(EstadoPago.Aprobado, pago.Estado);

            Assert.True(pago.reversar());
            Assert.Equal(EstadoPago.Reversado, pago.Estado);
        }
    }
}
