using lib_servicios.modelos;
using lib_servicios.interfaces;
using lib_servicios.nucleo;

namespace lib_servicios.implementaciones
{
    public class EmpresaPlanesAplicacion : IEmpresaPlanesAplicacion
    {
        private IConexion? iConexion;

        public List<EmpresaPlanes> Consultar()
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.EmpresaPlanes!.ToList();
        }

        public List<EmpresaPlanes> ConsultarPorEmpresa(int empresaId)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.EmpresaPlanes!.Where(x => x.Empresa == empresaId).ToList();
        }

        public EmpresaPlanes ConsultarId(int id)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.EmpresaPlanes!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No se encontró el plan de empresa con Id {id}.");
        }

        public EmpresaPlanes Guardar(EmpresaPlanes entidad)
        {
            if (entidad.Id != 0)
                throw new Exception("El registro ya fue guardado anteriormente.");

            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            iConexion.EmpresaPlanes!.Add(entidad);
            iConexion.SaveChanges();
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = entidad.Id,
                Entidad = "EmpresaPlanes",
                Descripcion = "GUARDAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();
            return entidad;
        }

        public EmpresaPlanes Editar(EmpresaPlanes entidad)
        {
            if (entidad.Id == 0)
                throw new Exception("No se puede editar un registro sin Id.");

            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            if (!iConexion.EmpresaPlanes!.Any(x => x.Id == entidad.Id))
                throw new Exception($"No existe el registro con Id {entidad.Id}.");

            iConexion.EmpresaPlanes!.Update(entidad);
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = entidad.Id,
                Entidad = "EmpresaPlanes",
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

            var registro = iConexion.EmpresaPlanes!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No existe el registro con Id {id}.");

            
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = id,
                Entidad = "EmpresaPlanes",
                Descripcion = "ELIMINAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();

            iConexion.EmpresaPlanes!.Remove(registro);
            iConexion.SaveChanges();
        }
    }
}
