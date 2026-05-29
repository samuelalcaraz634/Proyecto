using Microsoft.EntityFrameworkCore.Metadata.Internal;
using lib_servicios.modelos;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace lib_servicios.modelos
{
    public class CandidatoIdiomas
    {
        public int Id { get; set; }

        public int Candidato { get; set; }

        public int Idioma { get; set; }

        [ForeignKey("Candidato")] public Candidatos? _Candidato { get; set; }

        [ForeignKey("Idioma")] public Idiomas? _Idioma { get; set; }
    }
}
