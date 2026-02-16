using System;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_CabeLetra_BE
    {
        //---------------------------------------
        public string CodEmpresa { get; set; }
        public string CodUnidadNegocio { get; set; }
        public int Fila { get; set; }
        public string COTPOOPE { get; set; }
        public string UserReg { get; set; }

        public string Dato1 { get; set; }
        public string Dato2 { get; set; }
        public string Dato3 { get; set; }
        public string Dato4 { get; set; }
        public string Dato5 { get; set; }


        //---------------------------------------
        public string Periodo { get; set; }
        public string NroCanje { get; set; }
        public string CodCliente { get; set; }
        public string DescCliente { get; set; }
        
        public DateTime fecha { get; set; }
        public short codMoneda { get; set; }
        public string Moneda { get; set; }
        
        public decimal ImporteDocumento { get; set; }
        public decimal TipoCambio { get; set; }
        public byte Estado { get; set; }
        public string DescEstado { get; set; }
        public string Domicilio { get; set; }
        public string Localidad { get; set; }
        public string Telefono { get; set; }
       
        public string Deta_Letra { get; set; }
        public string DETA_LETPORCOMPROBANTE { get; set; }
        public DateTime fechaini { get; set; }
        public DateTime fechafin { get; set; }
        public string CodCtaCorriente { get; set; }

        public string NroLetra { get; set; }
        public decimal Importeletras { get; set; }

        // DATOS PARA REPORTES 
        public string CodEstado { get; set; }
        public string Mes { get; set; }
        public string Anio { get; set; }
        public string Situacion { get; set; }
        public string Titulo { get; set; }


    }
}

