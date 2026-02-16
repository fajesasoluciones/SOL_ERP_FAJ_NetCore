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
    public class LocalSeguridadRepository
    {
        private readonly AppDbContext _context;

        public LocalSeguridadRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<TypeValue<Cls_LocalSeguridad_BE>> GestionarLocalSeguridadAsync(Cls_LocalSeguridad_BE objBE)
        {
            var resultado = new TypeValue<Cls_LocalSeguridad_BE>();
            try
            {
                var parameters = new[]
                {
                    new SqlParameter("@IdContrato", (object)objBE.IdContrato ?? DBNull.Value),
                    new SqlParameter("@IdLocal", (object)objBE.IdLocal ?? DBNull.Value),
                    new SqlParameter("@DireccionServicio", (object)objBE.DireccionServicio ?? DBNull.Value),
                    new SqlParameter("@Coordenada", (object)objBE.Coordenada ?? DBNull.Value),
                    new SqlParameter("@CantidadAgentesLocal", objBE.CantidadAgentesLocal),
                    new SqlParameter("@horaEntrada", (object)objBE.horaEntrada ?? DBNull.Value),
                    new SqlParameter("@horaSalida", (object)objBE.horaSalida ?? DBNull.Value),
                    new SqlParameter("@HoraInicioRefrigerio", (object)objBE.HoraInicioRefrigerio ?? DBNull.Value),
                    new SqlParameter("@HoraFinRefrigerio", (object)objBE.HoraFinRefrigerio ?? DBNull.Value),
                    new SqlParameter("@usuariocrea", (object)objBE.usuariocrea ?? DBNull.Value),
                    new SqlParameter("@flag", objBE.flag)
                };

                 // Assuming "SIGA_GestionarLocalSeguridad"
                await _context.Database.ExecuteSqlRawAsync("EXEC SIGA_GestionarLocalSeguridad @IdContrato, @IdLocal, @DireccionServicio, @Coordenada, @CantidadAgentesLocal, @horaEntrada, @horaSalida, @HoraInicioRefrigerio, @HoraFinRefrigerio, @usuariocrea, @flag", parameters);
                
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

        public async Task<TypeValue<Cls_LocalSeguridad_BE>> ListarLocalSeguridadAsync(string flag, string idContrato, int indicePagina)
        {
             var resultado = new TypeValue<Cls_LocalSeguridad_BE>();
             resultado.LResults = new List<Cls_LocalSeguridad_BE>();
             
             try
             {
                var parameters = new[]
                {
                    new SqlParameter("@flag", flag),
                    new SqlParameter("@IdContrato", (object)idContrato ?? DBNull.Value),
                    new SqlParameter("@IndicePagina", indicePagina)
                };

                // Assuming "SIGA_ListarLocalSeguridad"
                var query = _context.Set<Cls_LocalSeguridad_BE>() 
                    .FromSqlRaw("EXEC SIGA_ListarLocalSeguridad @flag, @IdContrato, @IndicePagina", parameters);
                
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
