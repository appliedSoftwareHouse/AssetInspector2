
namespace AppMenus
{
    public partial class Menus
    {
        private List<MenuModel> MenusList = MenuData.GetDefaultMenus();

        private MenuModel? SelectedMainMenu;
        private MenuModel? SelectedSubMenu;

        private List<MenuModel> GetChildMenus(int parentID)
        {
            return MenusList
                .Where(x => x.ParentID == parentID && x.Active)
                .ToList();
        }

        private void SelectMainMenu(MenuModel item)
        {
            if (GetChildMenus(item.ID).Count == 0)
            {
                NavigateTo(item);
                return;
            }

            SelectedMainMenu = item;
            SelectedSubMenu = null;
        }

        private void SelectSubMenu(MenuModel item)
        {
            if (GetChildMenus(item.ID).Count == 0)
            {
                NavigateTo(item);
                return;
            }

            SelectedSubMenu = item;
        }

        private void GoHome()
        {
            SelectedMainMenu = null;
            SelectedSubMenu = null;
        }

        private void BackToLevel2()
        {
            SelectedSubMenu = null;
        }

        private void NavigateTo(MenuModel item)
        {
            Navigation.NavigateTo(item.NavigateTo);
        }
    }
}
