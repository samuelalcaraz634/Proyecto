using lib_servicios.modelos;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace lib_servicios.modelos
{
    public class Estudios
    {
        public int Id { get; set; }

        public int Candidato { get; set; }

        public string? Institucion { get; set; }

        public string? Titulo { get; set; }

        public DateTime? FechaGraduacion { get; set; }

        [ForeignKey("Candidato")] public Candidatos? Candidatos { get; set; }
    }
}
