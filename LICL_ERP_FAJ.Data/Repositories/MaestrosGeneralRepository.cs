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
    public class MaestrosGeneralRepository : IMaestrosGeneralRepository
    {
        private readonly AppDbContext _context;

        public MaestrosGeneralRepository(AppDbContext context)
        {
            _context = context;
        }

        // Estructura
        public async Task<List<Cls_Estructura_BE>> ListarEstructura(string nombre)
        {
            try
            {
                var parameters = new[] { new SqlParameter("@nombre", nombre ?? "") };
                var query = _context.EstructuraResults.FromSqlRaw("EXEC usp_Mae_Estructura_Listar @nombre", parameters);
                return await query.ToListAsync();
            }
            catch
            {
                return new List<Cls_Estructura_BE>();
            }
        }

        public async Task<string> GuardarEstructura(Cls_Estructura_BE obj)
        {
             try
            {
                var parameters = new[]
                {
                    new SqlParameter("@CodigoEstructura", obj.CodigoEstructura ?? ""),
                    new SqlParameter("@Descripcion", obj.Descripcion ?? ""),
                    new SqlParameter("@Dependencia", obj.Dependencia ?? "")
                };
                await _context.Database.ExecuteSqlRawAsync("EXEC usp_Mae_Estructura_Guardar @CodigoEstructura, @Descripcion, @Dependencia", parameters);
                return "OK";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        // Cargos
        public async Task<List<Cls_Cargo_BE>> ListarCargos(string nombre)
        {
             try
            {
                var parameters = new[] { new SqlParameter("@nombre", nombre ?? "") };
                var query = _context.CargoResults.FromSqlRaw("EXEC usp_Mae_Cargo_Listar @nombre", parameters);
                return await query.ToListAsync();
            }
            catch
            {
                return new List<Cls_Cargo_BE>();
            }
        }

        public async Task<string> GuardarCargo(Cls_Cargo_BE obj)
        {
            try
            {
                 var parameters = new[]
                {
                    new SqlParameter("@cargo", obj.cargo ?? ""),
                    new SqlParameter("@descripcion", obj.descripcion ?? "")
                };
                await _context.Database.ExecuteSqlRawAsync("EXEC usp_Mae_Cargo_Guardar @cargo, @descripcion", parameters);
                return "OK";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        // Locales
        public async Task<List<Cls_Locales_BE>> ListarLocales(string nombre)
        {
             try
            {
                var parameters = new[] 
                { 
                    new SqlParameter("@nombre", nombre ?? "")
                };
                var query = _context.LocalesResults.FromSqlRaw("EXEC usp_Mae_Local_Listar @nombre", parameters);
                return await query.ToListAsync();
            }
            catch
            {
                return new List<Cls_Locales_BE>();
            }
        }

        public async Task<string> GuardarLocal(Cls_Locales_BE obj)
        {
            try
            {
                 var parameters = new[]
                {
                    new SqlParameter("@CodLocal", obj.CodLocal ?? ""),
                    new SqlParameter("@NomLocal", obj.NomLocal ?? ""),
                    new SqlParameter("@DirLocal", obj.DirLocal ?? "")
                };
                await _context.Database.ExecuteSqlRawAsync("EXEC usp_Mae_Local_Guardar @CodLocal, @NomLocal, @DirLocal", parameters);
                return "OK";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}
