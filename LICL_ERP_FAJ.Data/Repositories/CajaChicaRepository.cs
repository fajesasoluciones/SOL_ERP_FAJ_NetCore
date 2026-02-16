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
    public class CajaChicaRepository
    {
        private readonly AppDbContext _context;

        public CajaChicaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<TypeValue<Cls_CajaChica_BE>> GrabarCajaChicaAsync(Cls_CajaChica_BE objBE)
        {
            var resultado = new TypeValue<Cls_CajaChica_BE>();
            try
            {
               var parameters = new[] {
                    new SqlParameter("@idCajachica", (object)objBE.idCajachica ?? DBNull.Value),
                    new SqlParameter("@Descripcion", (object)objBE.Descripcion ?? DBNull.Value),
                    new SqlParameter("@importeasignado", objBE.importeasignado),
                    new SqlParameter("@idSede", (object)objBE.idSede ?? DBNull.Value),
                    new SqlParameter("@idArea", (object)objBE.idArea ?? DBNull.Value),
                    new SqlParameter("@idCuentaContable", (object)objBE.idCuentaContable ?? DBNull.Value),
                    new SqlParameter("@idResponsable", (object)objBE.idResponsable ?? DBNull.Value),
                    new SqlParameter("@TipoCaja", (object)objBE.TipoCaja ?? DBNull.Value),
                    new SqlParameter("@MontoMaxComprobante", objBE.MontoMaxComprobante),
                    new SqlParameter("@usuariocrea", (object)objBE.usuariocrea ?? DBNull.Value),
                    new SqlParameter("@flag", objBE.flag)
               };

               await _context.Database.ExecuteSqlRawAsync("EXEC SIGA_GrabarCajaChica @idCajachica, @Descripcion, @importeasignado, @idSede, @idArea, @idCuentaContable, @idResponsable, @TipoCaja, @MontoMaxComprobante, @usuariocrea, @flag", parameters);
                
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

        public async Task<TypeValue<Cls_CajaChica_BE>> ObtenerCajaChicaAsync(string search, string flag, int indicePagina)
        {
             var resultado = new TypeValue<Cls_CajaChica_BE>();
             resultado.LResults = new List<Cls_CajaChica_BE>();
             try
             {
                var parameters = new[]
                {
                    new SqlParameter("@flag", flag),
                    new SqlParameter("@Search", (object)search ?? DBNull.Value),
                    new SqlParameter("@IndicePagina", indicePagina)
                };

                var query = _context.CajaChicaResults
                    .FromSqlRaw("EXEC SIGA_ObtenerCajaChica @flag, @Search, @IndicePagina", parameters);
                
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
    }
}
