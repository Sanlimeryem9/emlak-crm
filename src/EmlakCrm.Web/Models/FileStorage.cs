namespace EmlakCrm.Web.Models;

/// <summary>
/// Stores uploaded files (property photos, office logo) on disk, outside wwwroot, so that
/// updating the app never deletes them. The folder is set with "Storage:Root" in appsettings;
/// by default it is a "data" folder next to the app.
/// </summary>
public class FileStorage
{
    public const long MaxImageBytes = 15 * 1024 * 1024;

    public string Root { get; }

    public FileStorage(IConfiguration config, IWebHostEnvironment env)
    {
        var configured = config["Storage:Root"];
        Root = string.IsNullOrWhiteSpace(configured) ? Path.Combine(env.ContentRootPath, "data") : configured;
        Directory.CreateDirectory(Root);
    }

    public string PropertyFolder(int propertyId) => Path.Combine(Root, "photos", propertyId.ToString());
    public string LogoPath => Path.Combine(Root, "office", "logo");

    /// <summary>Checks the file's first bytes, not just its name, and returns (extension, content type).</summary>
    public static async Task<(string Ext, string ContentType)?> DetectImageAsync(IFormFile file)
    {
        var header = new byte[12];
        await using var s = file.OpenReadStream();
        var read = await s.ReadAsync(header);
        if (read < 12) return null;

        if (header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF) return (".jpg", "image/jpeg");
        if (header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47) return (".png", "image/png");
        if (header[0] == 'R' && header[1] == 'I' && header[2] == 'F' && header[3] == 'F' &&
            header[8] == 'W' && header[9] == 'E' && header[10] == 'B' && header[11] == 'P') return (".webp", "image/webp");
        return null;
    }

    public static async Task SaveAsync(IFormFile file, string path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        await using var target = File.Create(path);
        await file.CopyToAsync(target);
    }

    public static void TryDelete(string path)
    {
        try { if (File.Exists(path)) File.Delete(path); } catch (IOException) { /* file in use; leave it */ }
    }
}
