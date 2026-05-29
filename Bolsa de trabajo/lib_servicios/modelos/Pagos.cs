using Microsoft.EntityFrameworkCore.Metadata.Internal;
using lib_servicios.modelos;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace lib_servicios.modelos
{
    public class Pagos
    {
        public int Id { get; set; }

        public int Empresa { get; set; }

        public decimal Monto { get; set; }

        public DateTime FechaPago { get; set; }

        public string? MetodoPago { get; set; }

        [ForeignKey("Empresa")] public Empresas? _Empresa { get; set; }
    }
}
