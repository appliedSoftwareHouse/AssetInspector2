using System;
using System.Collections.Generic;
using System.Text;

namespace AppMenus
{
    public class MenuData
    {
        public static List<MenuModel> GetDefaultMenus()
        {
            var _Menus = new List<MenuModel>(); ;

            // Main Menu
            _Menus.Add(new MenuModel { ID = 1, Title = "Home", Active = true, Icon = "bi bi-house", Level = 1, ParentID = 0, NavigateTo = "/Dashboard" });
            _Menus.Add(new MenuModel { ID = 2, Title = "Transaction", Active = true, Icon = "bi-calculator", Level = 1, ParentID = 0, NavigateTo = "/MainMenu/Accounts" });
            _Menus.Add(new MenuModel { ID = 3, Title = "Asset Audting", Active = true, Icon = "bi bi-receipt-cutoff", Level = 1, ParentID = 0, NavigateTo = "/MainMenu/Sale" });
            _Menus.Add(new MenuModel { ID = 4, Title = "User Management", Active = true, Icon = "bi bi-box-seam", Level = 1, ParentID = 0, NavigateTo = "/MainMenu/Stock" });
            _Menus.Add(new MenuModel { ID = 5, Title = "Operation", Active = true, Icon = "bi bi-person-arms-up", Level = 1, ParentID = 0, NavigateTo = "/MainMenu/HR" });
            _Menus.Add(new MenuModel { ID = 6, Title = "Organization", Active = true, Icon = "bi bi-person-lines-fill", Level = 1, ParentID = 0, NavigateTo = "/MainMenu/Admin" });
            _Menus.Add(new MenuModel { ID = 7, Title = "System", Active = true, Icon = "bi bi-person-lines-fill", Level = 1, ParentID = 0, NavigateTo = "/MainMenu/Taxation" });
            _Menus.Add(new MenuModel { ID = 8, Title = "Setting", Active = true, Icon = "bi bi-person-lines-fill", Level = 1, ParentID = 0, NavigateTo = "/MainMenu/Setting" });
            _Menus.Add(new MenuModel { ID = 9, Title = "Logout", Active = true, Icon = "bi bi-door-closed text-danger", Level = 1, ParentID = 0, NavigateTo = "/MainMenu/Logout" });

            // sub Menu Accounts
            _Menus.Add(new MenuModel { ID = 21, Title = "Search Assets", Active = true, Icon = "bi bi-journal-code", Level = 2, ParentID = 2, NavigateTo = "/Assets/AssetsSearch" });
            _Menus.Add(new MenuModel { ID = 22, Title = "Relocate Assets", Active = true, Icon = "bi bi-stack-overflow", Level = 2, ParentID = 2, NavigateTo = "/Assets/AssetsRelocate" });
            _Menus.Add(new MenuModel { ID = 23, Title = "Edit Assets", Active = true, Icon = "bi bi-printer", Level = 2, ParentID = 2, NavigateTo = "/Assets/AssetsEdit" });
            _Menus.Add(new MenuModel { ID = 24, Title = "Asset Reports", Active = true, Icon = "bi bi-wallet2", Level = 2, ParentID = 2, NavigateTo = "/Assets/AssetsReports" });

            // Sub Menu Sale CDC
            _Menus.Add(new MenuModel { ID = 31, Title = "Dictionery", Active = true, Icon = "bi bi-journal-code", Level = 2, ParentID = 3, NavigateTo = "/Menu/Sale/Dictionery" });
            _Menus.Add(new MenuModel { ID = 32, Title = "Transaction", Active = true, Icon = "bi bi-stack-overflow", Level = 2, ParentID = 3, NavigateTo = "/Menu/Sale/SaleCDC" });
            _Menus.Add(new MenuModel { ID = 33, Title = "Reports", Active = true, Icon = "bi bi-printer", Level = 2, ParentID = 3, NavigateTo = "/Menu/Sale/Reports" });

            // Sub Menu Stock
            _Menus.Add(new MenuModel { ID = 41, Title = "Dictionery", Active = true, Icon = "bi bi-journal-code", Level = 2, ParentID = 4, NavigateTo = "/Menu/Stock/Dictionery" });
            _Menus.Add(new MenuModel { ID = 42, Title = "Production", Active = true, Icon = "bi bi-bricks", Level = 2, ParentID = 4, NavigateTo = "/Menu/Stock/Production" });
            _Menus.Add(new MenuModel { ID = 43, Title = "Reports", Active = true, Icon = "bi bi-printer", Level = 2, ParentID = 4, NavigateTo = "/Menu/Stock/Reports" });

            // Sub Menu HR
            _Menus.Add(new MenuModel { ID = 51, Title = "Data Migration", Active = true, Icon = "bi bi-person-fill", Level = 2, ParentID = 5, NavigateTo = "/Migrate/Data" });

            // sub Menu Admin
            _Menus.Add(new MenuModel { ID = 61, Title = "Circulars", Active = true, Icon = "bi bi-megaphone", Level = 2, ParentID = 6, NavigateTo = "/Menu/Admin/Circulars" });
            _Menus.Add(new MenuModel { ID = 62, Title = "Events", Active = true, Icon = "bi bi-calendar3", Level = 2, ParentID = 6, NavigateTo = "/Menu/Admin/Events" });
            _Menus.Add(new MenuModel { ID = 63, Title = "Attendence", Active = true, Icon = "bi bi-clock", Level = 2, ParentID = 6, NavigateTo = "/Menu/Admin/Attendence" });


            // Sub Menu Taxation
            _Menus.Add(new MenuModel { ID = 71, Title = "Input Tax", Active = true, Icon = "bi bi-receipt", Level = 2, ParentID = 7, NavigateTo = "/Menu/Taxation/Input" });
            _Menus.Add(new MenuModel { ID = 72, Title = "Output Tax", Active = true, Icon = "bi bi-currency-dollar", Level = 2, ParentID = 7, NavigateTo = "/Menu/Taxation/Output" });
            _Menus.Add(new MenuModel { ID = 73, Title = "FBR Return", Active = true, Icon = "bi bi-file-earmark-text", Level = 2, ParentID = 7, NavigateTo = "/Menu/Taxation/FBR" });
            _Menus.Add(new MenuModel { ID = 74, Title = "SRB Return", Active = true, Icon = "bi bi-file-earmark-text", Level = 2, ParentID = 7, NavigateTo = "/Menu/Taxation/SRB" });

            // Sub Menu Setting
            _Menus.Add(new MenuModel { ID = 81, Title = "Setting", Active = true, Icon = "bi bi-gear", Level = 2, ParentID = 8, NavigateTo = "/Setting/General" });
            

            // Sale - Dictionery
            _Menus.Add(new MenuModel { ID = 3101, Title = "Client List", Active = true, Icon = "bi bi-people-fill", Level = 3, ParentID = 31, NavigateTo = "/Sales/CustomerList" });

            // Stock - Dictionery
            _Menus.Add(new MenuModel { ID = 4101, Title = "Inventory", Active = true, Icon = "bi bi-stack", Level = 3, ParentID = 41, NavigateTo = "/Stock/Stocklist" });
            _Menus.Add(new MenuModel { ID = 4102, Title = "Category", Active = true, Icon = "bi bi-stack", Level = 3, ParentID = 41, NavigateTo = "/Stock/Directory/Inv_Category" });
            _Menus.Add(new MenuModel { ID = 4103, Title = "Sub Category", Active = true, Icon = "bi bi-subtract", Level = 3, ParentID = 41, NavigateTo = "/Stock/Directory/Inv_SubCategory" });
            _Menus.Add(new MenuModel { ID = 4104, Title = "Packing", Active = true, Icon = "bi bi-box", Level = 3, ParentID = 41, NavigateTo = "/Stock/Directory/Inv_Packing" });
            _Menus.Add(new MenuModel { ID = 4105, Title = "Size", Active = true, Icon = "bi bi-measuring-cup", Level = 3, ParentID = 41, NavigateTo = "/Stock/Directory/Inv_Size" });
            _Menus.Add(new MenuModel { ID = 4106, Title = "Measurement", Active = true, Icon = "bi bi-chevron-bar-contract", Level = 3, ParentID = 41, NavigateTo = "/Stock/Directory/Inv_UOM" });

            // Stock - Reporting
            _Menus.Add(new MenuModel { ID = 4301, Title = "Stock Position", Active = true, Icon = "bi bi-stack", Level = 3, ParentID = 43, NavigateTo = "/Stock/StockInHand" });


            // Setting - General
            _Menus.Add(new MenuModel { ID = 8101, Title = "Setting", Active = true, Icon = "bi bi-gear", Level = 3, ParentID = 81, NavigateTo = "/Setting/General" });


            return _Menus;
        }
    }
}
