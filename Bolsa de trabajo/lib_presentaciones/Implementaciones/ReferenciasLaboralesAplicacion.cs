using lib_presentaciones.Interfaces;
using Newtonsoft.Json;
using lib_servicios.modelos;

namespace lib_presentaciones.Implementaciones
{
    public class ReferenciasLaboralesAplicacion : IReferenciasLaboralesAplicacion
    {
        private IComunicaciones? iComunicaciones;
        private const string BASE = "http://localhost:5256/ReferenciasLaborales";

        public List<ReferenciasLaborales> Consultar()
        {
            var datos = new Dictionary<string, object>();
            datos["Url"] = $"{BASE}/Consultar";
            iComunicaciones = new Comunicaciones();
            var task = iComunicaciones.Ejecutar(datos);
            task.Wait();
            var respuesta = task.Result;
            if (!respuesta.ContainsKey("Valor")) return new List<ReferenciasLaborales>();
            return JsonConvert.DeserializeObject<List<ReferenciasLaborales>>(respuesta["Valor"].ToString()!)!;
        }

        public ReferenciasLaborales Guardar(ReferenciasLaborales entidad)
        {
            if (entidad.Id != 0) throw new Exception("Ya se guardo");
            var datos = new Dictionary<string, object>();
            datos["Url"] = $"{BASE}/Guardar";
            datos["Entidad"] = entidad;
            iComunicaciones = new Comunicaciones();
            var task = iComunicaciones.EjecutarPost(datos);
            task.Wait();
            var respuesta = task.Result;
            if (!respuesta.ContainsKey("Valor")) return new ReferenciasLaborales();
            return JsonConvert.DeserializeObject<ReferenciasLaborales>(respuesta["Valor"].ToString()!)!;
        }

        public ReferenciasLaborales Editar(ReferenciasLaborales entidad)
        {
            if (entidad.Id == 0) throw new Exception("No se ha guardado");
            var datos = new Dictionary<string, object>();
            datos["Url"] = $"{BASE}/Editar";
            datos["Entidad"] = entidad;
            iComunicaciones = new Comunicaciones();
            var task = iComunicaciones.EjecutarPut(datos);
            task.Wait();
            var respuesta = task.Result;
            if (!respuesta.ContainsKey("Valor")) return new ReferenciasLaborales();
            return JsonConvert.DeserializeObject<ReferenciasLaborales>(respuesta["Valor"].ToString()!)!;
        }

        public ReferenciasLaborales Eliminar(ReferenciasLaborales entidad)
        {
            if (entidad.Id == 0) throw new Exception("No se ha guardado");
            var datos = new Dictionary<string, object>();
            datos["Url"] = $"{BASE}/Eliminar/{entidad.Id}";
            datos["Entidad"] = entidad;
            iComunicaciones = new Comunicaciones();
            var task = iComunicaciones.EjecutarDelete(datos);
            task.Wait();
            var respuesta = task.Result;
            if (!respuesta.ContainsKey("Valor")) return new ReferenciasLaborales();
            return JsonConvert.DeserializeObject<ReferenciasLaborales>(respuesta["Valor"].ToString()!)!;
        }
    }
}
