using lib_servicios.modelos;
using lib_servicios.interfaces;
using lib_servicios.nucleo;

namespace lib_servicios.implementaciones
{
    public class ReportesAplicacion : IReportesAplicacion
    {
        private IConexion? iConexion;

        public List<Reportes> Consultar()
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Reportes!.ToList();
        }

        public List<Reportes> ConsultarPorUsuario(int usuarioId)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Reportes!.Where(x => x.Usuario == usuarioId).ToList();
        }

        public Reportes ConsultarId(int id)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Reportes!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No se encontró el reporte con Id {id}.");
        }

        public Reportes Guardar(Reportes entidad)
        {
            if (entidad.Id != 0)
                throw new Exception("El reporte ya fue guardado anteriormente.");

            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            entidad.FechaGeneracion = DateTime.Now;
            iConexion.Reportes!.Add(entidad);
            iConexion.SaveChanges();
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = entidad.Id,
                Entidad = "Reportes",
                Descripcion = "GUARDAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();
            return entidad;
        }
        public Reportes Editar(Reportes entidad)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            var registro = iConexion.Reportes!.FirstOrDefault(x => x.Id == entidad.Id)
                ?? throw new Exception($"No existe el reporte con Id {entidad.Id}.");

            registro.Usuario = entidad.Usuario;
            registro.TipoReporte = entidad.TipoReporte;
            registro.Descripcion = entidad.Descripcion;

            iConexion.SaveChanges();
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = entidad.Id,
                Entidad = "Reportes",
                Descripcion = "MODIFICAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();
            return registro;
        }

        public void Eliminar(int id)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            var registro = iConexion.Reportes!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No existe el reporte con Id {id}.");

            
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = id,
                Entidad = "Reportes",
                Descripcion = "ELIMINAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();

            iConexion.Reportes!.Remove(registro);
            iConexion.SaveChanges();
        }
    }
}
