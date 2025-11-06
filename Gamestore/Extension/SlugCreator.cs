using System.Text.RegularExpressions;

namespace Gamestore.Extension;

public static class SlugCreator
{
    public static string GenerateSlug(string gameName)
    {
        // Convertimos a minúsculas
        string slug = gameName.ToLowerInvariant();

        // Reemplazamos espacios por guiones
        slug = slug.Replace(" ", "-");

        // Eliminamos caracteres especiales
        Regex regex = new(@"[^a-z0-9\-]", RegexOptions.None, TimeSpan.FromMilliseconds(500));
        slug = regex.Replace(slug, string.Empty);

        return slug;
    }
}
