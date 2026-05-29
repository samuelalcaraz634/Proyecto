using Microsoft.EntityFrameworkCore.Metadata.Internal;
using lib_servicios.modelos;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace lib_servicios.modelos
{
    public class HojasdeVida
    {
        public int Id { get; set; }

        public int Candidato { get; set; }

        public string? Perfil { get; set; }

        public string? Experiencia { get; set; }

        public string? Estudios { get; set; }

        public DateTime FechaRegistro { get; set; }

        [ForeignKey("Candidato")] public Candidatos? _Candidato { get; set; }
    }

}
