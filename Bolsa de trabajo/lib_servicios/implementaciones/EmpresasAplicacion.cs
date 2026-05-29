using lib_servicios.modelos;
using lib_servicios.interfaces;
using lib_servicios.nucleo;

namespace lib_servicios.implementaciones
{
    public class EmpresasAplicacion : IEmpresasAplicacion
    {
        private IConexion? iConexion;

        public List<Empresas> Consultar()
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Empresas!.ToList();
        }

        public Empresas ConsultarId(int id)
        {
            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");
            return iConexion.Empresas!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No se encontró la empresa con Id {id}.");
        }

        public Empresas Guardar(Empresas entidad)
        {
            if (entidad.Id != 0)
                throw new Exception("La empresa ya fue guardada anteriormente.");

            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            if (iConexion.Empresas!.Any(x => x.Nit == entidad.Nit))
                throw new Exception($"Ya existe una empresa con el NIT '{entidad.Nit}'.");

            iConexion.Empresas!.Add(entidad);
            iConexion.SaveChanges();
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = entidad.Id,
                Entidad = "Empresas",
                Descripcion = "GUARDAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();
            return entidad;
        }

        public Empresas Editar(Empresas entidad)
        {
            if (entidad.Id == 0)
                throw new Exception("No se puede editar una empresa sin Id.");

            iConexion = new Conexion();
            iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            if (!iConexion.Empresas!.Any(x => x.Id == entidad.Id))
                throw new Exception($"No existe la empresa con Id {entidad.Id}.");

            iConexion.Empresas!.Update(entidad);
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = entidad.Id,
                Entidad = "Empresas",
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

            var registro = iConexion.Empresas!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No existe la empresa con Id {id}.");

            
            iConexion.Auditorias!.Add(new Auditorias
            {
                RegistroId = id,
                Entidad = "Empresas",
                Descripcion = "ELIMINAR",
                Fecha = DateTime.Now,
                Usuario = 1
            });
            iConexion.SaveChanges();

            iConexion.Empresas!.Remove(registro);
            iConexion.SaveChanges();
        }
    }
}
