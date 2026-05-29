using lib_servicios.modelos;
using lib_servicios.interfaces;
using lib_servicios.nucleo;

namespace lib_servicios.implementaciones
{
    public class ExperienciasAplicacion : IExperienciasAplicacion
    {
        private IConexion? iConexion;

        public List<Experiencias> Consultar()
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Experiencias!.ToList();
        }

        public List<Experiencias> ConsultarPorCandidato(int candidatoId)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Experiencias!.Where(x => x.Candidato == candidatoId).ToList();
        }

        public Experiencias ConsultarId(int id)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Experiencias!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No se encontró la experiencia con Id {id}.");
        }

        public Experiencias Guardar(Experiencias entidad)
        {
            if (entidad.Id != 0)
                throw new Exception("La experiencia ya fue guardada anteriormente.");

            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            iConexion.Experiencias!.Add(entidad);
            iConexion.SaveChanges();
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = entidad.Id,
                Entidad = "Experiencias",
                Descripcion = "GUARDAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();
            return entidad;
        }

        public Experiencias Editar(Experiencias entidad)
        {
            if (entidad.Id == 0)
                throw new Exception("No se puede editar una experiencia sin Id.");

            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            if (!iConexion.Experiencias!.Any(x => x.Id == entidad.Id))
                throw new Exception($"No existe la experiencia con Id {entidad.Id}.");

            iConexion.Experiencias!.Update(entidad);
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = entidad.Id,
                Entidad = "Experiencias",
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

            var registro = iConexion.Experiencias!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No existe la experiencia con Id {id}.");

            
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = id,
                Entidad = "Experiencias",
                Descripcion = "ELIMINAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();

            iConexion.Experiencias!.Remove(registro);
            iConexion.SaveChanges();
        }
    }
}
