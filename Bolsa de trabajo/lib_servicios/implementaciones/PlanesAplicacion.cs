using lib_servicios.modelos;
using lib_servicios.interfaces;
using lib_servicios.nucleo;

namespace lib_servicios.implementaciones
{
    public class PlanesAplicacion : IPlanesAplicacion
    {
        private IConexion? iConexion;

        public List<Planes> Consultar()
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Planes!.ToList();
        }

        public Planes ConsultarId(int id)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Planes!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No se encontró el plan con Id {id}.");
        }

        public Planes Guardar(Planes entidad)
        {
            if (entidad.Id != 0)
                throw new Exception("El plan ya fue guardado anteriormente.");

            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            iConexion.Planes!.Add(entidad);
            iConexion.SaveChanges();
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = entidad.Id,
                Entidad = "Planes",
                Descripcion = "GUARDAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();
            return entidad;
        }

        public Planes Editar(Planes entidad)
        {
            if (entidad.Id == 0)
                throw new Exception("No se puede editar un plan sin Id.");

            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            if (!iConexion.Planes!.Any(x => x.Id == entidad.Id))
                throw new Exception($"No existe el plan con Id {entidad.Id}.");

            iConexion.Planes!.Update(entidad);
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = entidad.Id,
                Entidad = "Planes",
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

            var registro = iConexion.Planes!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No existe el plan con Id {id}.");

            
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = id,
                Entidad = "Planes",
                Descripcion = "ELIMINAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();

            iConexion.Planes!.Remove(registro);
            iConexion.SaveChanges();
        }
    }
}
