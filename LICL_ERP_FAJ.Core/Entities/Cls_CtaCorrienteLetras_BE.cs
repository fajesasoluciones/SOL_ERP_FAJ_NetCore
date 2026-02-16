using System;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_CtaCorrienteLetras_BE : Cls_Base_BE
    {
        public string CodCtaCorriente { get; set; }
        public string NroCtaCorriente { get; set; }
        public string Periodo { get; set; }
        public string NroCanje { get; set; }
        public string NroLetra { get; set; }
        public DateTime FechRegistro { get; set; }
        public DateTime FechEmision { get; set; }
        public short Dias { get; set; }
        public DateTime FechVencimiento { get; set; }
        public string CodPersona { get; set; }
        public string Cliente { get; set; }
        public decimal TipoCambio { get; set; }
        public short CodMoneda { get; set; }
        public string Moneda { get; set; }
        public bool Protestada { get; set; }
        public string Avalista { get; set; }
        public string AvalDireccion { get; set; }
        public short CodBanco { get; set; }
        public string Banco { get; set; }
        public string NroCuenta { get; set; }
        public decimal TotMonto { get; set; }
        public decimal TotMonRN { get; set; }
        public decimal TotCargo { get; set; }
        public decimal TotABO { get; set; }
        public decimal TotSaldo { get; set; }
        public decimal TotSalLetOrig { get; set; }

        public string Observacion { get; set; }
        public string Dato1 { get; set; }
        public string Dato2 { get; set; }
        public string Dato3 { get; set; }
        public string Dato4 { get; set; }
        public string Dato5 { get; set; }
        public short CodEstado { get; set; }
        public string UserReg { get; set; }
        public string CTACORRIENTE_LETRAS { get; set; }
        public DateTime FECHA1 { get; set; }
        public DateTime FECHA2 { get; set; }

        public decimal TotSaldoAumentado { get; set; }
        public decimal Retencion { get; set; }
        public string NroLetInicial { get; set; }
        public string NroRenov { get; set; }


        //para saber si esta chekeado
        public bool chekeado { get; set; }
        public DateTime fechaini { get; set; }
        public DateTime fechafin { get; set; }



    }
}

