using Microsoft.EntityFrameworkCore.Metadata.Internal;
using lib_servicios.modelos;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace lib_servicios.modelos
{
    public class Favoritos
    {
        public int Id { get; set; }

        public int Candidato { get; set; }

        public int Vacante { get; set; }

        public DateTime Fecha { get; set; }

        [ForeignKey("Candidato")] public Candidatos? _Candidato { get; set; }

        [ForeignKey("Vacante")] public Vacantes? _Vacante { get; set; }
    }
}
