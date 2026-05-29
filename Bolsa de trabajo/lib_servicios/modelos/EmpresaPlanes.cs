using Microsoft.EntityFrameworkCore.Metadata.Internal;
using lib_servicios.modelos;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace lib_servicios.modelos
{
    public class EmpresaPlanes
    {
        public int Id { get; set; }

        public int Empresa { get; set; }

        public int Plan { get; set; }

        public DateTime FechaInicio { get; set; }

        public DateTime FechaFin { get; set; }

        [ForeignKey("Empresa")] public Empresas? _Empresa { get; set; }

        [ForeignKey("Plan")] public Planes? _Planes { get; set; }
    }
}
