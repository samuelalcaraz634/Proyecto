using lib_servicios.modelos;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace lib_servicios.modelos
{
    public class CandidatoHabilidades
    {
        public int Id { get; set; }

        public int Candidato { get; set; }

        public int Habilidad { get; set; }

        public string? Nivel { get; set; }

        [ForeignKey("Candidato")] public Candidatos? _Candidato { get; set; }

        [ForeignKey("Habilidad")] public Habilidades? _Habilidad { get; set; }
    }
}
