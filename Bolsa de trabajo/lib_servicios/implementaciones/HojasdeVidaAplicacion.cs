using lib_servicios.modelos;
using lib_servicios.interfaces;
using lib_servicios.nucleo;

namespace lib_servicios.implementaciones
{
    public class HojasdeVidaAplicacion : IHojasdeVidaAplicacion
    {
        private IConexion? iConexion;

        public List<HojasdeVida> Consultar()
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.HojasdeVida!.ToList();
        }

        public HojasdeVida? ConsultarPorCandidato(int candidatoId)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.HojasdeVida!.FirstOrDefault(x => x.Candidato == candidatoId);
        }

        public HojasdeVida ConsultarId(int id)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.HojasdeVida!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No se encontró la hoja de vida con Id {id}.");
        }

        public HojasdeVida Guardar(HojasdeVida entidad)
        {
            if (entidad.Id != 0)
                throw new Exception("La hoja de vida ya fue guardada anteriormente.");

            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            entidad.FechaRegistro = DateTime.Now;
            iConexion.HojasdeVida!.Add(entidad);
            iConexion.SaveChanges();
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = entidad.Id,
                Entidad = "HojasdeVida",
                Descripcion = "GUARDAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();
            return entidad;
        }

        public HojasdeVida Editar(HojasdeVida entidad)
        {
            if (entidad.Id == 0)
                throw new Exception("No se puede editar una hoja de vida sin Id.");

            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            if (!iConexion.HojasdeVida!.Any(x => x.Id == entidad.Id))
                throw new Exception($"No existe la hoja de vida con Id {entidad.Id}.");

            iConexion.HojasdeVida!.Update(entidad);
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = entidad.Id,
                Entidad = "HojasdeVida",
                Descripcion = "MODIFICAR",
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

            var registro = iConexion.HojasdeVida!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No existe la hoja de vida con Id {id}.");

            
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = id,
                Entidad = "HojasdeVida",
                Descripcion = "ELIMINAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();

            iConexion.HojasdeVida!.Remove(registro);
            iConexion.SaveChanges();
        }
    }
}
