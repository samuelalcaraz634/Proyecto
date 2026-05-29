using lib_servicios.modelos;
using lib_servicios.interfaces;
using lib_servicios.nucleo;

namespace lib_servicios.implementaciones
{
    public class CandidatoHabilidadesAplicacion : ICandidatoHabilidadesAplicacion
    {
        private IConexion? iConexion;

        public List<CandidatoHabilidades> Consultar()
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.CandidatoHabilidades!.ToList();
        }

        public List<CandidatoHabilidades> ConsultarPorCandidato(int candidatoId)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.CandidatoHabilidades!.Where(x => x.Candidato == candidatoId).ToList();
        }

        public CandidatoHabilidades Guardar(CandidatoHabilidades entidad)
        {
            if (entidad.Id != 0)
                throw new Exception("El registro ya fue guardado anteriormente.");

            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            iConexion.CandidatoHabilidades!.Add(entidad);
            iConexion.SaveChanges();
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = entidad.Id,
                Entidad = "CandidatoHabilidades",
                Descripcion = "GUARDAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();
            return entidad;
        }

        public CandidatoHabilidades Editar(CandidatoHabilidades entidad)
        {
            if (entidad.Id == 0)
                throw new Exception("No se puede editar un registro sin Id.");

            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            if (!iConexion.CandidatoHabilidades!.Any(x => x.Id == entidad.Id))
                throw new Exception($"No existe el registro con Id {entidad.Id}.");

            iConexion.CandidatoHabilidades!.Update(entidad);
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = entidad.Id,
                Entidad = "CandidatoHabilidades",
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

            var registro = iConexion.CandidatoHabilidades!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No existe el registro con Id {id}.");

            
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = id,
                Entidad = "CandidatoHabilidades",
                Descripcion = "ELIMINAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();

            iConexion.CandidatoHabilidades!.Remove(registro);
            iConexion.SaveChanges();
        }
    }
}
