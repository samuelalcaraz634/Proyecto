using lib_presentaciones.Interfaces;
using Newtonsoft.Json;
using lib_servicios.modelos;

namespace lib_presentaciones.Implementaciones
{
    public class FavoritosAplicacion : IFavoritosAplicacion
    {
        private IComunicaciones? iComunicaciones;
        private const string BASE = "http://localhost:5256/Favoritos";

        public List<Favoritos> Consultar()
        {
            var datos = new Dictionary<string, object>();
            datos["Url"] = $"{BASE}/Consultar";
            iComunicaciones = new Comunicaciones();
            var task = iComunicaciones.Ejecutar(datos);
            task.Wait();
            var respuesta = task.Result;
            if (!respuesta.ContainsKey("Valor")) return new List<Favoritos>();
            return JsonConvert.DeserializeObject<List<Favoritos>>(respuesta["Valor"].ToString()!)!;
        }

        public Favoritos Guardar(Favoritos entidad)
        {
            if (entidad.Id != 0) throw new Exception("Ya se guardo");
            var datos = new Dictionary<string, object>();
            datos["Url"] = $"{BASE}/Guardar";
            datos["Entidad"] = entidad;
            iComunicaciones = new Comunicaciones();
            var task = iComunicaciones.EjecutarPost(datos);
            task.Wait();
            var respuesta = task.Result;
            if (!respuesta.ContainsKey("Valor")) return new Favoritos();
            return JsonConvert.DeserializeObject<Favoritos>(respuesta["Valor"].ToString()!)!;
        }

        public Favoritos Eliminar(Favoritos entidad)
        {
            if (entidad.Id == 0) throw new Exception("No se ha guardado");
            var datos = new Dictionary<string, object>();
            datos["Url"] = $"{BASE}/Eliminar/{entidad.Id}";
            datos["Entidad"] = entidad;
            iComunicaciones = new Comunicaciones();
            var task = iComunicaciones.EjecutarDelete(datos);
            task.Wait();
            var respuesta = task.Result;
            if (!respuesta.ContainsKey("Valor")) return new Favoritos();
            return JsonConvert.DeserializeObject<Favoritos>(respuesta["Valor"].ToString()!)!;
        }
    }
}
