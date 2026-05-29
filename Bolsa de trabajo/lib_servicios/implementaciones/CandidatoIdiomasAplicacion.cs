using lib_servicios.modelos;
using lib_servicios.interfaces;
using lib_servicios.nucleo;

namespace lib_servicios.implementaciones
{
    public class CandidatoIdiomasAplicacion : ICandidatoIdiomasAplicacion
    {
        private IConexion? iConexion;

        public List<CandidatoIdiomas> Consultar()
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.CandidatoIdiomas!.ToList();
        }

        public List<CandidatoIdiomas> ConsultarPorCandidato(int candidatoId)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.CandidatoIdiomas!.Where(x => x.Candidato == candidatoId).ToList();
        }

        public CandidatoIdiomas Guardar(CandidatoIdiomas entidad)
        {
            if (entidad.Id != 0)
                throw new Exception("El registro ya fue guardado anteriormente.");

            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            iConexion.CandidatoIdiomas!.Add(entidad);
            iConexion.SaveChanges();
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = entidad.Id,
                Entidad = "CandidatoIdiomas",
                Descripcion = "GUARDAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();
            return entidad;
        }

        public CandidatoIdiomas Editar(CandidatoIdiomas entidad)
        {
            if (entidad.Id == 0)
                throw new Exception("No se puede editar un registro sin Id.");

            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            if (!iConexion.CandidatoIdiomas!.Any(x => x.Id == entidad.Id))
                throw new Exception($"No existe el registro con Id {entidad.Id}.");

            iConexion.CandidatoIdiomas!.Update(entidad);
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = entidad.Id,
                Entidad = "CandidatoIdiomas",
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

            var registro = iConexion.CandidatoIdiomas!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No existe el registro con Id {id}.");

            
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = id,
                Entidad = "CandidatoIdiomas",
                Descripcion = "ELIMINAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();

            iConexion.CandidatoIdiomas!.Remove(registro);
            iConexion.SaveChanges();
        }
    }
}
