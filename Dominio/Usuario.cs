namespace Dominio
{
    public sealed class Usuario : Persona
    {
        public string UsuarioLogin { get; }
        public string HashPassword { get; private set; }
        public bool Activo { get; private set; }
        public Rol RolUsuario { get; private set; }

        public override string Rol => "Usuario";

        // 🔹 Constructor por defecto
        public Usuario()
            : this(1, "Usuario Genérico", "user", "hash", global::Dominio.Rol.Mesero, true) { }

        // 🔹 Constructor sobrecargado (solo id, nombre y usuario)
        public Usuario(int id, string nombre, string usuarioLogin)
            : this(id, nombre, usuarioLogin, "hash", global::Dominio.Rol.Mesero, true) { }

        // 🔹 Constructor principal
        public Usuario(int id, string nombre, string usuarioLogin, string hashPassword, Rol rol, bool activo = true)
            : base(id, nombre)
        {
            UsuarioLogin = usuarioLogin ?? "";
            HashPassword = hashPassword ?? "";
            RolUsuario = rol;
            Activo = activo;
        }

        // 🔹 Método de login
        public bool login(string u, string p)
        {
            if (!Activo) return false;
            // Simulación simple
            return UsuarioLogin == (u ?? "") && !string.IsNullOrWhiteSpace(p);
        }

        // 🔹 Métodos públicos
        public void asignarRol(Rol rol) => RolUsuario = rol;
        public void desactivar() => Activo = false;
        public void reactivar() => Activo = true;
    }
}
