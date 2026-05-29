using lib_servicios.modelos;
using lib_servicios.interfaces;
using lib_servicios.nucleo;

namespace lib_servicios.implementaciones
{
    public class RolesAplicacion : IRolesAplicacion
    {
        private IConexion? iConexion;

        public List<Roles> Consultar()
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Roles!.ToList();
        }

        public Roles ConsultarId(int id)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Roles!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No se encontró el rol con Id {id}.");
        }

        public Roles Guardar(Roles entidad)
        {
            if (entidad.Id != 0)
                throw new Exception("El rol ya fue guardado anteriormente.");

            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            if (iConexion.Roles!.Any(x => x.Nombre == entidad.Nombre))
                throw new Exception($"Ya existe un rol con el nombre '{entidad.Nombre}'.");

            entidad.Estado = "Activo";
            iConexion.Roles!.Add(entidad);
            iConexion.SaveChanges();

            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = entidad.Id,
                Entidad = "Roles",
                Descripcion = "GUARDAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();

            return entidad;
        }

        public Roles Editar(Roles entidad)
        {
            if (entidad.Id == 0)
                throw new Exception("No se puede editar un rol sin Id.");

            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            if (!iConexion.Roles!.Any(x => x.Id == entidad.Id))
                throw new Exception($"No existe el rol con Id {entidad.Id}.");

            iConexion.Roles!.Update(entidad);

            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = entidad.Id,
                Entidad = "Roles",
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

            var rol = iConexion.Roles!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No existe el rol con Id {id}.");

            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = id,
                Entidad = "Roles",
                Descripcion = "ELIMINAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();

            iConexion.Roles!.Remove(rol);
            iConexion.SaveChanges();
        }
    }
}
