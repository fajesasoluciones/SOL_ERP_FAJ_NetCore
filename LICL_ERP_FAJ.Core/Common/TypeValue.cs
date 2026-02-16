using System.Collections.Generic;

namespace LICL_ERP_FAJ.Core.Common
{
    public class TypeValue<T>
    {
        public TypeValue() { }
        public string Mensaje { get; set; }
        public bool Exito { get; set; }
        public T Result { get; set; }
        public List<T> LResults { get; set; }
        public int TotalFilas { get; set; }
    }
}
