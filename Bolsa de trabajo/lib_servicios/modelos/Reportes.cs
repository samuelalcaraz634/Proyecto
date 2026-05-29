using Microsoft.EntityFrameworkCore.Metadata.Internal;
using lib_servicios.modelos;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace lib_servicios.modelos
{
    public class Reportes
    {
        public int Id { get; set; }

        public int Usuario { get; set; }

        public string? TipoReporte { get; set; }

        public DateTime FechaGeneracion { get; set; }

        public string? Descripcion { get; set; }

        [ForeignKey("Usuario")] public Usuarios? _Usuario { get; set; }
    }
}
