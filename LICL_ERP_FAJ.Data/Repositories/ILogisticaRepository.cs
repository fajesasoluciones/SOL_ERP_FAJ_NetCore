using LICL_ERP_FAJ.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LICL_ERP_FAJ.Data.Repositories
{
    public interface ILogisticaRepository
    {
        // Producto
        Task<List<Cls_Producto_BE>> ListarProducto(string nombre);
        Task<string> GuardarProducto(Cls_Producto_BE obj);

        // Proveedor
        Task<List<Cls_Persona_BE>> ListarProveedor(string nombre, string ruc);
        Task<string> GuardarProveedor(Cls_Persona_BE obj);
        
        // Requerimiento
        Task<List<Cls_Requerimiento_BE>> ListarRequerimiento(string fechaIni, string fechaFin);
        Task<string> GuardarRequerimiento(Cls_Requerimiento_BE obj, List<Cls_Requerimiento_BE.Detalle> detalles);

        // Orden Compra
        Task<List<Cls_OrdenCompra_BE>> ListarOrdenCompra(string fechaIni, string fechaFin);
        Task<string> GuardarOrdenCompra(Cls_OrdenCompra_BE obj, List<Cls_OrdenCompra_BE.Detalle> detalles);

        // Registro Compras
        Task<List<Cls_RegCompras_BE>> ListarRegistroCompras(string periodo, string mes);
        Task<string> GuardarRegistroCompras(Cls_RegCompras_BE obj, List<Cls_RegCompras_BE.Deta_RegCompras> detalles);
    }
}
