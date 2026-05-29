using lib_servicios.implementaciones;
using lib_servicios.interfaces;
using lib_servicios.modelos;
using Microsoft.AspNetCore.Mvc;

namespace asp_servicios.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class FavoritosController : ControllerBase
    {
        private IFavoritosAplicacion? iFavoritosAplicacion;

        public FavoritosController()
        {
            this.iFavoritosAplicacion = new FavoritosAplicacion();
        }

        [HttpGet]
        public List<Favoritos> Consultar()
        {
            if (this.iFavoritosAplicacion == null)
                throw new Exception("No implementado");
            return this.iFavoritosAplicacion!.Consultar();
        }

        [HttpGet("{candidatoId}")]
        public List<Favoritos> ConsultarPorCandidato(int candidatoId)
        {
            if (this.iFavoritosAplicacion == null)
                throw new Exception("No implementado");
            return this.iFavoritosAplicacion!.ConsultarPorCandidato(candidatoId);
        }

        [HttpGet("{id}")]
        public Favoritos ConsultarId(int id)
        {
            if (this.iFavoritosAplicacion == null)
                throw new Exception("No implementado");
            return this.iFavoritosAplicacion!.ConsultarId(id);
        }

        [HttpPost]
        public Favoritos Guardar(Favoritos entidad)
        {
            if (this.iFavoritosAplicacion == null)
                throw new Exception("No implementado");
            return this.iFavoritosAplicacion!.Guardar(entidad);
        }

        [HttpDelete("{id}")]
        public void Eliminar(int id)
        {
            if (this.iFavoritosAplicacion == null)
                throw new Exception("No implementado");
            this.iFavoritosAplicacion!.Eliminar(id);
        }
    }
}
