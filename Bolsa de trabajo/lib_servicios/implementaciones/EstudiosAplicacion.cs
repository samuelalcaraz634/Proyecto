using lib_servicios.modelos;
using lib_servicios.interfaces;
using lib_servicios.nucleo;

namespace lib_servicios.implementaciones
{
    public class EstudiosAplicacion : IEstudiosAplicacion
    {
        private IConexion? iConexion;

        public List<Estudios> Consultar()
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Estudios!.ToList();
        }

        public List<Estudios> ConsultarPorCandidato(int candidatoId)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Estudios!.Where(x => x.Candidato == candidatoId).ToList();
        }

        public Estudios ConsultarId(int id)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Estudios!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No se encontró el estudio con Id {id}.");
        }

        public Estudios Guardar(Estudios entidad)
        {
            if (entidad.Id != 0)
                throw new Exception("El estudio ya fue guardado anteriormente.");

            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            iConexion.Estudios!.Add(entidad);
            iConexion.SaveChanges();
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = entidad.Id,
                Entidad = "Estudios",
                Descripcion = "GUARDAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();
            return entidad;
        }

        public Estudios Editar(Estudios entidad)
        {
            if (entidad.Id == 0)
                throw new Exception("No se puede editar un estudio sin Id.");

            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            if (!iConexion.Estudios!.Any(x => x.Id == entidad.Id))
                throw new Exception($"No existe el estudio con Id {entidad.Id}.");

            iConexion.Estudios!.Update(entidad);
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = entidad.Id,
                Entidad = "Estudios",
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

            var registro = iConexion.Estudios!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No existe el estudio con Id {id}.");

            
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = id,
                Entidad = "Estudios",
                Descripcion = "ELIMINAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();

            iConexion.Estudios!.Remove(registro);
            iConexion.SaveChanges();
        }
    }
}
