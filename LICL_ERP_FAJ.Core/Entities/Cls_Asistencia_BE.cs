using System;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_Asistencia_BE
    {
        public int Id { get; set; }
        public string Usuario { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Latitud { get; set; }
        public decimal Longitud { get; set; }
        public string Ubicacion { get; set; }
    }
}

