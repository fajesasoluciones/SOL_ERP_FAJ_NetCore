using System;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Con_CajaChicaDetalle_BE
    {
        public int Indice { get; set; } // Clave primaria (IDENTITY)
        public string Documento { get; set; } // Código del documento (nchar(8))
        public string Persona { get; set; } // Código de la persona (nchar(8))
        public string Codigo { get; set; } // Código (nchar(14))
        public string Estructura { get; set; } // Estructura (nchar(3))
        public string Actividad { get; set; } // Actividad (nchar(6))
        public string Comprobante { get; set; } // Tipo de comprobante (nchar(2))
        public string Serie { get; set; } // Serie del comprobante (nchar(4))
        public int? Numero { get; set; } // Número del comprobante (int)
        public DateTime? Fecha { get; set; } // Fecha del comprobante (date)
        public string Motivo { get; set; } // Motivo (nchar(4))
        public string Concepto { get; set; } // Concepto (nvarchar(100))
        public string IGV { get; set; } // Indicador de IGV (nchar(1))
        public string Detraccion { get; set; } // Indicador de detracción (nchar(1))
        public string RentaCuarta { get; set; } // Indicador de renta de cuarta categoría (nchar(1))
        public decimal? Importe { get; set; } // Importe (decimal(12, 2))
        public string Cuenta { get; set; } // Cuenta contable (nchar(7))
        public string CuentaProvision { get; set; } // Cuenta de provisión (nchar(7))
        public DateTime? FechaSistema { get; set; } // Fecha del sistema (datetime2(0))
        public string Usuario { get; set; } // Usuario que creó el registro (nvarchar(30))
        public string UsuarioModifica { get; set; } // Usuario que modificó el registro (nvarchar(30))
        public DateTime? FechaModifica { get; set; } // Fecha de modificación (datetime2(0))
    }
}

