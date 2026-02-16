using LICL_ERP_FAJ.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LICL_ERP_FAJ.Data.Repositories
{
    public interface IRRHHRepository
    {
        // Trabajador
        Task<List<Cls_Trabajador_BE>> ListarTrabajador(string nombre, string dni);
        Task<string> GuardarTrabajador(Cls_Trabajador_BE obj);
    }
}
