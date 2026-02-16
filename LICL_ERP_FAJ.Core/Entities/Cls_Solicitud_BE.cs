using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_Solicitud_BE
    {
        public string NumeroExpediente { get; set; }
        public int IdSolicitud { get; set; }
        public string CodTipo { get; set; }
        public DateTime Fecha { get; set; }
        public string CodFondo { get; set; }
        public byte IdTipoEstudio { get; set; }
        public string CodEmpresa { get; set; }
        public string CodPrograma { get; set; }
        public string CodEspecialidad { get; set; }
        public string Ciclo { get; set; }
        public Int16 IdAñoIni { get; set; }
        public byte IdMesIni { get; set; }
        public Int16 IdAñoFin { get; set; }
        public byte IdMesFin { get; set; }
        public string CodMoneda { get; set; }
        public decimal CostoTotal { get; set; }
        public decimal ImporteSolicitado { get; set; }

        
        public byte IdMotivo { get; set; }
        public bool FlagConvenio { get; set; }
        public bool FlagCargoAutomatico { get; set; }
        public decimal ImporteAprobado { get; set; }
        public string CodBancario { get; set; }
        public byte IdTasa { get; set; }
        public byte? NroPeriodosGracia { get; set; }
        public bool FlagCapitalizacion { get; set; }
        public byte NroCuotas { get; set; }
        public bool FlagCuotaDoble { get; set; }
        public decimal Cuota { get; set; }
        public decimal Deuda { get; set; }
        public DateTime FechaPrestamo { get; set; }
        public string NroCompVarios { get; set; }
        public string CodEstado { get; set; }
        public string Estado { get; set; }
        public int? IdSolicitudR { get; set; }
        public decimal? CuotaR { get; set; }
        public decimal? AmortizacionR { get; set; }
        public decimal? SaldoCapitalR { get; set; }
        public decimal? PrepagoR { get; set; }
        public decimal? MoraR { get; set; }
        public decimal? AdicionalR { get; set; }
        public byte? NroCuotasPendR { get; set; }



        public string xmlCuotas { get; set; }

        public decimal Tasa { get; set; }

        public string apepatsolicita { get; set; }

        public string apematsolicita { get; set; }

        public string nombresolicita { get; set; }

        public string numerodocumentosolicita { get; set; }

     

        public string Solicitante
        {
            get { return apepatsolicita + " " + apematsolicita + ", " + nombresolicita; }
        }


        public string UserReg { get; set; }

        public string Tipo { get; set; }
    }
}

