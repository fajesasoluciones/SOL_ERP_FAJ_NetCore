using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_Orden_Trabajo_BE
    {
        public bool chekeado { get; set; }
        public string COTPOOPE { get; set; }
        public string Fila { get; set; }
        public string CodEmpresa { get; set; }
        public string CodUnidadNegocio { get; set; }
        public string CodDocumento { get; set; }
        public string NroOrdTrabajo { get; set; }
        public DateTime FecRegistro { get; set; }
        public DateTime FecInicio { get; set; }
        public DateTime HorInicio { get; set; }
        public DateTime FecTermino { get; set; }
        public DateTime HorTermino { get; set; }
        public string CodTipoServ { get; set; }
        public string CodAutoCortesia { get; set; }
        public string DetallarServ { get; set; }

        public string CodPrioridad { get; set; }
        public string NroPlaca { get; set; }
        public string NroCotizacion { get; set; }
        public string CodVehiculo { get; set; }
        public String Vehiculo { get; set; }
        public String TipVehiculo { get; set; }
        public string CodMarca { get; set; }
        public String Marca { get; set; }
        public string CodModelo { get; set; }
        public String Modelo { get; set; }
        public string Conductor { get; set; }
        public string CodPersona { get; set; }
        public String Cliente { get; set; }
        public string NroDocClie { get; set; }
        public string DireccClie { get; set; }
        public string TeflCel { get; set; }
        public string CodAutoriza { get; set; }
        public string CodJefTaller { get; set; }
        public String JefeTalle { get; set; }
        public string contratista { get; set; }
        public string Dependencia { get; set; }
        public Decimal TotInfTrealiz { get; set; }
        public Decimal TotRepMat { get; set; }
        public Decimal TotManObr { get; set; }
        public Decimal TotOtrCost { get; set; }
        public Decimal TotDscto { get; set; }
        public Decimal SubTotal { get; set; }
        public Decimal TotIGV { get; set; }
        public Decimal TotFinal { get; set; }
        public string Observacion { get; set; }
        public string CodEstado { get; set; }
        public String Estado { get; set; }
        public string UserReg { get; set; }

        public String SWFECHAS { get; set; }
        public DateTime FECHA1 { get; set; }
        public DateTime FECHA2 { get; set; }
        public String TipoPago { get; set; }

        // ENTIDADES PARA REPORTE
        public byte[] Logo { get; set; }
        public string CodProducto { get; set; }
        public string Producto { get; set; }
        public string EstadoFact { get; set; }
        public string FormaPago { get; set; }
        
        public Decimal PorcGanancia { get; set; }
        public Decimal PrecVenta { get; set; }

        public string codMoneda { get; set; }
        public string Mes { get; set; }
        public string Anio { get; set; }
        public string FACCodEstado { get; set; }
        public string OTRCodEstado { get; set; }
        public string NroDocPago  { get; set; }
		public string CodDocPago  { get; set; }
        public DateTime FecDocPago { get; set; }


    }

}

