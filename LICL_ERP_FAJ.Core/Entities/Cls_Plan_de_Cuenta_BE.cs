using LICL_ERP_FAJ.Core.Common;
using System.Collections.Generic;
using System.Drawing;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_Plan_de_Cuenta_BE : Cls_Common_BE
    {
        public string FechaVencimiento { get; set; }
        public string FlujoEfectivo { get; set; }
        public string Banco { get; set; }
        public string CodigoPlanCuenta { get; set; }
        public string Nivel_Saldo { get; set; }
        public string Documento_ref2 { get; set; }
        public string Tipo_medio_pago { get; set; }
        public string Registro_de_cuenta { get; set; }
        public string Moneda_referencia { get; set; }
        public string Cuenta_de_abono { get; set; }
        public string Cuenta_cargo { get; set; }
        public string UnidadNegocio { get; set; }
        public string CodigoEmpresa { get; set; }
        public string CodigoCuenta { get; set; }
        public string UsuarioRegistra { get; set; }
        public string FechaRegistra { get; set; }
        public string TipoCuenta { get; set; }
        public string TipoAnexo { get; set; }
        public string TipoAnexoReferencia { get; set; }
        public string CodigoTasa { get; set; }
        public string CentroCosto { get; set; }
        public string Documento { get; set; }
        //para los combos
        public string Cod_Tabla { get; set; }
        public string Des_Larga { get; set; }
        //nuevos campos para el select
        public string BancoE { get; set; }
        public string CentroCostoE { get; set; }
        public string CodigoCuentaDes { get; set; }
        public string CodigoTasaDes { get; set; }
        public string DocumentoE { get; set; }
        public string DocumentoRefE { get; set; }
        public string FechaVencimientoE { get; set; }
        public string FlujoEfectivoE { get; set; }
        public string MonedaRefDes { get; set; }
        public string NivelSaldoDes { get; set; }
        public string RegistroDeCuentaDes { get; set; }
        public string TipoMedioPagoE { get; set; }
        public string TipoAnexoDes { get; set; }
        public string TipoAnexoReferenciaDes { get; set; }
        public string TipoCuentaDes { get; set; }
        public Cls_PlanContableNivel_BE PlanContableNivel { get; set; }
        public Cls_PlanContableSunat_BE PlanContableSunat { get; set; }
        public List<Cls_PlanContableDetalle_BE> Detalle { get; set; }


    }
    public class Cls_PlanContableNivel_BE
    {
        public string orden { get; set; }
        public int cuentadigitos { get; set; }
        public string nivel { get; set; }

    }
    public class Cls_PlanContableSunat_BE
    {
        public string codigo { get; set; }
        public string descripcion { get; set; }
        public string activo { get; set; }

    }

    public class Cls_PlanContable_BE : Cls_Common_BE
    {
        public string Cuenta { get; set; }
        public string orden { get; set; }
        public string NombreCuenta { get; set; }
        public string EPF { get; set; }
        public string EPN { get; set; }
        public string sunat { get; set; }
        public string ultimoNivel { get; set; }
        public string nivel { get; set; }
        public Cls_PlanContable_BE CuentaDestino { get; set; }
        public Cls_PlanContableTipoGrupo_BE PlanContableTipoGrupo { get; set; }
        public string usuariocrea { get; set; }


    }

    public class Cls_PlanContableDetalle_BE : Cls_Common_BE
    {
        public string cuenta { get; set; }
        public string cuentadestino { get; set; }
        public int porcentaje { get; set; }
        public Cls_PlanContable_BE PlanContable {  get; set; }
        public Cls_PlanContableDetalle_BE() { }
    }

    public class Cls_PlanContableTipo_BE : Cls_Common_BE
    {
        public string tipocuenta { get; set; }
        public string descripcion { get; set; }
        public Cls_PlanContableTipo_BE() { }
    }

    public class Cls_PlanContableEstFinanOperacion_BE : Cls_Common_BE
    {
        public string operacion { get; set; }
        public string accion { get; set; }
        public string descripcion { get; set; }
        
        public Cls_PlanContableEstFinanOperacion_BE() { }
    }

    public class Cls_PlanContableTipoGrupo_BE : Cls_Common_BE
    {
        public string anio { get; set; }
        public string cuenta { get; set; }
        public string tipocuenta { get; set; }
        public Cls_PlanContableTipo_BE PlanContableTipo { get; set; }
        public string idm { get; set; }


        public string operacion { get; set; }
        public Cls_PlanContableEstFinanOperacion_BE PlanContableEstFinanOperacion { get; set; }

        public Cls_PlanContableTipoGrupo_BE() { }
    }
    public class Cls_PlanContableClasificador_BE : Cls_Common_BE
    {
        public string anio { get; set; }
        public string tipo { get; set; }
        public string idClasificador { get; set; }
        public string Nomtipo { get; set; }
        public string NomClasificador { get; set; }
        public int orden { get; set; }

        public Cls_PlanContableClasificadorDetalle_BE ClasificadorDetalle { get; set; }

        public Cls_PlanContableClasificador_BE() { }
    }
    public class Cls_PlanContableClasificadorDetalle_BE : Cls_Common_BE
    {
        public string anio { get; set; }
        public string idm { get; set; }
        public string tipo { get; set; }
        public string idClasificador { get; set; }
        public string descripcion { get; set; }
        public string idmanterior { get; set; }
        public int orden { get; set; }
        public decimal saldo { get; set; }
        public Cls_PlanContableClasificadorDetalle_BE() { }
    }


}

