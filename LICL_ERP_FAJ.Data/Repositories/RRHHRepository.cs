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
    public class RRHHRepository : IRRHHRepository
    {
        private readonly AppDbContext _context;

        public RRHHRepository(AppDbContext context)
        {
            _context = context;
        }

        // Trabajador
        public async Task<List<Cls_Trabajador_BE>> ListarTrabajador(string nombre, string dni)
        {
            try
            {
                var parameters = new[] 
                { 
                    new SqlParameter("@nombre", nombre ?? ""),
                    new SqlParameter("@dni", dni ?? "")
                };
                var query = _context.TrabajadorResults.FromSqlRaw("EXEC usp_RH_Trabajador_Listar @nombre, @dni", parameters);
                return await query.ToListAsync();
            }
            catch
            {
                return new List<Cls_Trabajador_BE>();
            }
        }

        public async Task<string> GuardarTrabajador(Cls_Trabajador_BE obj)
        {
             try
            {
                var parameters = new[]
                {
                    new SqlParameter("@CodigoTrabajador", obj.CodigoTrabajador ?? ""),
                    // Assuming basic update fields, in real scenario this would have many more
                    new SqlParameter("@FechaIngreso", obj.FechaIngreso)
                };
                await _context.Database.ExecuteSqlRawAsync("EXEC usp_RH_Trabajador_Guardar @CodigoTrabajador, @FechaIngreso", parameters);
                return "OK";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}
