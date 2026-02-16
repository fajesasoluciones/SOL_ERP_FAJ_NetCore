using LICL_ERP_FAJ.Core.Entities;
using System.Collections.Generic;
using System.Security.Claims;

namespace LICL_ERP_FAJ.Web.Models
{
    public class MenuItem
    {
        public string Title { get; set; }
        public string Icon { get; set; }
        public string Url { get; set; }
        public List<MenuItem> SubItems { get; set; }
    }

    public static class MenuHelper
    {
        public static List<MenuItem> ConvertToMenuItems(List<Cls_Login_BE> lstUsuario)
        {
            var menuItems = new List<MenuItem>();

            if (lstUsuario == null || !lstUsuario.Any()) return menuItems;

            var lookup = lstUsuario.ToLookup(x => x.Sec_Dependiente);

            foreach (var item in lookup[0])
            {
                var menuItem = new MenuItem
                {
                    Title = item.Des_Objeto,
                    Icon = "fas fa-circle",
                    Url = item.Objeto, // Needs resolution
                    SubItems = GetSubItems(item.Secuencia, lookup)
                };
                menuItems.Add(menuItem);
            }

            return menuItems;
        }

        private static List<MenuItem> GetSubItems(int parentId, ILookup<int, Cls_Login_BE> lookup)
        {
            var subItems = new List<MenuItem>();

            foreach (var item in lookup[parentId])
            {
                var subItem = new MenuItem
                {
                    Title = item.Des_Objeto,
                    Icon = "far fa-circle",
                    Url = item.Objeto,
                    SubItems = GetSubItems(item.Secuencia, lookup)
                };
                subItems.Add(subItem);
            }

            return subItems;
        }
    }
}
