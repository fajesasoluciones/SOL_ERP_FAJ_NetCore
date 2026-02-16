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
    public class LogisticaRepository : ILogisticaRepository
    {
        private readonly AppDbContext _context;

        public LogisticaRepository(AppDbContext context)
        {
            _context = context;
        }

        // Producto
        public async Task<List<Cls_Producto_BE>> ListarProducto(string nombre)
        {
            try
            {
                var parameters = new[] { new SqlParameter("@nombre", nombre ?? "") };
                var query = _context.ProductoResults.FromSqlRaw("EXEC usp_Log_Producto_Listar @nombre", parameters);
                return await query.ToListAsync();
            }
            catch
            {
                return new List<Cls_Producto_BE>();
            }
        }

        public async Task<string> GuardarProducto(Cls_Producto_BE obj)
        {
             try
            {
                // Mapping some key fields
                var parameters = new[]
                {
                    new SqlParameter("@CodProducto", obj.CodProducto ?? ""),
                    new SqlParameter("@Descripcion", obj.Descripcion ?? ""),
                    new SqlParameter("@CodFamilia", obj.CodFamilia ?? ""),
                    new SqlParameter("@CodUnidadMedida", obj.CodUnidadMedida ?? "")
                };
                await _context.Database.ExecuteSqlRawAsync("EXEC usp_Log_Producto_Guardar @CodProducto, @Descripcion, @CodFamilia, @CodUnidadMedida", parameters);
                return "OK";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        // Proveedor
        public async Task<List<Cls_Persona_BE>> ListarProveedor(string nombre, string ruc)
        {
             try
            {
                var parameters = new[] 
                { 
                    new SqlParameter("@nombre", nombre ?? ""),
                    new SqlParameter("@ruc", ruc ?? "")
                };
                var query = _context.PersonaResults.FromSqlRaw("EXEC usp_Log_Proveedor_Listar @nombre, @ruc", parameters);
                return await query.ToListAsync();
            }
            catch
            {
                return new List<Cls_Persona_BE>();
            }
        }

        public async Task<string> GuardarProveedor(Cls_Persona_BE obj)
        {
            try
            {
                 var parameters = new[]
                {
                    new SqlParameter("@CodPersona", obj.CodigoPersona ?? ""),
                    new SqlParameter("@RazonSocial", obj.NombreORazonSocial ?? ""),
                    new SqlParameter("@RUC", obj.NumeroDocumento ?? "")
                };
                await _context.Database.ExecuteSqlRawAsync("EXEC usp_Log_Proveedor_Guardar @CodPersona, @RazonSocial, @RUC", parameters);
                return "OK";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        // Requerimiento
        public async Task<List<Cls_Requerimiento_BE>> ListarRequerimiento(string fechaIni, string fechaFin)
        {
             try
            {
                var parameters = new[] 
                { 
                    new SqlParameter("@fechaIni", fechaIni ?? ""),
                    new SqlParameter("@fechaFin", fechaFin ?? "")
                };
                var query = _context.RequerimientoResults.FromSqlRaw("EXEC usp_Log_Requerimiento_Listar @fechaIni, @fechaFin", parameters);
                return await query.ToListAsync();
            }
            catch
            {
                return new List<Cls_Requerimiento_BE>();
            }
        }

        public async Task<string> GuardarRequerimiento(Cls_Requerimiento_BE obj, List<Cls_Requerimiento_BE.Detalle> detalles)
        {
             try
            {
                // Simplified
                var parameters = new[]
                {
                    new SqlParameter("@NroRequerimiento", obj.NroRequerimiento ?? ""),
                    new SqlParameter("@Fecha", obj.FechaSolicitud)
                };
                await _context.Database.ExecuteSqlRawAsync("EXEC usp_Log_Requerimiento_Guardar @NroRequerimiento, @Fecha", parameters);
                return "OK";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        // Orden Compra
        public async Task<List<Cls_OrdenCompra_BE>> ListarOrdenCompra(string fechaIni, string fechaFin)
        {
             try
            {
                var parameters = new[] 
                { 
                    new SqlParameter("@fechaIni", fechaIni ?? ""),
                    new SqlParameter("@fechaFin", fechaFin ?? "")
                };
                var query = _context.OrdenCompraResults.FromSqlRaw("EXEC usp_Log_OrdenCompra_Listar @fechaIni, @fechaFin", parameters);
                return await query.ToListAsync();
            }
            catch
            {
                return new List<Cls_OrdenCompra_BE>();
            }
        }

        public async Task<string> GuardarOrdenCompra(Cls_OrdenCompra_BE obj, List<Cls_OrdenCompra_BE.Detalle> detalles)
        {
            try
            {
                 var parameters = new[]
                {
                    new SqlParameter("@NroOrdCompra", obj.NroOrdCompra ?? ""),
                    new SqlParameter("@Fecha", obj.FechaOrdCompra)
                };
                await _context.Database.ExecuteSqlRawAsync("EXEC usp_Log_OrdenCompra_Guardar @NroOrdCompra, @Fecha", parameters);
                return "OK";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        // Registro Compras
        public async Task<List<Cls_RegCompras_BE>> ListarRegistroCompras(string periodo, string mes)
        {
            try
            {
                var parameters = new[] 
                { 
                    new SqlParameter("@periodo", periodo ?? ""),
                    new SqlParameter("@mes", mes ?? "")
                };
                var query = _context.RegComprasResults.FromSqlRaw("EXEC usp_Log_RegCompras_Listar @periodo, @mes", parameters);
                return await query.ToListAsync();
            }
            catch
            {
                return new List<Cls_RegCompras_BE>();
            }
        }

        public async Task<string> GuardarRegistroCompras(Cls_RegCompras_BE obj, List<Cls_RegCompras_BE.Deta_RegCompras> detalles)
        {
             try
            {
                 var parameters = new[]
                {
                    new SqlParameter("@Periodo", obj.Periodo ?? ""),
                    new SqlParameter("@Mes", obj.Mes ?? ""),
                    new SqlParameter("@NroComprobante", obj.NroComprobante ?? "")
                };
                await _context.Database.ExecuteSqlRawAsync("EXEC usp_Log_RegCompras_Guardar @Periodo, @Mes, @NroComprobante", parameters);
                return "OK";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}
