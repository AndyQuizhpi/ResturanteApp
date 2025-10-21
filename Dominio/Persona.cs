using System;

namespace Dominio
{
    public abstract class Persona
    {
        public int Id { get; }
        public string Nombre { get; }

        public abstract string Rol { get; }

        // 👇 Este es el constructor por defecto (sin parámetros)
        protected Persona() : this(1, "SinNombre") { }

        // 👇 Este es el constructor sobrecargado (con parámetros)
        protected Persona(int id, string nombre)
        {
            if (id <= 0) throw new ArgumentOutOfRangeException(nameof(id));
            if (string.IsNullOrWhiteSpace(nombre)) throw new ArgumentException("Nombre requerido", nameof(nombre));
            Id = id;
            Nombre = nombre.Trim();
        }

        public virtual decimal CalcularDescuento(decimal total) => 0m;

        public override string ToString() => $"{Rol}: {Nombre} (Id: {Id})";
    }
}
