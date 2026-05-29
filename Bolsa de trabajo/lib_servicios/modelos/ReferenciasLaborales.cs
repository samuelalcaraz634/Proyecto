using Microsoft.EntityFrameworkCore.Metadata.Internal;
using lib_servicios.modelos;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace lib_servicios.modelos
{
    public class ReferenciasLaborales
    {
        public int Id { get; set; }

        public int Candidato { get; set; }

        public string? NombreReferencia { get; set; }

        public string? Empresa { get; set; }

        public string? Telefono { get; set; }

        [ForeignKey("Candidato")] public Candidatos? _Candidato { get; set; }
    }

}
