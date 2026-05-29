using lib_servicios.modelos;

namespace lib_servicios.interfaces
{
    public interface IAuditoriasAplicacion
    {
        List<Auditorias> Consultar();
        List<Auditorias> ConsultarPorEntidad(string entidad);
        List<Auditorias> ConsultarPorUsuario(int usuarioId); 
        Auditorias Guardar(Auditorias entidad);
    }
}
