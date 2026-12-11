using System;
using System.Collections.Generic;
using System.Text;

namespace AppMenus
{
    public class MenuModel
    {
        public int ID { get; set; }
        public string Title { get; set; } = string.Empty;
        public bool Active { get; set; }
        public string Icon { get; set; } = string.Empty;
        public int Level { get; set; }
        public int ParentID { get; set; }
        public string NavigateTo { get; set; } = string.Empty;

    }
}
