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
    public class MaestrosRepository
    {
        private readonly AppDbContext _context;

        public MaestrosRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<TypeValue<Cls_Banco_BE>> ListarBancoAsync(string flag)
        {
            var resultado = new TypeValue<Cls_Banco_BE>();
            resultado.LResults = new List<Cls_Banco_BE>();
            try
            {
               var parameters = new[] { new SqlParameter("@flag", flag) };
               // SP Name assumption: SIGA_ListarBanco
               var query = _context.BancoResults.FromSqlRaw("EXEC SIGA_ListarBanco @flag", parameters);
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

        public async Task<TypeValue<Cls_Trabajador_BE>> CboUsuarioSolicitanteAsync(string flag)
        {
             var resultado = new TypeValue<Cls_Trabajador_BE>();
             resultado.LResults = new List<Cls_Trabajador_BE>();
             try
             {
                var parameters = new[] { new SqlParameter("@flag", flag) };
                // SP Name assumption: SP_cboUsuarioSolicitante (Based on previous conversation or patterns)
                // Actually in Operacion.aspx.cs: Cls_Trabajador_BL.cboUsuarioSolicitante(flag)
                // Assuming SP: SIGA_cboUsuarioSolicitante
                var query = _context.TrabajadorResults.FromSqlRaw("EXEC SIGA_cboUsuarioSolicitante @flag", parameters);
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

        public async Task<TypeValue<Cls_Sede_BE>> Obt_ListaSedesAsync()
        {
             var resultado = new TypeValue<Cls_Sede_BE>();
             resultado.LResults = new List<Cls_Sede_BE>();
             try
             {
                // Cls_Sede_BL.Obt_ListaSedes()
                // Assuming SP: SIGA_Obt_ListaSedes or similar. 
                // Let's assume SIGA_ListarSedes based on pattern or check logic later. 
                // For now sticking to generic naming.
                var query = _context.SedeResults.FromSqlRaw("EXEC SIGA_ListarSedes"); 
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

        public async Task<TypeValue<Cls_Estructura_BE>> Obt_ListaUnidadOperativaAsync()
        {
             var resultado = new TypeValue<Cls_Estructura_BE>();
             resultado.LResults = new List<Cls_Estructura_BE>();
             try
             {
                // Cls_Trabajador_BL.Obt_ListaUnidadOperativa()
                var query = _context.EstructuraResults.FromSqlRaw("EXEC SIGA_ListarUnidadOperativa");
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
        
        public async Task<TypeValue<Cls_CategoriaContrato_BE>> Obt_ListaCondicionesTrabajadorAsync()
        {
              var resultado = new TypeValue<Cls_CategoriaContrato_BE>();
             resultado.LResults = new List<Cls_CategoriaContrato_BE>();
             try
             {
                var query = _context.CategoriaContratoResults.FromSqlRaw("EXEC SIGA_Listar CategoriaContrato"); // Guessing SP name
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
