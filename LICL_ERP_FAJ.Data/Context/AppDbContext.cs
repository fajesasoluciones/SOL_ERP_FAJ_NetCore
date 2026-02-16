using LICL_ERP_FAJ.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace LICL_ERP_FAJ.Data.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Cls_Login_BE> LoginResults { get; set; }
        public DbSet<Cls_ContratoSeguridad_BE> ContratoSeguridadResults { get; set; }
        public DbSet<Cls_LocalSeguridad_BE> LocalSeguridadResults { get; set; }
        public DbSet<Cls_UnidadMedida_BE> UnidadMedidaResults { get; set; }
        public DbSet<Cls_UnidadMedidaSunat_BE> UnidadMedidaSunatResults { get; set; }
        public DbSet<Cls_Marca_BE> MarcaResults { get; set; }
        public DbSet<Cls_Familias_BE> FamiliaResults { get; set; }
        public DbSet<Cls_PlanContable_BE> PlanContableResults { get; set; }
        public DbSet<Cls_SubGenerica_BE> SubGenericaResults { get; set; }
        public DbSet<Cls_Especifica_BE> EspecificaResults { get; set; }
        public DbSet<Cls_CajaChica_BE> CajaChicaResults { get; set; }
        public DbSet<Cls_Banco_BE> BancoResults { get; set; }
        public DbSet<Cls_Trabajador_BE> TrabajadorResults { get; set; }
        public DbSet<Cls_Sede_BE> SedeResults { get; set; }
        public DbSet<Cls_Estructura_BE> EstructuraResults { get; set; }
        public DbSet<Cls_CategoriaContrato_BE> CategoriaContratoResults { get; set; }
        public DbSet<Cls_TipoCambio_BE> TipoCambioResults { get; set; }
        public DbSet<Cls_TipoComprobante_BE> TipoComprobanteResults { get; set; }
        public DbSet<Cls_Periodo_BE> PeriodoResults { get; set; }
        public DbSet<Cls_Producto_BE> ProductoResults { get; set; }
        public DbSet<Cls_Persona_BE> PersonaResults { get; set; }
        public DbSet<Cls_Requerimiento_BE> RequerimientoResults { get; set; }
        public DbSet<Cls_OrdenCompra_BE> OrdenCompraResults { get; set; }
        public DbSet<Cls_RegCompras_BE> RegComprasResults { get; set; }

        public DbSet<Cls_Cargo_BE> CargoResults { get; set; }
        public DbSet<Cls_Locales_BE> LocalesResults { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Cls_Login_BE>().HasNoKey();
            modelBuilder.Entity<Cls_ContratoSeguridad_BE>().HasNoKey();
            modelBuilder.Entity<Cls_LocalSeguridad_BE>().HasNoKey();
            modelBuilder.Entity<Cls_UnidadMedida_BE>().HasNoKey();
            modelBuilder.Entity<Cls_UnidadMedidaSunat_BE>().HasNoKey();
            modelBuilder.Entity<Cls_Marca_BE>().HasNoKey();
            modelBuilder.Entity<Cls_Familias_BE>().HasNoKey();
            modelBuilder.Entity<Cls_PlanContable_BE>().HasNoKey();
            modelBuilder.Entity<Cls_SubGenerica_BE>().HasNoKey();
            modelBuilder.Entity<Cls_Especifica_BE>().HasNoKey();
            modelBuilder.Entity<Cls_CajaChica_BE>().HasNoKey();
            modelBuilder.Entity<Cls_Banco_BE>().HasNoKey();
            modelBuilder.Entity<Cls_Trabajador_BE>().HasNoKey();
            modelBuilder.Entity<Cls_Sede_BE>().HasNoKey();
            modelBuilder.Entity<Cls_Estructura_BE>().HasNoKey();
            modelBuilder.Entity<Cls_CategoriaContrato_BE>().HasNoKey();
            modelBuilder.Entity<Cls_TipoCambio_BE>().HasNoKey();
            modelBuilder.Entity<Cls_TipoComprobante_BE>().HasNoKey();
            modelBuilder.Entity<Cls_Periodo_BE>().HasNoKey();
            modelBuilder.Entity<Cls_Producto_BE>().HasNoKey();
            modelBuilder.Entity<Cls_Persona_BE>().HasNoKey();
            modelBuilder.Entity<Cls_Requerimiento_BE>().HasNoKey();
            modelBuilder.Entity<Cls_OrdenCompra_BE>().HasNoKey();
            modelBuilder.Entity<Cls_RegCompras_BE>().HasNoKey();

            modelBuilder.Entity<Cls_Cargo_BE>().HasNoKey();
            modelBuilder.Entity<Cls_Locales_BE>().HasNoKey();
        }
    }
}
