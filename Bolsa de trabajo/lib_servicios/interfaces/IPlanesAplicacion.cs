using lib_servicios.modelos;

namespace lib_servicios.interfaces
{
    public interface IPlanesAplicacion
    {
        List<Planes> Consultar();
        Planes ConsultarId(int id);
        Planes Guardar(Planes entidad);
        Planes Editar(Planes entidad);
        void Eliminar(int id);
    }
}
