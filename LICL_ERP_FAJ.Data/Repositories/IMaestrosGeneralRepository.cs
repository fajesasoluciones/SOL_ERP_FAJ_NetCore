using LICL_ERP_FAJ.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LICL_ERP_FAJ.Data.Repositories
{
    public interface IMaestrosGeneralRepository
    {
        // Estructura
        Task<List<Cls_Estructura_BE>> ListarEstructura(string nombre);
        Task<string> GuardarEstructura(Cls_Estructura_BE obj);

        // Cargos
        Task<List<Cls_Cargo_BE>> ListarCargos(string nombre);
        Task<string> GuardarCargo(Cls_Cargo_BE obj);
        
        // Locales
        Task<List<Cls_Locales_BE>> ListarLocales(string nombre);
        Task<string> GuardarLocal(Cls_Locales_BE obj);
    }
}
