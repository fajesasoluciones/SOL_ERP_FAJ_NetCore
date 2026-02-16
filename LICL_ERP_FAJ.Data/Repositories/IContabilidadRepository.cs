using LICL_ERP_FAJ.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LICL_ERP_FAJ.Data.Repositories
{
    public interface IContabilidadRepository
    {
        // Plan Contable
        Task<List<Cls_PlanContable_BE>> ListarPlanContable(string cuenta, string nombreCuenta, string orden);
        Task<Cls_PlanContable_BE> GetPlanContable(string cuenta);
        Task<string> GuardarPlanContable(Cls_PlanContable_BE obj, List<Cls_PlanContableDetalle_BE> detalles);
        Task<string> DeletePlanContable(string cuenta, string usuario);
        Task<List<Cls_PlanContableNivel_BE>> ListarNivel(string ops);
        Task<List<Cls_PlanContableSunat_BE>> ListarPlanContableSunat(string ops);
        Task<List<Cls_PlanContableTipo_BE>> ListarPlanContableTipo(string ops);
        
        // Tipo Cambio
        Task<List<Cls_TipoCambio_BE>> ListarTipoCambio(string anio, string mes, string tipo);
        Task<string> GuardarTipoCambio(Cls_TipoCambio_BE obj);

        // Tipo Comprobante
        Task<List<Cls_TipoComprobante_BE>> ListarTipoComprobante();

        // Periodo
        Task<List<Cls_Periodo_BE>> ListarPeriodo(string flag);
    }
}
