using Microsoft.EntityFrameworkCore.Metadata.Internal;
using lib_servicios.modelos;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace lib_servicios.modelos
{
    public class Mensajes
    {
        public int Id { get; set; }

        public int Empresa { get; set; }

        public int Candidato { get; set; }

        public string? Mensaje { get; set; }

        public DateTime Fecha { get; set; }

        [ForeignKey("Empresa")] public Empresas? _Empresa  { get; set; }

        [ForeignKey("Candidato")] public Candidatos? _Candidato { get; set; }
    }
}
