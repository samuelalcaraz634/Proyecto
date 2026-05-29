using lib_servicios.modelos;
using lib_servicios.interfaces;
using lib_servicios.nucleo;

namespace lib_servicios.implementaciones
{
    public class IdiomasAplicacion : IIdiomasAplicacion
    {
        private IConexion? iConexion;

        public List<Idiomas> Consultar()
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Idiomas!.ToList();
        }

        public Idiomas ConsultarId(int id)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Idiomas!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No se encontró el idioma con Id {id}.");
        }

        public Idiomas Guardar(Idiomas entidad)
        {
            if (entidad.Id != 0)
                throw new Exception("El idioma ya fue guardado anteriormente.");

            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            iConexion.Idiomas!.Add(entidad);
            iConexion.SaveChanges();
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = entidad.Id,
                Entidad = "Idiomas",
                Descripcion = "GUARDAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();
            return entidad;
        }

        public Idiomas Editar(Idiomas entidad)
        {
            if (entidad.Id == 0)
                throw new Exception("No se puede editar un idioma sin Id.");

            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            if (!iConexion.Idiomas!.Any(x => x.Id == entidad.Id))
                throw new Exception($"No existe el idioma con Id {entidad.Id}.");

            iConexion.Idiomas!.Update(entidad);
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = entidad.Id,
                Entidad = "Idiomas",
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

            var registro = iConexion.Idiomas!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No existe el idioma con Id {id}.");

            
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = id,
                Entidad = "Idiomas",
                Descripcion = "ELIMINAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();

            iConexion.Idiomas!.Remove(registro);
            iConexion.SaveChanges();
        }
    }
}
