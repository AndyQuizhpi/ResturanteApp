namespace Dominio
{
    public sealed class Cliente : Persona
    {
        public string Telefono { get; }
        public string Email { get; }
        public bool EsFrecuente { get; }

        public override string Rol => "Cliente";

        // 🔹 Constructor por defecto
        public Cliente() : this(1, "Anónimo", "", "", false) { }

        // 🔹 Constructor sobrecargado (solo id y nombre)
        public Cliente(int id, string nombre) : this(id, nombre, "", "", false) { }

        // 🔹 Constructor principal
        public Cliente(int id, string nombre, string telefono, string email, bool esFrecuente = false)
            : base(id, nombre)
        {
            Telefono = telefono ?? "";
            Email = email ?? "";
            EsFrecuente = esFrecuente;
        }

        // 🔹 Método sobrescrito (override) para aplicar descuento
        public override decimal CalcularDescuento(decimal total)
            => EsFrecuente ? decimal.Round(total * 0.10m, 2) : 0m;

        // 🔹 Métodos simples simulados (por ahora sin lógica real)
        public void registrarReserva(Reserva r) { /* simulado */ }
        public void solicitarDelivery(Pedido p) { /* simulado */ }
    }
}
