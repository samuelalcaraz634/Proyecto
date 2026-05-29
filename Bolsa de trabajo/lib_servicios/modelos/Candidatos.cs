using Microsoft.EntityFrameworkCore.Metadata.Internal;
using lib_servicios.modelos;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace lib_servicios.modelos
{
    public class Candidatos
    {
        public int Id { get; set; }

        public string? Documento { get; set; }

        public string? Nombre { get; set; }

        public string? Apellido { get; set; }

        public string? Telefono { get; set; }

        public string? Correo { get; set; }

        public string? Direccion { get; set; }

        public DateTime FechaNacimiento { get; set; }

        public string? Ciudad { get; set; }

        [NotMapped] public List<Postulaciones>? Postulaciones { get; set; }
    }

}
