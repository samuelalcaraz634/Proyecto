using lib_servicios.modelos;

namespace lib_presentaciones.Interfaces
{
    public interface IContratosAplicacion
    {
        List<Contratos> Consultar();
        Contratos Guardar(Contratos entidad);
        Contratos Editar(Contratos entidad);
        Contratos Eliminar(Contratos entidad);
    }
}
