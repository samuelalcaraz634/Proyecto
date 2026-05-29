using lib_servicios.modelos;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace lib_servicios.modelos
{
    public class Experiencias
    {
        public int Id { get; set; }

        public int Candidato { get; set; }

        public string? Empresa { get; set; }

        public string? Cargo { get; set; }

        public DateTime FechaInicio { get; set; }

        public DateTime? FechaFin { get; set; }

        [ForeignKey("Candidato")] public Candidatos? _Candidato { get; set; }
    }
}
