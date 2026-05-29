using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using   lib_servicios.modelos;

namespace lib_servicios.interfaces
{
    public interface IConexion
    {
        string? string_conexion { get; set; }
        DbSet<Roles>? Roles { get; set; }
        DbSet<Empresas>? Empresas { get; set; }

        DbSet<Candidatos>? Candidatos { get; set; }

        DbSet<Usuarios>? Usuarios { get; set; }

        DbSet<Categorias>? Categorias { get; set; }

        DbSet<Vacantes>? Vacantes { get; set; }

        DbSet<HojasdeVida>? HojasdeVida { get; set; }

        DbSet<Postulaciones>? Postulaciones { get; set; }

        DbSet<Entrevistas>? Entrevistas { get; set; }

        DbSet<Contratos>? Contratos { get; set; }

        DbSet<Experiencias>? Experiencias { get; set; }

        DbSet<Estudios>? Estudios { get; set; }

        DbSet<Habilidades>? Habilidades { get; set; }

        DbSet<CandidatoHabilidades>? CandidatoHabilidades { get; set; }

        DbSet<Notificaciones>? Notificaciones { get; set; }

        DbSet<Auditorias>? Auditorias { get; set; }

        DbSet<Idiomas>? Idiomas { get; set; }

        DbSet<CandidatoIdiomas>? CandidatoIdiomas { get; set; }

        DbSet<Certificaciones>? Certificaciones { get; set; }

        DbSet<ReferenciasLaborales>? ReferenciasLaborales { get; set; }

        DbSet<Favoritos>? Favoritos { get; set; }

        DbSet<Mensajes>? Mensajes { get; set; }

        DbSet<Pagos>? Pagos { get; set; }

        DbSet<Planes>? Planes { get; set; }

        DbSet<EmpresaPlanes>? EmpresaPlanes { get; set; }

        DbSet<Reportes>? Reportes { get; set; }


        EntityEntry<T> Entry<T>(T entity) where T : class;
        int SaveChanges();
    }
}