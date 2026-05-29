using lib_servicios.modelos;
using lib_servicios.interfaces;
using lib_servicios.nucleo;

namespace lib_servicios.implementaciones
{
    public class UsuariosAplicacion : IUsuariosAplicacion
    {
        private IConexion? iConexion;

        public List<Usuarios> Consultar()
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Usuarios!.ToList();
        }

        public Usuarios ConsultarId(int id)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Usuarios!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No se encontró el usuario con Id {id}.");
        }


        public Usuarios Guardar(Usuarios entidad)
        {
            if (entidad.Id != 0)
                throw new Exception("El usuario ya fue guardado anteriormente.");

            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            if (iConexion.Usuarios!.Any(x => x.Usuario == entidad.Usuario))
                throw new Exception($"Ya existe un usuario con el nombre '{entidad.Usuario}'.");

            entidad.Estado = "Activo";
            iConexion.Usuarios!.Add(entidad);
            iConexion.SaveChanges();

            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = entidad.Id,
                Entidad = "Usuarios",
                Descripcion = "GUARDAR",
                Fecha = DateTime.Now,
                Usuario = entidad.Id
            });
            iConexion.SaveChanges();

            return entidad;
        }

        public Usuarios Editar(Usuarios entidad)
        {
            if (entidad.Id == 0)
                throw new Exception("No se puede editar un usuario sin Id.");

            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            if (!iConexion.Usuarios!.Any(x => x.Id == entidad.Id))
                throw new Exception($"No existe el usuario con Id {entidad.Id}.");

            iConexion.Usuarios!.Update(entidad);

            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = entidad.Id,
                Entidad = "Usuarios",
                Descripcion = "MODIFICAR",
                Fecha = DateTime.Now,
                Usuario = entidad.Id
            });

            iConexion.SaveChanges();
            return entidad;
        }

        public void Eliminar(int id)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            var usuario = iConexion.Usuarios!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No existe el usuario con Id {id}.");

            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = id,
                Entidad = "Usuarios",
                Descripcion = "ELIMINAR",
                Fecha = DateTime.Now,
                Usuario = id
            });
            iConexion.SaveChanges();

            iConexion.Usuarios!.Remove(usuario);
            iConexion.SaveChanges();
        }
    }
}
