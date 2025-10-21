using System;

namespace Dominio
{
    public sealed class Envio
    {
        public int IdEnvio { get; }
        public decimal CostoEnvio { get; }
        public string? Repartidor { get; private set; }
        public EstadoEnvio Estado { get; private set; }

        // 🔹 Constructor por defecto
        public Envio() : this(1, 0m) { }

        // 🔹 Constructor sobrecargado (solo costo)
        public Envio(decimal costoEnvio) : this(new Random().Next(1, 1_000_000), costoEnvio) { }

        // 🔹 Constructor principal
        public Envio(int idEnvio, decimal costoEnvio)
        {
            if (idEnvio <= 0) throw new ArgumentOutOfRangeException(nameof(idEnvio));
            if (costoEnvio < 0) throw new ArgumentOutOfRangeException(nameof(costoEnvio));

            IdEnvio = idEnvio;
            CostoEnvio = decimal.Round(costoEnvio, 2);
            Estado = EstadoEnvio.Asignado;
        }

        // 🔹 Métodos públicos
        public void asignarRepartidor(string nombre)
        {
            Repartidor = string.IsNullOrWhiteSpace(nombre) ? null : nombre.Trim();
            Estado = EstadoEnvio.Asignado;
        }

        // 🔹 Sobrecarga de método: sin parámetros (desasigna)
        public void asignarRepartidor()
        {
            Repartidor = null;
            Estado = EstadoEnvio.Asignado;
        }

        public void marcarEnRuta() => Estado = EstadoEnvio.EnRuta;
        public void marcarEntregado() => Estado = EstadoEnvio.Entregado;
        public void marcarFallido() => Estado = EstadoEnvio.Fallido;

        // 🔹 ToString para mostrar detalles del envío
        public override string ToString()
        {
            return $"Envío #{IdEnvio} | Repartidor: {(Repartidor ?? "No asignado")} | Costo: ${CostoEnvio} | Estado: {Estado}";
        }
    }
}
