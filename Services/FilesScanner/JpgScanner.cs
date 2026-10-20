#if ANDROID
using Android.Provider;
using Android.Content;
using Android.Content.PM;
#endif

namespace AwerZip.Services.FilesScanner;

#if ANDROID
public sealed record PhotoFile(string Name, Android.Net.Uri Uri);
#else
public sealed record PhotoFile(string Name, String Uri);
#endif
public sealed record PhotoFolder(string AbsolutePath, IReadOnlyList<PhotoFile> Files);

#if ANDROID

public static class JpgScanner
{
    public static List<PhotoFolder> GetFoldersWithJpg()
    {
        //var status = Permissions.CheckStatusAsync<Permissions.Photos>();
        //var ctx = Microsoft.Maui.ApplicationModel.Platform.AppContext;
        //var t = Android.OS.Process.MyUserHandle();

        //// API 34+
        //if (OperatingSystem.IsAndroidVersionAtLeast(34))
        //{
        //    var partial = ctx.CheckSelfPermission("android.permission.READ_MEDIA_VISUAL_USER_SELECTED")
        //                  == Android.Content.PM.Permission.Granted;
        //    var full = ctx.CheckSelfPermission("android.permission.READ_MEDIA_IMAGES")
        //                  == Android.Content.PM.Permission.Granted;
        //    //System.Diagnostics.Debug.WriteLine($"full={full} partial={partial}");
        //}
        //var ctx = Platform.AppContext;
        //var pm = ctx.PackageManager!;
        //var pkg = ctx.PackageName!;

        //// Все разрешения, объявленные в манифесте приложения
        //var requested = pm.GetPackageInfo(pkg, PackageInfoFlags.Permissions)!
        //                  .RequestedPermissions ?? Array.Empty<string>();
        //var granted = requested
        //    .Where(p => ctx.CheckSelfPermission(p) == Permission.Granted)
        //    .ToList();

        var map = new Dictionary<string, List<PhotoFile>>(StringComparer.Ordinal);

        var resolver = Android.App.Application.Context.ContentResolver!;
        var collection = MediaStore.Images.Media.ExternalContentUri!;

        string[] projection =
        {
            MediaStore.Images.Media.InterfaceConsts.Id,
            MediaStore.Images.Media.InterfaceConsts.RelativePath,
            MediaStore.Images.Media.InterfaceConsts.DisplayName
        };

        string selection =
            $"({MediaStore.Images.Media.InterfaceConsts.RelativePath} LIKE ? " +
            $"OR {MediaStore.Images.Media.InterfaceConsts.RelativePath} LIKE ?)";
        string[] args = { "DCIM/%", "Pictures/%" };

        using var cursor = resolver.Query(collection, projection, selection, args, null);
        if (cursor is null) return new();

        int idIdx = cursor.GetColumnIndexOrThrow(MediaStore.Images.Media.InterfaceConsts.Id);
        int relIdx = cursor.GetColumnIndexOrThrow(MediaStore.Images.Media.InterfaceConsts.RelativePath);
        int nameIdx = cursor.GetColumnIndexOrThrow(MediaStore.Images.Media.InterfaceConsts.DisplayName);

        while (cursor.MoveToNext())
        {
            var name = cursor.GetString(nameIdx);
            if (name is null || !name.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase))
                continue;

            var rel = cursor.GetString(relIdx);
            //var rel = cursor.GetString(relIdx)!.TrimEnd('/');
            if (string.IsNullOrEmpty(rel)) continue;

            //var abs = "/storage/emulated/0/" + rel.TrimEnd('/');
            var abs = rel.TrimEnd('/');
            var id = cursor.GetLong(idIdx);
            var uri = ContentUris.WithAppendedId(collection, id)!;

            if (!map.TryGetValue(abs, out var list))
                map[abs] = list = new List<PhotoFile>();
            list.Add(new PhotoFile(name, uri));
        }

        return map
            .OrderBy(kv => kv.Key, StringComparer.Ordinal)
            .Select(kv => new PhotoFolder(kv.Key, kv.Value))
            .ToList();
    }

    /// <summary>
    /// Открывает поток чтения для файла из индекса.
    /// Поток нужно закрыть вызывающему (using).
    /// </summary>
    public static Stream OpenStream(PhotoFile file)
    {
        var resolver = Android.App.Application.Context.ContentResolver!;
        return resolver.OpenInputStream(file.Uri)
               ?? throw new IOException($"Не удалось открыть {file.Name}");
    }

    /// <summary>
    /// Если нужны именно байты в памяти — например, для отправки в API.
    /// </summary>
    public static async Task<byte[]> ReadAllBytesAsync(PhotoFile file, CancellationToken ct = default)
    {
        await using var stream = OpenStream(file);
        using var ms = new MemoryStream();
        await stream.CopyToAsync(ms, ct);
        return ms.ToArray();
    }
}
#else
internal static class JpgScanner
{

    public static List<PhotoFolder> GetFoldersWithJpg()
    {
        var result = new List<PhotoFolder>();

        foreach (var top in new[] { "DCIM", "Pictures" })
        {
            var topPath = Path.Combine("C:/My/Progs/MAUI/AwerZip/AFS/", top);
            if (!Directory.Exists(topPath)) continue;

            foreach (var dir in Directory.EnumerateDirectories(topPath, "*", SearchOption.AllDirectories))
            {
                var jpgs = Directory.EnumerateFiles(dir, "*.jpg", SearchOption.TopDirectoryOnly)
                                    .OrderBy(p => p, StringComparer.Ordinal)
                                    .Select(p => new PhotoFile(Path.GetFileName(p), p))
                                    .ToList();

                if (jpgs.Count == 0) continue;

                result.Add(new PhotoFolder(Path.GetFileName(dir), jpgs));
            }
        }

        return result.OrderBy(f => f.AbsolutePath, StringComparer.Ordinal).ToList();
    }

    public static Stream OpenStream(PhotoFile file)
    {
        if (!File.Exists(file.Uri))
            throw new FileNotFoundException($"Не найден {file.Name}");
        return File.OpenRead(file.Uri);
    }
}
#endif
