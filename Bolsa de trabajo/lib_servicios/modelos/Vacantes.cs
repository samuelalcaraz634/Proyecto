using Microsoft.EntityFrameworkCore.Metadata.Internal;
using lib_servicios.modelos;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace lib_servicios.modelos
{
    public class Vacantes
    {
        public int Id { get; set; }

        public int Empresa { get; set; }

        public int Categoria { get; set; }

        public string? Titulo { get; set; }

        public string? Descripcion { get; set; }

        public decimal Salario { get; set; }

        public string? Ciudad { get; set; }

        public DateTime FechaPublicacion { get; set; }

        public string? Estado { get; set; }

        [ForeignKey("Empresa")] public Empresas? Empresas { get; set; }
        [ForeignKey("Categoria")] public Categorias? Categorias { get; set; }
    }
}
