namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_MoviLibroBanco_BE : Cls_Base_BE
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public string Abreviatura { get; set; }
        public decimal valor { get; set; }
        public string Tipo { get; set; }
        public string Campo1 { get; set; }
        public string Campo2 { get; set; }
        public string Campo3 { get; set; }
        public string Local { get; set; }
        public string CtaGeneral { get; set; }
        public string CtaEmpresarial { get; set; }
        public string RS { get; set; }
        public bool CodEstado { get; set; }
        public string Afecta { get; set; }

        
        public string UserReg { get; set; }
    }
}

