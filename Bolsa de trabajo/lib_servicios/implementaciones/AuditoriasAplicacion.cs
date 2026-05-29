using lib_servicios.modelos;
using lib_servicios.interfaces;
using lib_servicios.nucleo;

namespace lib_servicios.implementaciones
{
    public class AuditoriasAplicacion : IAuditoriasAplicacion
    {
        private IConexion? iConexion;

        public List<Auditorias> Consultar()
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Auditorias!.ToList();
        }

    public List<Auditorias> ConsultarPorEntidad(string entidad)
    {
        iConexion = new Conexion();
        iConexion.string_conexion = Configuraciones.obtener("string_conexion");
        return iConexion.Auditorias!
            .Where(x => x.Entidad == entidad)
            .ToList();
    }

    public List<Auditorias> ConsultarPorUsuario(int usuarioId)
    {
        iConexion = new Conexion();
        iConexion.string_conexion = Configuraciones.obtener("string_conexion");
        return iConexion.Auditorias!
            .Where(x => x.Usuario == usuarioId)
            .ToList();
    }

    public Auditorias Guardar(Auditorias entidad)
    {
        // Validar campos obligatorios
        if (string.IsNullOrWhiteSpace(entidad.Entidad))
            throw new Exception("La auditoría debe tener una entidad.");
        if (string.IsNullOrWhiteSpace(entidad.Descripcion))
            throw new Exception("La auditoría debe tener una descripción.");
        if (entidad.Usuario == 0)
            throw new Exception("La auditoría debe tener un usuario.");

        iConexion = new Conexion();
        iConexion.string_conexion = Configuraciones.obtener("string_conexion");

        entidad.Fecha = DateTime.Now; // siempre se fuerza la fecha actual
        iConexion.Auditorias!.Add(entidad);
        iConexion.SaveChanges();
        return entidad;
    }
  }
}
