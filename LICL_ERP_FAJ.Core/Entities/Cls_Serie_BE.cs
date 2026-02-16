
using LICL_ERP_FAJ.Core.Common;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_Serie_BE : Cls_Common_BE
    {
        public string serie { get; set; }
        public string tipocomprobante { get; set; }
        public Cls_TipoComprobante_BE TipoComprobante_BE { get; set; }
        public int numero { get; set; }
        public int digitos { get; set; }
        public string formatopapel { get; set; }
        public Cls_SerieFormatoPapel_BE SerieFormatoPapel_BE { get; set; }
        public int items { get; set; }
        public string caja { get; set; }
        public Cls_Caja_BE Caja_BE { get; set; }
        public string descripcion { get; set; }
        public string formato { get; set; }
        public Cls_TipoEmisionComprobante_BE TipoEmisionComprobante_BE { get; set; }
        public string fondogarantia { get; set; }
        public string ubl { get; set; }


    }
    public class Cls_SerieUsuario_BE : Cls_Common_BE
    {
        public string serie { get; set; }
        public string tipocomprobante { get; set; }
        public string tipocomprobanteabrev { get; set; }
        public Cls_TipoComprobante_BE TipoComprobante_BE { get; set; }
        public string usuarioAsigna { get; set; }
        public Cls_Login_BE Usuario { get; set; }

    }


}

