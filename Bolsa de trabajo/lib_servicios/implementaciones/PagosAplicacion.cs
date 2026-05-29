using lib_servicios.modelos;
using lib_servicios.interfaces;
using lib_servicios.nucleo;

namespace lib_servicios.implementaciones
{
    public class PagosAplicacion : IPagosAplicacion
    {
        private IConexion? iConexion;

        public List<Pagos> Consultar()
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Pagos!.ToList();
        }

        public List<Pagos> ConsultarPorEmpresa(int empresaId)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Pagos!.Where(x => x.Empresa == empresaId).ToList();
        }

        public Pagos ConsultarId(int id)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Pagos!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No se encontró el pago con Id {id}.");
        }

        public Pagos Guardar(Pagos entidad)
        {
            if (entidad.Id != 0)
                throw new Exception("El pago ya fue guardado anteriormente.");

            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            entidad.FechaPago = DateTime.Now;
            iConexion.Pagos!.Add(entidad);
            iConexion.SaveChanges();
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = entidad.Id,
                Entidad = "Pagos",
                Descripcion = "GUARDAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();
            return entidad;
        }
        public Pagos Editar(Pagos entidad)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            var registro = iConexion.Pagos!
                .FirstOrDefault(x => x.Id == entidad.Id)
                ?? throw new Exception($"No existe el pago con Id {entidad.Id}.");

            registro.Empresa = entidad.Empresa;
            registro.Monto = entidad.Monto;
            registro.FechaPago = entidad.FechaPago;
            registro.MetodoPago = entidad.MetodoPago;

            iConexion.SaveChanges();
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = entidad.Id,
                Entidad = "Pagos",
                Descripcion = "MODIFICAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();

            return registro;
        }

        public void Eliminar(int id)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            var registro = iConexion.Pagos!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No existe el pago con Id {id}.");

            
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = id,
                Entidad = "Pagos",
                Descripcion = "ELIMINAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();

            iConexion.Pagos!.Remove(registro);
            iConexion.SaveChanges();
        }
    }
}
