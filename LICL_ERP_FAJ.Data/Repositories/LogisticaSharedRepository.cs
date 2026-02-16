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
    public class LogisticaSharedRepository
    {
        private readonly AppDbContext _context;

        public LogisticaSharedRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Cls_PlanContable_BE>> CboPlanContableAsync(string ops, string texto = null)
        {
             try
             {
                var parameters = new[] { new SqlParameter("@OPS", ops) };
                
                // Assuming SIGA_cboPlanContable is the SP
                var query = _context.PlanContableResults.FromSqlRaw("EXEC SIGA_cboPlanContable @OPS", parameters);
                
                var list = await query.ToListAsync();
                
                if (!string.IsNullOrEmpty(texto))
                {
                    list = list.Where(x => (x.Cuenta != null && x.Cuenta.Contains(texto)) || (x.NombreCuenta != null && x.NombreCuenta.Contains(texto))).ToList();
                }
                
                return list;
             }
             catch
             {
                 return new List<Cls_PlanContable_BE>();
             }
        }
        
        public async Task<List<Cls_SubGenerica_BE>> ListarSubGenericaAsync(string flag)
        {
             try
             {
                var parameters = new[] { new SqlParameter("@flag", flag) };
                var query = _context.SubGenericaResults.FromSqlRaw("EXEC SIGA_ListarSubGenerica @flag", parameters);
                return await query.ToListAsync();
             }
             catch
             {
                 return new List<Cls_SubGenerica_BE>();
             }
        }

        public async Task<List<Cls_Especifica_BE>> ListarEspecificaenFamiliaAsync(string flag, string subgenerica)
        {
             try
             {
                var parameters = new[] { 
                    new SqlParameter("@flag", flag),
                    new SqlParameter("@subgenerica", subgenerica)
                };
                var query = _context.EspecificaResults.FromSqlRaw("EXEC SIGA_ListarEspecificaenFamilia @flag, @subgenerica", parameters);
                return await query.ToListAsync();
             }
             catch
             {
                 return new List<Cls_Especifica_BE>();
             }
        }
    }
}
