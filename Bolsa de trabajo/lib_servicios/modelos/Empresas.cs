using Microsoft.EntityFrameworkCore.Metadata.Internal;
using lib_servicios.modelos;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace lib_servicios.modelos
{
    public class Empresas
    {
        public int Id { get; set; }

        public string? Nombre { get; set; }

        public string? Nit { get; set; }

        public string? Direccion { get; set; }

        public string? Telefono { get; set; }

        public string? Correo { get; set; }

        public string? Ciudad { get; set; }

        public DateTime FechaRegistro { get; set; }

        [NotMapped]
        public List<Vacantes>? Vacantes { get; set; }
    }

}
