using lib_servicios.modelos;

namespace lib_servicios.interfaces
{
    public interface IHabilidadesAplicacion
    {
        List<Habilidades> Consultar();
        Habilidades ConsultarId(int id);
        Habilidades Guardar(Habilidades entidad);
        Habilidades Editar(Habilidades entidad);
        void Eliminar(int id);
    }
}
