using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
namespace LICL_ERP_FAJ.Core.Entities
{
	public class Cls_GuiaRemision_BE : Cls_Transportista_BE
	{
		public string CodEmpresa { get; set; }
		public string CodUnidadNegocio { get; set; }
		public string CodDocumento { get; set; }
        public string NroGuia { get; set; }
        
        /// <summary>
        /// Propiedad de solo lectura formada por la Serie - Numero 
        /// </summary>
        public string NroGuiaSUNAT
        {
            get { return Serie + "-" + Numero; }
        }
        
		public string Serie { get; set; }
		public string Numero { get; set; }
		public DateTime FechEmision { get; set; }
		public string Periodo { get; set; }
        public string TipoCodPersona { get; set; } 
		public string CodPersona { get; set; }
        public string Persona { get; set; }
		public string CodMotivoTraslado { get; set; }
        public string MotivoTraslado { get; set; }
		public string DescripMotivo { get; set; }
		public decimal PesoBrutoKGM { get; set; }
        
        public string UbigeoPartida { get; set; }
        public string PuntoPartida { get; set; }
        public string UbigeoLLegada { get; set; }
		public string PuntoLLegada { get; set; }
		
		public string NroPlaca { get; set; }
		public string CodConductor { get; set; }
        public string Conductor { get; set; }
        
		public string Obs { get; set; }
		public Int16 CodEstado { get; set; }
        public string Estado { get; set; }
		public string UserReg { get; set; }
        public DateTime FechReg { get; set; }
        public string XMLDetaGuia { get; set; }

        public string TipoDocVenta { get; set; }

        public string SerieDocVenta { get; set; }

        public string NroDocVenta { get; set; }

        public byte[] QRCodeByte { get; set; }

        public string TipoTransporte { get; set; }

        public bool EnviadoSUNAT { get; set; }

        public string IdCorrelativoComunicacionBaja { get; set; }
    }
}

