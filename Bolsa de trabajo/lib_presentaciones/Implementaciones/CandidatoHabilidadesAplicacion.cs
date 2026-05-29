using lib_presentaciones.Interfaces;
using Newtonsoft.Json;
using lib_servicios.modelos;

namespace lib_presentaciones.Implementaciones
{
    public class CandidatoHabilidadesAplicacion : ICandidatoHabilidadesAplicacion
    {
        private IComunicaciones? iComunicaciones;
        private const string BASE = "http://localhost:5256/CandidatoHabilidades";

        public List<CandidatoHabilidades> Consultar()
        {
            var datos = new Dictionary<string, object>();
            datos["Url"] = $"{BASE}/Consultar";
            iComunicaciones = new Comunicaciones();
            var task = iComunicaciones.Ejecutar(datos);
            task.Wait();
            var respuesta = task.Result;
            if (!respuesta.ContainsKey("Valor")) return new List<CandidatoHabilidades>();
            return JsonConvert.DeserializeObject<List<CandidatoHabilidades>>(respuesta["Valor"].ToString()!)!;
        }

        public CandidatoHabilidades Guardar(CandidatoHabilidades entidad)
        {
            if (entidad.Id != 0) throw new Exception("Ya se guardo");
            var datos = new Dictionary<string, object>();
            datos["Url"] = $"{BASE}/Guardar";
            datos["Entidad"] = entidad;
            iComunicaciones = new Comunicaciones();
            var task = iComunicaciones.EjecutarPost(datos);
            task.Wait();
            var respuesta = task.Result;
            if (!respuesta.ContainsKey("Valor")) return new CandidatoHabilidades();
            return JsonConvert.DeserializeObject<CandidatoHabilidades>(respuesta["Valor"].ToString()!)!;
        }

        public CandidatoHabilidades Editar(CandidatoHabilidades entidad)
        {
            if (entidad.Id == 0) throw new Exception("No se ha guardado");
            var datos = new Dictionary<string, object>();
            datos["Url"] = $"{BASE}/Editar";
            datos["Entidad"] = entidad;
            iComunicaciones = new Comunicaciones();
            var task = iComunicaciones.EjecutarPut(datos);
            task.Wait();
            var respuesta = task.Result;
            if (!respuesta.ContainsKey("Valor")) return new CandidatoHabilidades();
            return JsonConvert.DeserializeObject<CandidatoHabilidades>(respuesta["Valor"].ToString()!)!;
        }

        public CandidatoHabilidades Eliminar(CandidatoHabilidades entidad)
        {
            if (entidad.Id == 0) throw new Exception("No se ha guardado");
            var datos = new Dictionary<string, object>();
            datos["Url"] = $"{BASE}/Eliminar/{entidad.Id}";
            datos["Entidad"] = entidad;
            iComunicaciones = new Comunicaciones();
            var task = iComunicaciones.EjecutarDelete(datos);
            task.Wait();
            var respuesta = task.Result;
            if (!respuesta.ContainsKey("Valor")) return new CandidatoHabilidades();
            return JsonConvert.DeserializeObject<CandidatoHabilidades>(respuesta["Valor"].ToString()!)!;
        }
    }
}
