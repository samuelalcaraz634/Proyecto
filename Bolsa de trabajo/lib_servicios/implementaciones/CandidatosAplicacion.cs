using lib_servicios.modelos;
using lib_servicios.interfaces;
using lib_servicios.nucleo;

namespace lib_servicios.implementaciones
{
    public class CandidatosAplicacion : ICandidatosAplicacion
    {
        private IConexion? iConexion;

        public List<Candidatos> Consultar()
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Candidatos!.ToList();
        }

        public Candidatos ConsultarId(int id)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Candidatos!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No se encontró el candidato con Id {id}.");
        }

        public Candidatos Guardar(Candidatos entidad)
        {
            if (entidad.Id != 0)
                throw new Exception("El candidato ya fue guardado anteriormente.");

            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            if (iConexion.Candidatos!.Any(x => x.Documento == entidad.Documento))
                throw new Exception($"Ya existe un candidato con el documento '{entidad.Documento}'.");

            iConexion.Candidatos!.Add(entidad);
            iConexion.SaveChanges();
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = entidad.Id,
                Entidad = "Candidatos",
                Descripcion = "GUARDAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();
            return entidad;
        }

        public Candidatos Editar(Candidatos entidad)
        {
            if (entidad.Id == 0)
                throw new Exception("No se puede editar un candidato sin Id.");

            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            if (!iConexion.Candidatos!.Any(x => x.Id == entidad.Id))
                throw new Exception($"No existe el candidato con Id {entidad.Id}.");

            iConexion.Candidatos!.Update(entidad);
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = entidad.Id,
                Entidad = "Candidatos",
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

            var registro = iConexion.Candidatos!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No existe el candidato con Id {id}.");

            
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = id,
                Entidad = "Candidatos",
                Descripcion = "ELIMINAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();

            iConexion.Candidatos!.Remove(registro);
            iConexion.SaveChanges();
        }
    }
}
