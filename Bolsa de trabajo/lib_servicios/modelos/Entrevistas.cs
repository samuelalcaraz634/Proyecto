using Microsoft.EntityFrameworkCore.Metadata.Internal;
using lib_servicios.modelos;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace lib_servicios.modelos
{
    public class Entrevistas
    {
        public int Id { get; set; }

        public int Postulacion { get; set; }

        public DateTime Fecha { get; set; }

        public string? Lugar { get; set; }

        public string? Resultado { get; set; }

        [ForeignKey("Postulacion")] public Postulaciones? _Postulacion { get; set; }
    }
}
