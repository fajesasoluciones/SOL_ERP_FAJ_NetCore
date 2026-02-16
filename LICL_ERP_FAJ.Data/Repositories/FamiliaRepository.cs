using LICL_ERP_FAJ.Core.Entities;
using LICL_ERP_FAJ.Core.Common;
using LICL_ERP_FAJ.Data.Context;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using System.Data;
using System;
using System.Linq;

namespace LICL_ERP_FAJ.Data.Repositories
{
    public class FamiliaRepository
    {
        private readonly AppDbContext _context;

        public FamiliaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<TypeValue<Cls_Familias_BE>> GrabarFamiliaAsync(Cls_Familias_BE objBE)
        {
            var resultado = new TypeValue<Cls_Familias_BE>();
            try
            {
               var parameters = new[] {
                    new SqlParameter("@Especifica", (object)objBE.Especifica ?? DBNull.Value),
                    new SqlParameter("@CodFamilia", (object)objBE.CodFamilia ?? DBNull.Value),
                    new SqlParameter("@Descripcion", (object)objBE.Descripcion ?? DBNull.Value),
                    new SqlParameter("@CuentaGastos", (object)objBE.CuentaGastos ?? DBNull.Value),
                    new SqlParameter("@CuentaGastosVentas", (object)objBE.CuentaGastosVentas ?? DBNull.Value),
                    new SqlParameter("@CuentaProvision", (object)objBE.CuentaProvision ?? DBNull.Value),
                    new SqlParameter("@CuentaConsumo", (object)objBE.CuentaConsumo ?? DBNull.Value),
                    new SqlParameter("@CuentaRevaluacion", (object)objBE.CuentaRevaluacion ?? DBNull.Value),
                    new SqlParameter("@CuentaEnajenacion", (object)objBE.CuentaEnajenacion ?? DBNull.Value),
                    new SqlParameter("@CuentaRevalEnajenacion", (object)objBE.CuentaRevalEnajenacion ?? DBNull.Value),
                    new SqlParameter("@CuentaEntregaEnajenacion", (object)objBE.CuentaEntregaEnajenacion ?? DBNull.Value),
                    new SqlParameter("@CuentaEntregaRevalEnajenacion", (object)objBE.CuentaEntregaRevalEnajenacion ?? DBNull.Value),
                    new SqlParameter("@CuentaTransitoSuministro", (object)objBE.CuentaTransitoSuministro ?? DBNull.Value),
                    new SqlParameter("@CuentaTransitoActivo", (object)objBE.CuentaTransitoActivo ?? DBNull.Value),
                    new SqlParameter("@DepreciacionAnual", objBE.DepreciacionAnual),
                    new SqlParameter("@CuentaOrdenDebe", (object)objBE.CuentaOrdenDebe ?? DBNull.Value),
                    new SqlParameter("@CuentaOrdenHaber", (object)objBE.CuentaOrdenHaber ?? DBNull.Value),
                    new SqlParameter("@DepreciacionAnualReval", objBE.DepreciacionAnualReval),
                    new SqlParameter("@activo", (object)objBE.activo ?? DBNull.Value),
                    new SqlParameter("@usuariocrea", (object)objBE.usuariocrea ?? DBNull.Value),
                    new SqlParameter("@flag", objBE.flag)
                };

                await _context.Database.ExecuteSqlRawAsync("EXEC SIGA_GrabarFamilia @Especifica, @CodFamilia, @Descripcion, @CuentaGastos, @CuentaGastosVentas, @CuentaProvision, @CuentaConsumo, @CuentaRevaluacion, @CuentaEnajenacion, @CuentaRevalEnajenacion, @CuentaEntregaEnajenacion, @CuentaEntregaRevalEnajenacion, @CuentaTransitoSuministro, @CuentaTransitoActivo, @DepreciacionAnual, @CuentaOrdenDebe, @CuentaOrdenHaber, @DepreciacionAnualReval, @activo, @usuariocrea, @flag", parameters);
                
                resultado.Mensaje = "OK";
                resultado.Exito = true;
            }
            catch (Exception ex)
            {
                resultado.Mensaje = ex.Message;
                resultado.Exito = false;
            }
            return resultado;
        }

        public async Task<TypeValue<Cls_Familias_BE>> ListarMaestroFamiliaAsync(string flag, string descripcion, string especifica, int indicePagina)
        {
             var resultado = new TypeValue<Cls_Familias_BE>();
             resultado.LResults = new List<Cls_Familias_BE>();
             try
             {
                var parameters = new[]
                {
                    new SqlParameter("@flag", flag),
                    new SqlParameter("@Descripcion", (object)descripcion ?? DBNull.Value),
                    new SqlParameter("@Especifica", (object)especifica ?? DBNull.Value),
                    new SqlParameter("@IndicePagina", indicePagina)
                };

                var query = _context.FamiliaResults
                    .FromSqlRaw("EXEC SIGA_ListarMaestroFamilia @flag, @Descripcion, @Especifica, @IndicePagina", parameters);
                
                resultado.LResults = await query.ToListAsync();
                if(resultado.LResults.Count > 0)
                {
                    resultado.TotalFilas = resultado.LResults[0].TotalFilas; 
                    resultado.Exito = true;
                }
             }
             catch(Exception ex)
             {
                 resultado.Mensaje = ex.Message;
                 resultado.Exito = false;
             }
             return resultado;
        }
        
        public async Task<TypeValue<Cls_Familias_BE>> MaestroFamiliaAsync(string codFamilia, string flag)
        {
             var resultado = new TypeValue<Cls_Familias_BE>();
             resultado.LResults = new List<Cls_Familias_BE>();
             try
             {
                var parameters = new[]
                {
                    new SqlParameter("@CodFamilia", codFamilia),
                    new SqlParameter("@flag", flag)
                };

                // NOTE: Method returns TypeValue list but only one item expected. 
                // SP likely returns columns matching BE.
                var query = _context.FamiliaResults
                    .FromSqlRaw("EXEC SIGA_MaestroFamilia @CodFamilia, @flag", parameters);
                
                resultado.LResults = await query.ToListAsync();
                resultado.Exito = true;
             }
             catch(Exception ex)
             {
                 resultado.Mensaje = ex.Message;
                 resultado.Exito = false;
             }
             return resultado;
        }
        
    }
}
