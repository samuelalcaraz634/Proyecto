using lib_servicios.modelos;
using lib_servicios.interfaces;
using lib_servicios.nucleo;

namespace lib_servicios.implementaciones
{
    public class MensajesAplicacion : IMensajesAplicacion
    {
        private IConexion? iConexion;

        public List<Mensajes> Consultar()
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Mensajes!.ToList();
        }

        public List<Mensajes> ConsultarPorEmpresa(int empresaId)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Mensajes!.Where(x => x.Empresa == empresaId).ToList();
        }

        public List<Mensajes> ConsultarPorCandidato(int candidatoId)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Mensajes!.Where(x => x.Candidato == candidatoId).ToList();
        }

        public Mensajes ConsultarId(int id)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Mensajes!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No se encontró el mensaje con Id {id}.");
        }

        public Mensajes Guardar(Mensajes entidad)
        {
            if (entidad.Id != 0)
                throw new Exception("El mensaje ya fue guardado anteriormente.");

            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            entidad.Fecha = DateTime.Now;
            iConexion.Mensajes!.Add(entidad);
            iConexion.SaveChanges();
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = entidad.Id,
                Entidad = "Mensajes",
                Descripcion = "GUARDAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();
            return entidad;
        }
        public Mensajes Editar(Mensajes entidad)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            var registro = iConexion.Mensajes!.FirstOrDefault(x => x.Id == entidad.Id)
                ?? throw new Exception($"No existe el mensaje con Id {entidad.Id}.");

            registro.Empresa = entidad.Empresa;
            registro.Candidato = entidad.Candidato;
            registro.Mensaje = entidad.Mensaje;
            registro.Fecha = DateTime.Now;

            iConexion.SaveChanges();
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = entidad.Id,
                Entidad = "Mensajes",
                Descripcion = "MODIFICAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();
            return registro;
        }

        public void Eliminar(int id)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            var registro = iConexion.Mensajes!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No existe el mensaje con Id {id}.");

            
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = id,
                Entidad = "Mensajes",
                Descripcion = "ELIMINAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();

            iConexion.Mensajes!.Remove(registro);
            iConexion.SaveChanges();
        }
    }
}
