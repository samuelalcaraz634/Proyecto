using System.ComponentModel.DataAnnotations.Schema;

namespace lib_servicios.modelos
{
    public class Auditorias
    {
        public int Id { get; set; }
        public int RegistroId { get; set; }
        public string? Entidad { get; set; }

        public string? Descripcion { get; set; }

        public DateTime Fecha { get; set; }

        public int Usuario { get; set; }
    }
}
