using System;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Con_CajaChicaCabecera_BE
    {
        public string Documento { get; set; } // Código del documento (nchar(8))
        public string CajaChica { get; set; } // Código de la caja chica (nchar(3))
        public string Anual { get; set; } // Año (nchar(4))
        public string Fuente { get; set; } // Fuente de financiamiento (nchar(3))
        public string Especifica { get; set; } // Específica (nchar(9))
        public DateTime? Fecha { get; set; } // Fecha (date)
        public decimal MontoBase { get; set; } // Monto base (decimal(12, 2))
        public decimal? MontoAsignado { get; set; } // Monto asignado (decimal(12, 2))
        public string Responsable { get; set; } // Responsable (nchar(8))
        public string Usuario { get; set; } // Usuario que creó el registro (nchar(15))
        public DateTime? FechaSistema { get; set; } // Fecha del sistema (datetime2(0))
        public string Flag { get; set; } // Indicador (nchar(1))
        public string Activo { get; set; } // Estado activo (nchar(1))
    }
}

