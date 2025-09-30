using BlazorApp1.Data.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;


namespace BlazorApp1.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // Existentes
    public DbSet<SaldoEmpresa> SaldoEmpresas { get; set; }
    public DbSet<IngresoN> IngresosN { get; set; }
    public DbSet<Registros> Registros { get; set; }
    public DbSet<ReporteDiarioModel> ReporteDiarioModels { get; set; }
    public DbSet<Notificacion> Notificaciones { get; set; }
    public DbSet<NotificacionUsuario> NotificacionUsuarios { get; set; }
    public DbSet<Banco> Bancos { get; set; }

    // Agregados para el componente Registro
    public DbSet<Clientes> Clientes { get; set; }
    public DbSet<Asunto> Asuntos { get; set; }
    
    // Nuevos para el componente de AutorizarIngresosEgresos
    public DbSet<Ingreso> Ingresos { get; set; }
    public DbSet<Egreso> Egresos { get; set; }
    public DbSet<UserLogin> UserLogin { get; set; }  // Singular

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Configuración para IngresoN
        builder.Entity<IngresoN>().ToTable("IngresoN", "Identity");
        
        // Configurar precisiones para decimales
        builder.Entity<IngresoN>()
            .Property(i => i.MontoEfectivo)
            .HasPrecision(18, 2);
        
        builder.Entity<IngresoN>()
            .Property(i => i.MontoDepositoEfectivo)
            .HasPrecision(18, 2);
            
        builder.Entity<IngresoN>()
            .Property(i => i.MontoDepositoTransferencia)
            .HasPrecision(18, 2);
            
        builder.Entity<IngresoN>()
            .Property(i => i.MontoCheque)
            .HasPrecision(18, 2);
            
        // Configuración para Ingreso y Egreso
        builder.Entity<Ingreso>().ToTable("Ingreso", "Identity");
        builder.Entity<Egreso>().ToTable("Egreso", "Identity");
        
        // Configurar precisiones para decimales en Ingreso
        builder.Entity<Ingreso>()
            .Property(i => i.Valor)
            .HasPrecision(18, 2);
            
        // Configurar precisiones para decimales en Egreso
        builder.Entity<Egreso>()
            .Property(e => e.Valor)
            .HasPrecision(18, 2);
    }
}