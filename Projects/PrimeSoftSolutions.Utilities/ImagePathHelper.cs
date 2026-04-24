namespace PrimeSoftSolutions.Utilities
{
    public static class ImagePathHelper
    {
        public static string? Normalize(string? imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
                return null;

            imagePath = imagePath.Trim().Replace("\\", "/");

            if (!imagePath.StartsWith("/") && !imagePath.StartsWith("~"))
                imagePath = "/" + imagePath;

            return imagePath;
        }
    }
}