using lib_servicios.modelos;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace lib_servicios.modelos
{
    public class Notificaciones
    {
        public int Id { get; set; }

        public int Candidato { get; set; }

        public string? Mensaje { get; set; }

        public DateTime Fecha { get; set; }

        public string? Estado { get; set; }

        [ForeignKey("Candidato")]
        public Candidatos? _Candidato { get; set; }
    }

}
