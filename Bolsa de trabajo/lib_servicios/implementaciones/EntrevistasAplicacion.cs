using lib_servicios.modelos;
using lib_servicios.interfaces;
using lib_servicios.nucleo;

namespace lib_servicios.implementaciones
{
    public class EntrevistasAplicacion : IEntrevistasAplicacion
    {
        private IConexion? iConexion;

        public List<Entrevistas> Consultar()
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Entrevistas!.ToList();
        }

        public List<Entrevistas> ConsultarPorPostulacion(int postulacionId)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Entrevistas!.Where(x => x.Postulacion == postulacionId).ToList();
        }

        public Entrevistas ConsultarId(int id)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Entrevistas!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No se encontró la entrevista con Id {id}.");
        }

        public Entrevistas Guardar(Entrevistas entidad)
        {
            if (entidad.Id != 0)
                throw new Exception("La entrevista ya fue guardada anteriormente.");

            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            iConexion.Entrevistas!.Add(entidad);
            iConexion.SaveChanges();
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = entidad.Id,
                Entidad = "Entrevistas",
                Descripcion = "GUARDAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();
            return entidad;
        }

        public Entrevistas Editar(Entrevistas entidad)
        {
            if (entidad.Id == 0)
                throw new Exception("No se puede editar una entrevista sin Id.");

            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            if (!iConexion.Entrevistas!.Any(x => x.Id == entidad.Id))
                throw new Exception($"No existe la entrevista con Id {entidad.Id}.");

            iConexion.Entrevistas!.Update(entidad);
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = entidad.Id,
                Entidad = "Entrevistas",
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

            var registro = iConexion.Entrevistas!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No existe la entrevista con Id {id}.");

            
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = id,
                Entidad = "Entrevistas",
                Descripcion = "ELIMINAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();

            iConexion.Entrevistas!.Remove(registro);
            iConexion.SaveChanges();
        }
    }
}
