using System;
using LICL_ERP_FAJ.Core.Common;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_CabeVentas_BE : Cls_Common_BE
    {
        public string DocTypeId { get; set; }                // varchar(2) NOT NULL
        public string SerieDocument { get; set; }            // varchar(5) NOT NULL
        public string NbrDocument { get; set; }              // varchar(30) NOT NULL
        
        public string CuryId { get; set; }                   // varchar(3) NOT NULL
        public string DocStatusId { get; set; }              // char(2) NOT NULL
        public string TermId { get; set; }                   // char(2) NOT NULL
        public string TipoDocCli { get; set; }               // varchar(3) NULL
        public string NroDocCli { get; set; }                // varchar(40) NULL

        public DateTime DateDoc { get; set; }                // datetime NOT NULL
        public DateTime DateProceSales { get; set; }         // datetime NOT NULL
        public string Periodo { get; set; }                  // varchar(6) NOT NULL
        public string TaxIgvId { get; set; }                 // char(2) NULL
        public string TaxIscId { get; set; }                 // char(2) NULL

        public decimal TotalPen { get; set; }                // numeric(11,4) NOT NULL
        public decimal TotalUsd { get; set; }
        public decimal SubTotalPen { get; set; }
        public decimal SubTotalUsd { get; set; }
        public decimal TaxIgvPen { get; set; }
        public decimal TaxIgvUsd { get; set; }
        public decimal TaxIscPen { get; set; }
        public decimal TaxIscUsd { get; set; }
        public decimal TotalNotAffectPen { get; set; }
        public decimal TotalNotAffectUsd { get; set; }
        public decimal PorcentDiscount1 { get; set; }
        public decimal PorcentDiscount2 { get; set; }
        public decimal TotDiscountPen { get; set; }
        public decimal TotDiscountUsd { get; set; }
        public decimal TotReturnedPen { get; set; }
        public decimal TotReturnedUsd { get; set; }

        public string CustIdSS { get; set; }                 // varchar(40) NULL
        public string Cliente { get; set; }                  // varchar(500) NULL
        public decimal TipoCambio { get; set; }              // numeric(6,4) NOT NULL

        public string IdCaja { get; set; }                   // varchar(24) NOT NULL
        public string IdTurno { get; set; }                  // varchar(12) NOT NULL
        public short PointNumber { get; set; }               // smallint NOT NULL
        public string BusinessType { get; set; }             // char(1) NULL

        public string User1 { get; set; }
        public string User2 { get; set; }
        public string User3 { get; set; }
        public string User4 { get; set; }
        public string User5 { get; set; }
        public string User6 { get; set; }
        public string User7 { get; set; }
        public string User8 { get; set; }
        public string User9 { get; set; }

        public decimal? Recaudo { get; set; }
        public decimal? Discount { get; set; }
        public decimal? RedondeoPen { get; set; }
    }

    public class Cls_DetaVentas_BE : Cls_Common_BE
    {
        public string DocTypeId { get; set; }                // varchar(2) NOT NULL
        public string SerieDocument { get; set; }            // varchar(5) NOT NULL
        public string NbrDocument { get; set; }              // varchar(30) NOT NULL
        public short Sequence { get; set; }                  // smallint NOT NULL

        public string IdCategoria { get; set; }              // char(2) NOT NULL
        public string IdProducto { get; set; }               // varchar(30) NOT NULL
        public string CuryId { get; set; }                   // varchar(3) NOT NULL

        public string DocStatusId { get; set; }              // char(2) NOT NULL
        public DateTime DateDoc { get; set; }                // datetime NOT NULL
        public DateTime DateProceSales { get; set; }         // datetime NOT NULL
        public string Periodo { get; set; }                  // varchar(6) NOT NULL

        public decimal PorcentTaxIgv { get; set; }           // numeric(5,2)
        public decimal PorcentTaxIsc { get; set; }
        public decimal TotalPen { get; set; }
        public decimal TotalUsd { get; set; }
        public decimal TaxPen { get; set; }
        public decimal TaxUsd { get; set; }
        public bool StkItem { get; set; }                    // bit NOT NULL
        public decimal SlsPrice { get; set; }
        public decimal SlsPriceSale { get; set; }
        public decimal StdCostPen { get; set; }
        public decimal StdCostUsd { get; set; }
        public string CodBarra { get; set; }
        public decimal Cantidad { get; set; }
        public decimal? ComisionVenta { get; set; }

        public string User1 { get; set; }
        public string User2 { get; set; }
        public string User3 { get; set; }
        public string User4 { get; set; }
        public string User5 { get; set; }
        public string User6 { get; set; }
        public string User7 { get; set; }
        public string User8 { get; set; }
        public string User9 { get; set; }
    }

}


