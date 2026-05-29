using lib_servicios.modelos;

namespace lib_presentaciones.Interfaces
{
    public interface IHojasdeVidaAplicacion
    {
        List<HojasdeVida> Consultar();
        HojasdeVida Guardar(HojasdeVida entidad);
        HojasdeVida Editar(HojasdeVida entidad);
        HojasdeVida Eliminar(HojasdeVida entidad);
    }
}
