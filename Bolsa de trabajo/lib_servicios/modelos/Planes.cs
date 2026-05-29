using Microsoft.EntityFrameworkCore.Metadata.Internal;
using lib_servicios.modelos;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace lib_servicios.modelos
{
    public class Planes
    {
        public int Id { get; set; }

        public string? Nombre { get; set; }

        public decimal Precio { get; set; }

        public int DuracionMeses { get; set; }
    }
}
