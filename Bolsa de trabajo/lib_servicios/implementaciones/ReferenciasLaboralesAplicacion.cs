using lib_servicios.modelos;
using lib_servicios.interfaces;
using lib_servicios.nucleo;

namespace lib_servicios.implementaciones
{
    public class ReferenciasLaboralesAplicacion : IReferenciasLaboralesAplicacion
    {
        private IConexion? iConexion;

        public List<ReferenciasLaborales> Consultar()
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.ReferenciasLaborales!.ToList();
        }

        public List<ReferenciasLaborales> ConsultarPorCandidato(int candidatoId)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.ReferenciasLaborales!.Where(x => x.Candidato == candidatoId).ToList();
        }

        public ReferenciasLaborales ConsultarId(int id)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.ReferenciasLaborales!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No se encontró la referencia laboral con Id {id}.");
        }

        public ReferenciasLaborales Guardar(ReferenciasLaborales entidad)
        {
            if (entidad.Id != 0)
                throw new Exception("La referencia laboral ya fue guardada anteriormente.");

            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            iConexion.ReferenciasLaborales!.Add(entidad);
            iConexion.SaveChanges();
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = entidad.Id,
                Entidad = "ReferenciasLaborales",
                Descripcion = "GUARDAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();
            return entidad;
        }

        public ReferenciasLaborales Editar(ReferenciasLaborales entidad)
        {
            if (entidad.Id == 0)
                throw new Exception("No se puede editar una referencia laboral sin Id.");

            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            if (!iConexion.ReferenciasLaborales!.Any(x => x.Id == entidad.Id))
                throw new Exception($"No existe la referencia laboral con Id {entidad.Id}.");

            iConexion.ReferenciasLaborales!.Update(entidad);
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = entidad.Id,
                Entidad = "ReferenciasLaborales",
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

            var registro = iConexion.ReferenciasLaborales!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No existe la referencia laboral con Id {id}.");

            
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = id,
                Entidad = "ReferenciasLaborales",
                Descripcion = "ELIMINAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();

            iConexion.ReferenciasLaborales!.Remove(registro);
            iConexion.SaveChanges();
        }
    }
}
