using lib_servicios.modelos;
using lib_servicios.interfaces;
using lib_servicios.nucleo;

namespace lib_servicios.implementaciones
{
    public class PostulacionesAplicacion : IPostulacionesAplicacion
    {
        private IConexion? iConexion;

        public List<Postulaciones> Consultar()
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Postulaciones!.ToList();
        }

        public List<Postulaciones> ConsultarPorVacante(int vacanteId)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Postulaciones!.Where(x => x.Vacante == vacanteId).ToList();
        }

        public List<Postulaciones> ConsultarPorCandidato(int candidatoId)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Postulaciones!.Where(x => x.Candidato == candidatoId).ToList();
        }

        public Postulaciones ConsultarId(int id)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Postulaciones!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No se encontró la postulación con Id {id}.");
        }

        public Postulaciones Guardar(Postulaciones entidad)
        {
            if (entidad.Id != 0)
                throw new Exception("La postulación ya fue guardada anteriormente.");

            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            if (iConexion.Postulaciones!.Any(x => x.Vacante == entidad.Vacante && x.Candidato == entidad.Candidato))
                throw new Exception("El candidato ya se postuló a esta vacante.");

            entidad.FechaPostulacion = DateTime.Now;
            iConexion.Postulaciones!.Add(entidad);
            iConexion.SaveChanges();
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = entidad.Id,
                Entidad = "Postulaciones",
                Descripcion = "GUARDAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();
            return entidad;
        }

        public Postulaciones Editar(Postulaciones entidad)
        {
            if (entidad.Id == 0)
                throw new Exception("No se puede editar una postulación sin Id.");

            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            if (!iConexion.Postulaciones!.Any(x => x.Id == entidad.Id))
                throw new Exception($"No existe la postulación con Id {entidad.Id}.");

            iConexion.Postulaciones!.Update(entidad);
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = entidad.Id,
                Entidad = "Postulaciones",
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

            var registro = iConexion.Postulaciones!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No existe la postulación con Id {id}.");

            
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = id,
                Entidad = "Postulaciones",
                Descripcion = "ELIMINAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();

            iConexion.Postulaciones!.Remove(registro);
            iConexion.SaveChanges();
        }
    }
}
