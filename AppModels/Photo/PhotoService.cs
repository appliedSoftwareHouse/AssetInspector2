using Microsoft.AspNetCore.Components;

namespace AppModels.Photo
{
    public class PhotoService
    {
        public string ImagePath { get; set; } = "Images/Assets/";
        private readonly NavigationManager? Nav;

        public PhotoService(string _imagePath, NavigationManager _Nav)
        {
            ImagePath = _imagePath;
            Nav = _Nav;
        }

        public PhotoService()
        {
        }

        public string GetPhotoLink(string? photo)
        {
            if (string.IsNullOrWhiteSpace(photo)) return DefaultPhoto();

            // Add photo folder path
            var path = Path.Combine(ImagePath, photo);

            if (File.Exists(path))
            {
                return Nav!.ToAbsoluteUri(path).ToString();
            }

            return DefaultPhoto();
        }

        private string DefaultPhoto()
        {
            return Nav!.ToAbsoluteUri("Images/System/NoPhoto.jpg").ToString();
        }

    }
}
