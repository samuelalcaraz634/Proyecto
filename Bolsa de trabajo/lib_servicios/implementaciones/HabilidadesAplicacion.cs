using lib_servicios.modelos;
using lib_servicios.interfaces;
using lib_servicios.nucleo;

namespace lib_servicios.implementaciones
{
    public class HabilidadesAplicacion : IHabilidadesAplicacion
    {
        private IConexion? iConexion;

        public List<Habilidades> Consultar()
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Habilidades!.ToList();
        }

        public Habilidades ConsultarId(int id)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Habilidades!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No se encontró la habilidad con Id {id}.");
        }

        public Habilidades Guardar(Habilidades entidad)
        {
            if (entidad.Id != 0)
                throw new Exception("La habilidad ya fue guardada anteriormente.");

            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            iConexion.Habilidades!.Add(entidad);
            iConexion.SaveChanges();
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = entidad.Id,
                Entidad = "Habilidades",
                Descripcion = "GUARDAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();
            return entidad;
        }

        public Habilidades Editar(Habilidades entidad)
        {
            if (entidad.Id == 0)
                throw new Exception("No se puede editar una habilidad sin Id.");

            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            if (!iConexion.Habilidades!.Any(x => x.Id == entidad.Id))
                throw new Exception($"No existe la habilidad con Id {entidad.Id}.");

            iConexion.Habilidades!.Update(entidad);
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = entidad.Id,
                Entidad = "Habilidades",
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

            var registro = iConexion.Habilidades!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No existe la habilidad con Id {id}.");

            
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = id,
                Entidad = "Habilidades",
                Descripcion = "ELIMINAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();

            iConexion.Habilidades!.Remove(registro);
            iConexion.SaveChanges();
        }
    }
}
