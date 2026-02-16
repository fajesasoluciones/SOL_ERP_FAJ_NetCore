
using LICL_ERP_FAJ.Core.Common;
using System;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_ComprobantePagoCabecera_BE : Cls_Common_BE
    {
        public int? registro { get; set; }
        public string fecha { get; set; }
        public string tipocomprobante { get; set; }
        public string serie { get; set; }
        public string numero { get; set; }
        public string estado { get; set; }
        public string moneda { get; set; }
        public decimal? tipocambio { get; set; }
        public decimal? redondeo { get; set; }
        public string formapago { get; set; }
        public string codigoserviciorecaudacion { get; set; }
        public string banco { get; set; }
        public string cuenta { get; set; }
        public int? lineaarchivo { get; set; }
        public DateTime? fechapago { get; set; }
        public string operacionnumero { get; set; }
        public decimal? comisionpagotarjeta { get; set; }
        public string usuario { get; set; }
        public string turno { get; set; }
        public string caja { get; set; }
        public string personapagador { get; set; }
        public string rucpagador { get; set; }
        public decimal? igv { get; set; }
        public decimal? importeigv { get; set; }
        public string conceptodetraccion { get; set; }
        public decimal? porcentajedetraccion { get; set; }
        public string conceptoimpresion { get; set; }
        public string observacion { get; set; }
        public string estadoliquidacion { get; set; }
        public string personacierraliquidacion { get; set; }
        public string usuariocierraliquidacion { get; set; }
        public DateTime? fechacierraliquidacion { get; set; }
        public string usuarioanula { get; set; }
        public DateTime? fechaanula { get; set; }
        public string observacionanula { get; set; }
        public DateTime? fechasistema { get; set; }
        public TimeSpan? hora { get; set; }
        public string notadescuentosubtipo { get; set; }
        public string motivonotacredito { get; set; }
        public string origenregistrocontable { get; set; }
        public string origenpersona { get; set; }
        public string origencodigo { get; set; }
        public string origentipocomprobante { get; set; }
        public string origenserie { get; set; }
        public string origennumero { get; set; }
        public decimal? origenporcentajedscto { get; set; }
        public int? proyectocosto { get; set; }
        public string token { get; set; }
        public string provisionado { get; set; }
        public string porcobrar { get; set; }
        public string estadows { get; set; }
        public int? codigoerrorws { get; set; }
        public string mensajeerrorws { get; set; }
        public string otorgadows { get; set; }
        public string claveaccesows { get; set; }
        public string comprobantecastigado { get; set; }
        public int? idnovale { get; set; }
        public Cls_Serie_BE Serie { get; set; }
        public Cls_SerieUsuario_BE SerieUsuario { get; set; }

    }

    public class Cls_ComprobantePagoDetalle_BE : Cls_Common_BE
    {
        public int? indice { get; set; }
        public string persona { get; set; }
        public string alumno { get; set; }
        public string semestre { get; set; }
        public string grupocuota { get; set; }
        public int? concepto { get; set; }
        public string cuota { get; set; }
        public string sede { get; set; }
        public string estructura { get; set; }
        public int? cantidad { get; set; }
        public decimal? importe { get; set; }
        public decimal? descuento { get; set; }
        public decimal? importepagado { get; set; }
        public decimal? importenotacredito { get; set; }
        public string afectoimpuesto { get; set; }
        public decimal? impuesto { get; set; }
        public int? diasmora { get; set; }
        public decimal? detraccion { get; set; }
        public string conceptodetraccion { get; set; }
        public decimal? porcentajedetraccion { get; set; }
        public string categoria { get; set; }
        public string faseadmision { get; set; }
        public string observacion { get; set; }
        public DateTime? fechasistema { get; set; }
        public int? registro { get; set; }
        public string n { get; set; }
        public string s { get; set; }
        public string tc { get; set; }
        public int? iditem { get; set; }
    }

    public class Cls_TipoPersona_BE : Cls_Common_BE
    {
        public string tipopersona { get; set; }
        public string descripcion { get; set; }

    }


}

