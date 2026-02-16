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
    public class MarcaRepository
    {
        private readonly AppDbContext _context;

        public MarcaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<TypeValue<Cls_Marca_BE>> GestionarMarcaAsync(Cls_Marca_BE objBE)
        {
            var resultado = new TypeValue<Cls_Marca_BE>();
            try
            {
                var parameters = new[]
                {
                    new SqlParameter("@CodMarca", (object)objBE.CodMarca ?? DBNull.Value),
                    new SqlParameter("@Descripcion", (object)objBE.Descripcion ?? DBNull.Value),
                    new SqlParameter("@activo", (object)objBE.activo ?? DBNull.Value),
                    new SqlParameter("@flag", objBE.flag)
                };

                await _context.Database.ExecuteSqlRawAsync("EXEC SIGA_GestionarMarca @CodMarca, @Descripcion, @activo, @flag", parameters);
                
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

        public async Task<TypeValue<Cls_Marca_BE>> ListarMarcaAsync(string flag, string descripcion, int indicePagina)
        {
             var resultado = new TypeValue<Cls_Marca_BE>();
             resultado.LResults = new List<Cls_Marca_BE>();
             try
             {
                var parameters = new[]
                {
                    new SqlParameter("@flag", flag),
                    new SqlParameter("@Descripcion", (object)descripcion ?? DBNull.Value),
                    new SqlParameter("@IndicePagina", indicePagina)
                };

                var query = _context.MarcaResults
                    .FromSqlRaw("EXEC SIGA_ListarMarca @flag, @Descripcion, @IndicePagina", parameters);
                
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
