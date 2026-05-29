using lib_servicios.modelos;
using Microsoft.EntityFrameworkCore;
using lib_servicios.interfaces;

namespace lib_servicios.implementaciones
{
    public class Conexion : DbContext, IConexion
    {
        public string? string_conexion { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(this.string_conexion!, p => { });
        }
        // AQUI
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Candidatos>()
                .Ignore("Venta");
        }


        public DbSet<Empresas>? Empresas { get; set; }
        public DbSet<Candidatos>? Candidatos { get; set; }
        public DbSet<Usuarios>? Usuarios { get; set; }
        public DbSet<Categorias>? Categorias { get; set; }
        public DbSet<Vacantes>? Vacantes { get; set; }
        public DbSet<HojasdeVida>? HojasdeVida { get; set; }
        public DbSet<Postulaciones>? Postulaciones { get; set; }
        public DbSet<Entrevistas>? Entrevistas { get; set; }
        public DbSet<Contratos>? Contratos { get; set; }
        public DbSet<Experiencias>? Experiencias { get; set; }
        public DbSet<Estudios>? Estudios { get; set; }
        public DbSet<Habilidades>? Habilidades { get; set; }
        public DbSet<CandidatoHabilidades>? CandidatoHabilidades { get; set; }
        public DbSet<Notificaciones>? Notificaciones { get; set; }
        public DbSet<Auditorias>? Auditorias { get; set; }
        public DbSet<Idiomas>? Idiomas { get; set; }
        public DbSet<CandidatoIdiomas>? CandidatoIdiomas { get; set; }
        public DbSet<Certificaciones>? Certificaciones { get; set; }
        public DbSet<ReferenciasLaborales>? ReferenciasLaborales { get; set; }
        public DbSet<Favoritos>? Favoritos { get; set; }
        public DbSet<Mensajes>? Mensajes { get; set; }
        public DbSet<Pagos>? Pagos { get; set; }
        public DbSet<Planes>? Planes { get; set; }
        public DbSet<EmpresaPlanes>? EmpresaPlanes { get; set; }
        public DbSet<Reportes>? Reportes { get; set; }
        public DbSet<Roles>? Roles { get; set; }
    }
}
