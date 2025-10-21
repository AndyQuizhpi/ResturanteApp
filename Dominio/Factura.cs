using System;

namespace Dominio
{
    public sealed class Factura
    {
        public int IdFactura { get; }
        public string Numero { get; }
        public DateTime FechaHora { get; }
        public decimal Subtotal { get; }
        public decimal Impuestos { get; }
        public decimal Total { get; }

        public Pago PagoOrigen { get; }

        // 🔹 Constructor por defecto
        public Factura() : this(1, "F-0001", DateTime.Now, 0m, 0m, new Pago()) { }

        // 🔹 Constructor sobrecargado (sin ID)
        public Factura(string numero, decimal subtotal, decimal impuestos, Pago pagoOrigen)
            : this(new Random().Next(1, 1_000_000), numero, DateTime.Now, subtotal, impuestos, pagoOrigen) { }

        // 🔹 Constructor principal
        public Factura(int idFactura, string numero, DateTime fechaHora, decimal subtotal, decimal impuestos, Pago pagoOrigen)
        {
            if (idFactura <= 0) throw new ArgumentOutOfRangeException(nameof(idFactura));
            if (string.IsNullOrWhiteSpace(numero)) throw new ArgumentException("Número requerido", nameof(numero));
            if (subtotal < 0 || impuestos < 0) throw new ArgumentOutOfRangeException("Valores no pueden ser negativos");
            if (pagoOrigen is null) throw new ArgumentNullException(nameof(pagoOrigen));

            IdFactura = idFactura;
            Numero = numero.Trim();
            FechaHora = fechaHora;
            Subtotal = decimal.Round(subtotal, 2);
            Impuestos = decimal.Round(impuestos, 2);
            Total = decimal.Round(Subtotal + Impuestos, 2);
            PagoOrigen = pagoOrigen;
        }

        // 🔹 Método simulado (generar PDF)
        public void generarPDF()
        {
            // Simulación: aquí iría la lógica de exportar PDF.
            // Para el proyecto basta con declarar el método.
        }

        // 🔹 ToString() para mostrar la factura en consola
        public override string ToString()
        {
            return $"Factura #{Numero} | Total: ${Total} | Fecha: {FechaHora:dd/MM/yyyy HH:mm}";
        }
    }
}
