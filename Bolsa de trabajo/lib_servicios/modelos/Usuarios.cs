using System.ComponentModel.DataAnnotations.Schema;

namespace lib_servicios.modelos
{
    public class Usuarios
    {
        public int Id { get; set; }

        public string? Usuario { get; set; }

        public string? Clave { get; set; }
        public int Rol { get; set; }

        public string? Estado { get; set; }

        [ForeignKey("Rol")] public Roles? _Rol { get; set; }
    }
}
