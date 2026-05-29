using lib_servicios.modelos;
using lib_servicios.interfaces;
using lib_servicios.nucleo;

namespace lib_servicios.implementaciones
{
    public class ContratosAplicacion : IContratosAplicacion
    {
        private IConexion? iConexion;

        public List<Contratos> Consultar()
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Contratos!.ToList();
        }

        public List<Contratos> ConsultarPorCandidato(int candidatoId)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Contratos!.Where(x => x.Candidato == candidatoId).ToList();
        }

        public List<Contratos> ConsultarPorEmpresa(int empresaId)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Contratos!.Where(x => x.Empresa == empresaId).ToList();
        }

        public Contratos ConsultarId(int id)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Contratos!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No se encontró el contrato con Id {id}.");
        }

        public Contratos Guardar(Contratos entidad)
        {
            if (entidad.Id != 0)
                throw new Exception("El contrato ya fue guardado anteriormente.");

            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            iConexion.Contratos!.Add(entidad);
            iConexion.SaveChanges();
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = entidad.Id,
                Entidad = "Contratos",
                Descripcion = "GUARDAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();
            return entidad;
        }

        public Contratos Editar(Contratos entidad)
        {
            if (entidad.Id == 0)
                throw new Exception("No se puede editar un contrato sin Id.");

            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            if (!iConexion.Contratos!.Any(x => x.Id == entidad.Id))
                throw new Exception($"No existe el contrato con Id {entidad.Id}.");

            iConexion.Contratos!.Update(entidad);
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = entidad.Id,
                Entidad = "Contratos",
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

            var registro = iConexion.Contratos!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No existe el contrato con Id {id}.");

            
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = id,
                Entidad = "Contratos",
                Descripcion = "ELIMINAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();

            iConexion.Contratos!.Remove(registro);
            iConexion.SaveChanges();
        }
    }
}
