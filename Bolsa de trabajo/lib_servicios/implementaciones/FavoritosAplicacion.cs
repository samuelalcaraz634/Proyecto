using lib_servicios.modelos;
using lib_servicios.interfaces;
using lib_servicios.nucleo;

namespace lib_servicios.implementaciones
{
    public class FavoritosAplicacion : IFavoritosAplicacion
    {
        private IConexion? iConexion;

        public List<Favoritos> Consultar()
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Favoritos!.ToList();
        }

        public List<Favoritos> ConsultarPorCandidato(int candidatoId)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Favoritos!.Where(x => x.Candidato == candidatoId).ToList();
        }

        public Favoritos ConsultarId(int id)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Favoritos!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No se encontró el favorito con Id {id}.");
        }

        public Favoritos Guardar(Favoritos entidad)
        {
            if (entidad.Id != 0)
                throw new Exception("El favorito ya fue guardado anteriormente.");

            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            iConexion.Favoritos!.Add(entidad);
            iConexion.SaveChanges();
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = entidad.Id,
                Entidad = "Favoritos",
                Descripcion = "GUARDAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();
            return entidad;
        }

        public void Eliminar(int id)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            var registro = iConexion.Favoritos!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No existe el favorito con Id {id}.");

            
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = id,
                Entidad = "Favoritos",
                Descripcion = "ELIMINAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();

            iConexion.Favoritos!.Remove(registro);
            iConexion.SaveChanges();
        }
    }
}
