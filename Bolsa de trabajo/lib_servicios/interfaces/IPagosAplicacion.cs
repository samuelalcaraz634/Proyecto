using lib_servicios.modelos;

namespace lib_servicios.interfaces
{
    public interface IPagosAplicacion
    {
        List<Pagos> Consultar();
        List<Pagos> ConsultarPorEmpresa(int empresaId);
        Pagos ConsultarId(int id);
        Pagos Guardar(Pagos entidad);
        void Eliminar(int id);
        Pagos Editar(Pagos entidad);
    }
}
