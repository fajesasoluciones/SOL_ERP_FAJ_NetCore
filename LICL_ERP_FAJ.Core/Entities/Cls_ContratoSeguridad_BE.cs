using LICL_ERP_FAJ.Core.Common;
using System;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_ContratoSeguridad_BE : Cls_Common_BE
    {
        // Campos mapeados a la tabla
        public string IdContrato { get; set; }                       // [id_contrato] INT NOT NULL
        public string NombreCliente { get; set; }                 // [nombre_cliente] VARCHAR(100) NOT NULL
        public string FechaInicio { get; set; }                // [fecha_inicio] DATE NOT NULL
        public string FechaFin { get; set; }                   // [fecha_fin] DATE NOT NULL
        public double PrecioContrato { get; set; }               // [precio_contrato] DECIMAL(10,2) NOT NULL
        public int CantidadAgentes { get; set; }                  // [cantidad_agentes] INT NOT NULL
        public int CantidadSupervisores { get; set; }             // [cantidad_supervisores] INT NOT NULL
        public string RequiereArmamento { get; set; }                // [requiere_armamento] INT NOT NULL (0/1 o código)
        public string TipoImplementaria { get; set; }             // [tipo_implementaria] TEXT NULL
        public string HorarioServicio { get; set; }               // [horario_servicio] VARCHAR(100) NULL
        public string CategoriaServicio { get; set; }             // [categoria_servicio] VARCHAR(50) NULL
        public int CantidadLocales { get; set; }                  // [cantidad_locales] INT NOT NULL
        public string CuentaContable { get; set; }                // [cuenta_contable] VARCHAR(20) NULL
        public string CentroCosto { get; set; }                   // [centro_costo] VARCHAR(50) NULL
        public string FirmadoPor { get; set; }                    // [firmado_por] TEXT NULL
        public string AutorizadoPor { get; set; }                 // [autorizado_por] VARCHAR(100) NULL
        public string Observaciones { get; set; }                 // [observaciones] TEXT NULL
        public string TipoComprobante { get; set; }
        public string Archivo { get; set; }
        public Cls_Estructura_BE Estructura { get; set; }
        public Cls_PlanContable_BE PlanContable { get; set; }

    }

}

