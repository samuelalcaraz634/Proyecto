using lib_servicios.modelos;
using lib_servicios.interfaces;
using lib_servicios.nucleo;

namespace lib_servicios.implementaciones
{
    public class CertificacionesAplicacion : ICertificacionesAplicacion
    {
        private IConexion? iConexion;

        public List<Certificaciones> Consultar()
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Certificaciones!.ToList();
        }

        public List<Certificaciones> ConsultarPorCandidato(int candidatoId)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Certificaciones!.Where(x => x.Candidato == candidatoId).ToList();
        }

        public Certificaciones ConsultarId(int id)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Certificaciones!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No se encontró la certificación con Id {id}.");
        }

        public Certificaciones Guardar(Certificaciones entidad)
        {
            if (entidad.Id != 0)
                throw new Exception("La certificación ya fue guardada anteriormente.");

            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            iConexion.Certificaciones!.Add(entidad);
            iConexion.SaveChanges();
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = entidad.Id,
                Entidad = "Certificaciones",
                Descripcion = "GUARDAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();
            return entidad;
        }

        public Certificaciones Editar(Certificaciones entidad)
        {
            if (entidad.Id == 0)
                throw new Exception("No se puede editar una certificación sin Id.");

            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            if (!iConexion.Certificaciones!.Any(x => x.Id == entidad.Id))
                throw new Exception($"No existe la certificación con Id {entidad.Id}.");

            iConexion.Certificaciones!.Update(entidad);
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = entidad.Id,
                Entidad = "Certificaciones",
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

            var registro = iConexion.Certificaciones!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No existe la certificación con Id {id}.");

            
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = id,
                Entidad = "Certificaciones",
                Descripcion = "ELIMINAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();

            iConexion.Certificaciones!.Remove(registro);
            iConexion.SaveChanges();
        }
    }
}
