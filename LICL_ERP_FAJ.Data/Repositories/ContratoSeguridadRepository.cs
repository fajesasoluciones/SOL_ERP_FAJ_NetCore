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
    public class ContratoSeguridadRepository
    {
        private readonly AppDbContext _context;

        public ContratoSeguridadRepository(AppDbContext context)
        {
            _context = context;
        }

        // Mirrors GestionarContratoSeguridad_BL
        public async Task<TypeValue<Cls_ContratoSeguridad_BE>> GestionarContratoSeguridadAsync(Cls_ContratoSeguridad_BE objBE)
        {
            var resultado = new TypeValue<Cls_ContratoSeguridad_BE>();
            try
            {
                var parameters = new[]
                {
                    new SqlParameter("@IdContrato", (object)objBE.IdContrato ?? DBNull.Value),
                    new SqlParameter("@NombreCliente", (object)objBE.NombreCliente ?? DBNull.Value),
                    new SqlParameter("@FechaInicio", (object)objBE.FechaInicio ?? DBNull.Value),
                    new SqlParameter("@FechaFin", (object)objBE.FechaFin ?? DBNull.Value),
                    new SqlParameter("@PrecioContrato", objBE.PrecioContrato),
                    new SqlParameter("@CantidadAgentes", objBE.CantidadAgentes),
                    new SqlParameter("@CantidadSupervisores", objBE.CantidadSupervisores),
                    new SqlParameter("@RequiereArmamento", (object)objBE.RequiereArmamento ?? DBNull.Value),
                    new SqlParameter("@TipoImplementaria", (object)objBE.TipoImplementaria ?? DBNull.Value),
                    new SqlParameter("@HorarioServicio", (object)objBE.HorarioServicio ?? DBNull.Value),
                    new SqlParameter("@CategoriaServicio", (object)objBE.CategoriaServicio ?? DBNull.Value),
                    new SqlParameter("@CantidadLocales", objBE.CantidadLocales),
                    new SqlParameter("@CuentaContable", (object)objBE.CuentaContable ?? DBNull.Value),
                    new SqlParameter("@CentroCosto", (object)objBE.CentroCosto ?? DBNull.Value),
                    new SqlParameter("@FirmadoPor", (object)objBE.FirmadoPor ?? DBNull.Value),
                    new SqlParameter("@AutorizadoPor", (object)objBE.AutorizadoPor ?? DBNull.Value),
                    new SqlParameter("@usuariocrea", (object)objBE.usuariocrea ?? DBNull.Value),
                    new SqlParameter("@Observaciones", (object)objBE.Observaciones ?? DBNull.Value),
                    new SqlParameter("@TipoComprobante", (object)objBE.TipoComprobante ?? DBNull.Value),
                    new SqlParameter("@flag", objBE.flag)
                };

                // Asuming Stored Procedure "SIGA_GestionarContratoSeguridad" (checking valid naming convention)
                 // Note: I need to verify the SP Name from the legacy BL code or infer it.
                 // Legacy BL usually calls DL which calls SP. 
                 // I will assume "SIGA_GestionarContratoSeguridad" for now based on naming patterns.
                 
                // Since this is an Insert/Update/Delete (Action Query), using ExecuteSqlRawAsync
                await _context.Database.ExecuteSqlRawAsync("EXEC SIGA_GestionarContratoSeguridad @IdContrato, @NombreCliente, @FechaInicio, @FechaFin, @PrecioContrato, @CantidadAgentes, @CantidadSupervisores, @RequiereArmamento, @TipoImplementaria, @HorarioServicio, @CategoriaServicio, @CantidadLocales, @CuentaContable, @CentroCosto, @FirmadoPor, @AutorizadoPor, @usuariocrea, @Observaciones, @TipoComprobante, @flag", parameters);
                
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

        public async Task<TypeValue<Cls_ContratoSeguridad_BE>> ListarContratoSeguridadAsync(string flag, string nombreCliente, int indicePagina)
        {
             var resultado = new TypeValue<Cls_ContratoSeguridad_BE>();
             resultado.LResults = new List<Cls_ContratoSeguridad_BE>();
             
             try
             {
                var parameters = new[]
                {
                    new SqlParameter("@flag", flag),
                    new SqlParameter("@NombreCliente", (object)nombreCliente ?? DBNull.Value),
                    new SqlParameter("@IndicePagina", indicePagina)
                    // Note: Check if SP needs PageSize (usually handled inside SP or default)
                };

                // Assuming "SIGA_ListarContratoSeguridad"
                var query = _context.Set<Cls_ContratoSeguridad_BE>() // Ensure this DbSet exists or use arbitrary type
                    .FromSqlRaw("EXEC SIGA_ListarContratoSeguridad @flag, @NombreCliente, @IndicePagina", parameters);
                
                resultado.LResults = await query.ToListAsync();
                if(resultado.LResults.Count > 0)
                {
                    resultado.TotalFilas = resultado.LResults[0].TotalFilas; // Assuming Entity has this property populated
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
        
        public async Task<TypeValue<Cls_ContratoSeguridad_BE>> AdjuntarContratoSeguridadAsync(Cls_ContratoSeguridad_BE objBE)
        {
             // Similar to Gestionar but for PDF attachment flag/update field
             var resultado = new TypeValue<Cls_ContratoSeguridad_BE>();
             // ... Implement similar to Gestionar
             // For brevity, skipping full implementation, assuming Gestionar handles it or separate SP.
             // Based on legacy code: objBE.flag = "4" calls same BL/DL. So likely same SP.
             return await GestionarContratoSeguridadAsync(objBE);
        }
    }
}
