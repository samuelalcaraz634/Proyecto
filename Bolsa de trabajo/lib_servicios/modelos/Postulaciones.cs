using Microsoft.EntityFrameworkCore.Metadata.Internal;
using lib_servicios.modelos;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace lib_servicios.modelos
{
    public class Postulaciones
    {
        public int Id { get; set; }

        public int Vacante { get; set; }

        public int Candidato { get; set; }

        public DateTime FechaPostulacion { get; set; }

        public string? Estado { get; set; }

        [ForeignKey("Vacante")] public Vacantes? _Vacante { get; set; }

        [ForeignKey("Candidato")] public Candidatos? _Candidato { get; set; }
    }
}
