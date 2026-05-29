using lib_servicios.modelos;
using lib_servicios.interfaces;
using lib_servicios.nucleo;

namespace lib_servicios.implementaciones
{
    public class VacantesAplicacion : IVacantesAplicacion
    {
        private IConexion? iConexion;

        public List<Vacantes> Consultar()
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Vacantes!.ToList();
        }

        public List<Vacantes> ConsultarPorEmpresa(int empresaId)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Vacantes!.Where(x => x.Empresa == empresaId).ToList();
        }

        public List<Vacantes> ConsultarPorCategoria(int categoriaId)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Vacantes!.Where(x => x.Categoria == categoriaId).ToList();
        }

        public Vacantes ConsultarId(int id)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Vacantes!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No se encontró la vacante con Id {id}.");
        }

        public Vacantes Guardar(Vacantes entidad)
        {
            if (entidad.Id != 0)
                throw new Exception("La vacante ya fue guardada anteriormente.");

            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            entidad.FechaPublicacion = DateTime.Now;
            iConexion.Vacantes!.Add(entidad);
            iConexion.SaveChanges();
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = entidad.Id,
                Entidad = "Vacantes",
                Descripcion = "GUARDAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();
            return entidad;
        }

        public Vacantes Editar(Vacantes entidad)
        {
            if (entidad.Id == 0)
                throw new Exception("No se puede editar una vacante sin Id.");

            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            if (!iConexion.Vacantes!.Any(x => x.Id == entidad.Id))
                throw new Exception($"No existe la vacante con Id {entidad.Id}.");

            iConexion.Vacantes!.Update(entidad);
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = entidad.Id,
                Entidad = "Vacantes",
                Descripcion = "MODIFICAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();
            return entidad;
        }

        public void Eliminar(int id)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            var registro = iConexion.Vacantes!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No existe la vacante con Id {id}.");

            
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = id,
                Entidad = "Vacantes",
                Descripcion = "ELIMINAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();

            iConexion.Vacantes!.Remove(registro);
            iConexion.SaveChanges();
        }
    }
}
