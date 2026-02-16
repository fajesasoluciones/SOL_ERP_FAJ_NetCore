using System;
using System.Collections.Generic;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_PagoProveedores_BE : Cls_Base_BE
    {
        public string CodInterno { get; set; }
        public string CodProveedor { get; set; }
        public string CodFormaPago { get; set; }
        public string CodTipoTarjeta { get; set; }
        public string NroTarjeta { get; set; }
        public string CodMoneda { get; set; }
        public string TipoCheque { get; set; }
        public string NroCheque { get; set; }
        public DateTime FechaCheque { get; set; }
        public string NroCajaChica { get; set; }
        public string NroLiquidacion { get; set; }
        public DateTime FechaPago { get; set; }
        public decimal Monto { get; set; }

        public List<Deta_PagoProveedores> Lst_deta_PagoProveedores { get; set; }
        public Deta_PagoProveedores deta_PagoProveedores { get; set; }
        public string Deta_PagoProveedor { get; set; }


        public Cls_PagoProveedores_BE()
        {
            Lst_deta_PagoProveedores = new List<Deta_PagoProveedores>();

        }

        /**************************************************************************************************************************************************************************************************************
        *  =============================================================== DETALLE PAGO A PROVEEDORES =================================================================================================================
        * ************************************************************************************************************************************************************************************************************/

        public class Deta_PagoProveedores
        {
            public Cls_PagoProveedores_BE cls_PagoProveedores { get; set; }
            public Deta_PagoProveedores()
            {
                cls_PagoProveedores = new Cls_PagoProveedores_BE();
            }

            public string CodInterno { get; set; }
            public string TipoDocumento { get; set; }
            public string Serie { get; set; }
            public string NroDocumento { get; set; }
            public string CodMoneda { get; set; }
            public decimal TipoCambio { get; set; }
            public DateTime FechaEmision { get; set; }
            public DateTime FechaVencimiento { get; set; }
            public decimal TotalSoles { get; set; }
            public decimal TotalDolares { get; set; }


        }

    }
}

