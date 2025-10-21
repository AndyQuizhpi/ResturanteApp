using System;

namespace Dominio
{
    public sealed class Mesa
    {
        public int IdMesa { get; }
        public int Numero { get; }
        public int Capacidad { get; }
        public EstadoMesa Estado { get; private set; }

        // 🔹 Constructor por defecto
        public Mesa() : this(1, 1, 2) { }

        // 🔹 Constructor sobrecargado (solo número y capacidad)
        public Mesa(int numero, int capacidad) : this(numero, numero, capacidad) { }

        // 🔹 Constructor principal
        public Mesa(int idMesa, int numero, int capacidad)
        {
            if (idMesa <= 0) throw new ArgumentOutOfRangeException(nameof(idMesa));
            if (numero <= 0) throw new ArgumentOutOfRangeException(nameof(numero));
            if (capacidad <= 0) throw new ArgumentOutOfRangeException(nameof(capacidad));

            IdMesa = idMesa;
            Numero = numero;
            Capacidad = capacidad;
            Estado = EstadoMesa.Libre;
        }

        // 🔹 Métodos públicos
        public void ocupar()
        {
            if (Estado == EstadoMesa.Libre)
                Estado = EstadoMesa.Ocupada;
        }

        public void liberar()
        {
            if (Estado == EstadoMesa.Ocupada)
                Estado = EstadoMesa.Libre;
        }

        public void inactivar() => Estado = EstadoMesa.Inactiva;

        // 🔹 Sobrescritura de ToString()
        public override string ToString()
            => $"Mesa #{Numero} | Capacidad: {Capacidad} | Estado: {Estado}";
    }
}
