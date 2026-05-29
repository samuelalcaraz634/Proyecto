namespace lib_servicios.nucleo
{
    public class Configuraciones
    {
        public static string obtener(string clave)
        {
            return "server=localhost;database=db_bolsa_trabajo;Integrated Security=True;TrustServerCertificate=true;";
        }
    }
}