using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace LICL_ERP_FAJ.Core.Common
{
    public class Validar
    {
        public static T ValueDefault<T>(object obj, T defaultvalue = default(T))
        {
            return obj == null || obj == DBNull.Value || (obj is string && string.IsNullOrWhiteSpace((string)Convert.ChangeType(obj, typeof(string)))) ? defaultvalue : (T)Convert.ChangeType(obj, typeof(T));
        }

        public static T ValueDefault<T>(System.Data.IDataReader reader, string colname, T defaultvalue = default(T))
        {
            int index = reader.GetOrdinal(colname);
            var obj = reader.GetValue(index);
            return obj == null || obj == DBNull.Value ? defaultvalue : (T)Convert.ChangeType(obj, typeof(T));
        }

        public static T ValueDefaultInvariant<T>(object obj)
        {
            return obj == null || obj == DBNull.Value ? default(T) : (T)Convert.ChangeType(obj, typeof(T), System.Globalization.CultureInfo.InvariantCulture);
        }

        public static XDocument ValueXmlDefault(System.Data.IDataReader reader, string colname)
        {
            int index = reader.GetOrdinal(colname);
            var obj = reader.GetValue(index);

            var xml = XDocument.Parse(string.Format("<root>{0}</root>", Convert.ChangeType(obj, typeof(string))));
            return xml;
        }

        public static XDocument ValueXmlDefault(object obj)
        {
            var xml = XDocument.Parse(string.Format("<root>{0}</root>", Convert.ChangeType(obj, typeof(string))));
            return xml;
        }

        public static string Like(string value, bool contains = true)
        {
            if (contains)
            {
                return string.IsNullOrWhiteSpace(value) ? "%" : $"%{value}%";
            }
            return string.IsNullOrWhiteSpace(value) ? "%" : value;
        }

        public static bool Ruc(string ruc)
        {
            int suma = 0;
            int pivot = 0;
            if (ruc.Length == 11)
            {
                suma += int.Parse(ruc[0].ToString()) * 5;
                suma += int.Parse(ruc[1].ToString()) * 4;
                suma += int.Parse(ruc[2].ToString()) * 3;
                suma += int.Parse(ruc[3].ToString()) * 2;
                suma += int.Parse(ruc[4].ToString()) * 7;
                suma += int.Parse(ruc[5].ToString()) * 6;
                suma += int.Parse(ruc[6].ToString()) * 5;
                suma += int.Parse(ruc[7].ToString()) * 4;
                suma += int.Parse(ruc[8].ToString()) * 3;
                suma += int.Parse(ruc[9].ToString()) * 2;
                pivot = int.Parse(ruc[10].ToString());
                suma = suma % 11;
                suma = 11 - suma;
                if (suma == 10) suma = 0;
                if (suma == 11) suma = 1;
                if (suma != pivot) return false;
                else return true;
            }
            return false;
        }

        public static bool EsRucOk(string ruc)
        {
            return (!(EsNulo(ruc) || !EsNumero(ruc) || !EsLongRucOk(ruc) || !ValRuc(ruc)));
        }

        public static bool EsCedulaOk(string cc)
        {
            return (!(EsNulo(cc) || !EsNumero(cc) || cc.Length < 8));
        }

        private static bool ValRuc(string valor)
        {
            valor = valor.Trim();
            if (EsNumero(valor))
            {
                if (valor.Length == 8)
                {
                    int suma = 0;
                    for (int i = 0; i < valor.Length - 1; i++)
                    {
                        int digito = valor.ElementAt(i) - '0';
                        if (i == 0) suma += (digito * 2);
                        else suma += (digito * (valor.Length - i));
                    }
                    double resto = suma % 11;
                    if (resto == 1) resto = 11;
                    if (resto + (valor.ElementAt(valor.Length - 1) - '0') == 11)
                    {
                        return true;
                    }
                }
                else if (valor.Length == 11)
                {
                    int suma = 0;
                    int x = 6;
                    for (int i = 0; i < valor.Length - 1; i++)
                    {
                        if (i == 4) x = 8;
                        int digito = valor.ToCharArray()[i] - '0';
                        x--;
                        if (i == 0) suma += (digito * x);
                        else suma += (digito * x);
                    }
                    double resto = suma % 11;
                    resto = 11 - resto;


                    if (resto >= 10) resto = resto - 10;
                    if (resto == valor.ToCharArray()[valor.Length - 1] - '0')
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private static bool EsLongRucOk(string ruc) { return (ruc.Length == 11); }

        private static bool EsNumero(string valor)
        {
            System.Text.RegularExpressions.Regex obj = new System.Text.RegularExpressions.Regex("^[0-9]+$");
            return (obj.IsMatch(valor));
        }

        public static bool EsNulo(Object obj)
        {
            if ((obj == null) || (obj.ToString().Trim().Length == 0))
            {
                return true;
            }
            return false;
        }

        public static string CombinarCadenas(string[] names)
        {
            string s = "";
            foreach (string name in names)
            {
                if (s.Length > 0)
                    s += ';';
                s += name;
            }

            return s;
        }

        public static string CleanString(string item)
        {
            return System.Text.RegularExpressions.Regex.Replace(item, @"[\p{C}-[\r\n\t]]+", string.Empty);
        }

        public static byte[] ImageToByteArray(System.Drawing.Image imageIn)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                imageIn.Save(ms, ImageFormat.Png);
                return ms.ToArray();
            }
        }

        public static string VerificarDigito(string dni)
        {
            //Variables
            string resp = string.Empty;
            int suma = 0;

            //Verificando la cantidad de digitos
            if (dni.Trim().Length == 8)
            {
                suma += int.Parse(dni[0].ToString()) * 3;
                suma += int.Parse(dni[1].ToString()) * 2;
                suma += int.Parse(dni[2].ToString()) * 7;
                suma += int.Parse(dni[3].ToString()) * 6;
                suma += int.Parse(dni[4].ToString()) * 5;
                suma += int.Parse(dni[5].ToString()) * 4;
                suma += int.Parse(dni[6].ToString()) * 3;
                suma += int.Parse(dni[7].ToString()) * 2;

                //Quitando el residuo
                suma = 11 - (suma % 11);

                //Si el resultado sale 11 el resultado va hacer siempre 0
                if (suma == 11)
                {
                    suma = 0;
                }

                //Se quita esta parte... porque para hacer la búsqueda en un array o list la posición empieza de 0
                //suma = suma + 1;

                //Respuesta final...
                resp = BuscarNumerica(suma) + " ó ";
                resp += BuscarAlfabetica(suma);
            }
            else
            {
                resp = $"(El DNI {dni} no tiene 8 digitos)";
            }

            return resp;
        }

        public static int DigitoVerificacionNIT(string nitString)
        {
            var vector = new[] { 3, 7, 13, 17, 19, 23, 29, 37, 41, 43, 47, 53, 59, 67, 71 };
            int tamanioNit = nitString.Length;
            int acumulador = 0;

            for (short contador = 0; contador < tamanioNit; contador++)
            {
                int temp = Convert.ToInt16(nitString[(tamanioNit - 1) - contador].ToString());
                acumulador += (temp * vector[contador]);
            }

            int residuo = acumulador % 11;
            return residuo > 1 ? 11 - residuo : residuo;
        }

        private static string BuscarNumerica(int num)
        {
            //string resp = new List<int>() { 6, 7, 8, 9, 0, 1, 1, 2, 3, 4, 5 }[num - 1].ToString();
            string resp = new List<int>() { 6, 7, 8, 9, 0, 1, 1, 2, 3, 4, 5 }[num].ToString();
            return resp;
        }

        private static string BuscarAlfabetica(int num)
        {
            string resp = new List<string>() { "K", "A", "B", "C", "D", "E", "F", "G", "H", "I", "J" }[num].ToString();
            return resp;
        }

        public static void DeleteLogHistory()
        {
            try
            {
                string directory = AppDomain.CurrentDomain.BaseDirectory;
                DirectoryInfo infox = new DirectoryInfo(Path.Combine(directory, "Logs"));

                //FileInfo[] filesx = infox.GetFiles().ToArray();
                FileInfo[] filesx = infox.GetFiles("*.*", SearchOption.AllDirectories).OrderByDescending(p => p.LastWriteTime).ToArray();

                if (filesx != null || filesx.Length > 0)
                {
                    filesx = infox.GetFiles().Where(x => x.LastWriteTime < DateTime.Today.AddDays(-60)).ToArray();
                    //foreach (var item in filesx)
                    //{
                    //    File.Delete(item.FullName);
                    //    System.Threading.Thread.Sleep(100);
                    //}
                }


            }
            catch (Exception ex)
            {
                //SystemLog.Info("Limpiar Log: " + ex.Message);
            }
        }

        public static object CustomMemberwiseClone(object source)
        {
            object clone = FormatterServices.GetUninitializedObject(source.GetType());
            for (Type type = source.GetType(); type != null; type = type.BaseType)
            {
                FieldInfo[] fields = type.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly);
                foreach (FieldInfo field in fields)
                    field.SetValue(clone, field.GetValue(source));
            }
            return clone;
        }

        public static T1 InitializeNewType<T1>() where T1 : new()
        {
            return new T1();
        }

        public static DataTable ToDataTable<T>(List<T> data)
        {
            PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(typeof(T));
            DataTable table = new DataTable();

            foreach (PropertyDescriptor prop in properties)
            {
                table.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
            }

            foreach (T item in data)
            {
                DataRow row = table.NewRow();
                foreach (PropertyDescriptor prop in properties)
                {
                    row[prop.Name] = prop.GetValue(item) ?? DBNull.Value;
                }

                table.Rows.Add(row);
            }

            return table;
        }
    }
}

