using AppConfig;
using Microsoft.AspNetCore.Components;

namespace Web.Services
{
    public class PhotoService
    {
        public NavigationManager Nav { get; set; }
        public GlobalService Global { get; set; }
        public ConfigKeys Keys { get; set; }

        public PhotoService(NavigationManager _Nav, ConfigKeys _Keys, GlobalService _Global)
        {
            Nav = _Nav;
            Keys = _Keys;
            Global = _Global;
        }

        public string GetPhoto(string _Photo)
        {
            if (string.IsNullOrWhiteSpace(_Photo)) { return DefaultPhoto(); }

            var _ImagePath = Global.Paths.AssetImagePath;
            var _FilePath = Path.Combine(Nav.BaseUri, _ImagePath, _Photo);

            if (!File.Exists(_FilePath)) { return DefaultPhoto(); }

            return Nav.ToAbsoluteUri(_FilePath.Replace("\\", "/")).ToString();
        }

        public string DefaultPhoto()
        {
            return Nav.ToAbsoluteUri(
                "Images/System/NoPhoto.jpg"
            ).ToString();
        }
    }
}
