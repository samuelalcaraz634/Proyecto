using Microsoft.EntityFrameworkCore.Metadata.Internal;
using lib_servicios.modelos;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace lib_servicios.modelos
{
    public class Contratos
    {
        public int Id { get; set; }

        public int Candidato { get; set; }

        public int Empresa { get; set; }

        public DateTime FechaInicio { get; set; }

        public DateTime? FechaFin { get; set; }

        public decimal Salario { get; set; }

        public string? TipoContrato { get; set; }

        [ForeignKey("Candidato")] public Candidatos? _Candidato { get; set; }

        [ForeignKey("Empresa")] public Empresas? _Empresa { get; set; }
    }
}
