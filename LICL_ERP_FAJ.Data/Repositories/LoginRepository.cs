using LICL_ERP_FAJ.Core.Common;
using LICL_ERP_FAJ.Core.Entities;
using LICL_ERP_FAJ.Data.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace LICL_ERP_FAJ.Data.Repositories
{
    public class LoginRepository
    {
        private readonly AppDbContext _context;

        public LoginRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<TypeValue<Cls_Login_BE>> Obt_LocalesDeSeguridadAsync(Cls_Login_BE objloc_BE)
        {
            var result = new TypeValue<Cls_Login_BE>() { LResults = new List<Cls_Login_BE>(), Exito = true };
            try
            {
                var codEmpleadoParam = new SqlParameter("@CodEmpleado", objloc_BE.CodEmpleado ?? (object)DBNull.Value);
                var tipoConParam = new SqlParameter("@TipoCon", objloc_BE.TipoCon ?? (object)DBNull.Value);

                var data = await _context.LoginResults
                    .FromSqlRaw("EXEC SIGA_Obt_Locales @CodEmpleado, @TipoCon", codEmpleadoParam, tipoConParam)
                    .ToListAsync();

                result.LResults = data;
            }
            catch (Exception ex)
            {
                result.Exito = false;
                result.Mensaje = ex.Message;
            }
            return result;
        }
    }
}
