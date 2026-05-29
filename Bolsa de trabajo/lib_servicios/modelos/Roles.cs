using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace lib_servicios.modelos
{
    public class Roles
    {
        public int Id { get; set; }
        public string? Nombre { get; set; }

        public string? Descripcion { get; set; }

        public string? Estado { get; set; }
        [NotMapped] public List<Usuarios>? Usuarios { get; set; }
    }
}
