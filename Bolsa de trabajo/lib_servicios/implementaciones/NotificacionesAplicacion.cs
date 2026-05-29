using lib_servicios.modelos;
using lib_servicios.interfaces;
using lib_servicios.nucleo;

namespace lib_servicios.implementaciones
{
    public class NotificacionesAplicacion : INotificacionesAplicacion
    {
        private IConexion? iConexion;

        public List<Notificaciones> Consultar()
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Notificaciones!.ToList();
        }

        public List<Notificaciones> ConsultarPorCandidato(int candidatoId)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Notificaciones!.Where(x => x.Candidato == candidatoId).ToList();
        }

        public Notificaciones ConsultarId(int id)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Notificaciones!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No se encontró la notificación con Id {id}.");
        }

        public Notificaciones Guardar(Notificaciones entidad)
        {
            if (entidad.Id != 0)
                throw new Exception("La notificación ya fue guardada anteriormente.");

            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            entidad.Fecha = DateTime.Now;
            iConexion.Notificaciones!.Add(entidad);
            iConexion.SaveChanges();
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = entidad.Id,
                Entidad = "Notificaciones",
                Descripcion = "GUARDAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();
            return entidad;
        }

        public Notificaciones Editar(Notificaciones entidad)
        {
            if (entidad.Id == 0)
                throw new Exception("No se puede editar una notificación sin Id.");

            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            if (!iConexion.Notificaciones!.Any(x => x.Id == entidad.Id))
                throw new Exception($"No existe la notificación con Id {entidad.Id}.");

            iConexion.Notificaciones!.Update(entidad);
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = entidad.Id,
                Entidad = "Notificaciones",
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

            var registro = iConexion.Notificaciones!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No existe la notificación con Id {id}.");

            
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = id,
                Entidad = "Notificaciones",
                Descripcion = "ELIMINAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();

            iConexion.Notificaciones!.Remove(registro);
            iConexion.SaveChanges();
        }
    }
}
