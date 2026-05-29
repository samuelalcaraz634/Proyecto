using Microsoft.EntityFrameworkCore.Metadata.Internal;
using lib_servicios.modelos;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace lib_servicios.modelos
{
    public class Certificaciones
    {
        public int Id { get; set; }

        public int Candidato { get; set; }

        public string? Nombre { get; set; }

        public string? Institucion { get; set; }

        public DateTime FechaCertificacion { get; set; }

        [ForeignKey("Candidato")] public Candidatos? _Candidato { get; set; }
    }
}
