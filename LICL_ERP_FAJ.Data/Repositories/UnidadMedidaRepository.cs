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
    public class UnidadMedidaRepository
    {
        private readonly AppDbContext _context;

        public UnidadMedidaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<TypeValue<Cls_UnidadMedida_BE>> GestionarUnidadMedidaAsync(Cls_UnidadMedida_BE objBE)
        {
            var resultado = new TypeValue<Cls_UnidadMedida_BE>();
            try
            {
                var parameters = new[]
                {
                    new SqlParameter("@CodUnidadMedida", (object)objBE.CodUnidadMedida ?? DBNull.Value),
                    new SqlParameter("@CodSunat", (object)objBE.CodSunat ?? DBNull.Value),
                    new SqlParameter("@Descripcion", (object)objBE.Descripcion ?? DBNull.Value),
                    new SqlParameter("@flag", objBE.flag)
                };

                // SP Name assumption: SIGA_GestionarUnidadMedida
                await _context.Database.ExecuteSqlRawAsync("EXEC SIGA_GestionarUnidadMedida @CodUnidadMedida, @CodSunat, @Descripcion, @flag", parameters);
                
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

        public async Task<TypeValue<Cls_UnidadMedida_BE>> ListarUnidadMedidaAsync(string flag, string descripcion, int indicePagina)
        {
             var resultado = new TypeValue<Cls_UnidadMedida_BE>();
             resultado.LResults = new List<Cls_UnidadMedida_BE>();
             try
             {
                var parameters = new[]
                {
                    new SqlParameter("@flag", flag),
                    new SqlParameter("@Descripcion", (object)descripcion ?? DBNull.Value),
                    new SqlParameter("@IndicePagina", indicePagina)
                };

                var query = _context.UnidadMedidaResults
                    .FromSqlRaw("EXEC SIGA_ListarUnidadMedida @flag, @Descripcion, @IndicePagina", parameters);
                
                resultado.LResults = await query.ToListAsync();
                if(resultado.LResults.Count > 0)
                {
                    if (resultado.LResults[0] != null) // Check if instance is valid
                    {
                         // Assuming TotalFilas is now in Common_BE (which UnidadMedida_BE inherits from)
                        resultado.TotalFilas = resultado.LResults[0].TotalFilas; 
                        resultado.Exito = true;
                    }
                }
             }
             catch(Exception ex)
             {
                 resultado.Mensaje = ex.Message;
                 resultado.Exito = false;
             }
             return resultado;
        }

        public async Task<TypeValue<Cls_UnidadMedidaSunat_BE>> ListarUnidadMedidaSunatAsync(string flag)
        {
            var resultado = new TypeValue<Cls_UnidadMedidaSunat_BE>();
             resultado.LResults = new List<Cls_UnidadMedidaSunat_BE>();
             try
             {
                var parameters = new[] { new SqlParameter("@flag", flag) };
                var query = _context.UnidadMedidaSunatResults
                    .FromSqlRaw("EXEC SIGA_ListarUnidadMedidaSunat @flag", parameters);
                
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
