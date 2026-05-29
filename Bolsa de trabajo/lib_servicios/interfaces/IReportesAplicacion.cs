using lib_servicios.modelos;

namespace lib_servicios.interfaces
{
    public interface IReportesAplicacion
    {
        List<Reportes> Consultar();
        List<Reportes> ConsultarPorUsuario(int usuarioId);
        Reportes ConsultarId(int id);
        Reportes Guardar(Reportes entidad);
        void Eliminar(int id);
        Reportes Editar(Reportes entidad);

    }
}
