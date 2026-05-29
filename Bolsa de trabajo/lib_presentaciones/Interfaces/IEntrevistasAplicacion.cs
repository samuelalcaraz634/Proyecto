using lib_servicios.modelos;

namespace lib_presentaciones.Interfaces
{
    public interface IEntrevistasAplicacion
    {
        List<Entrevistas> Consultar();
        Entrevistas Guardar(Entrevistas entidad);
        Entrevistas Editar(Entrevistas entidad);
        Entrevistas Eliminar(Entrevistas entidad);
    }
}
