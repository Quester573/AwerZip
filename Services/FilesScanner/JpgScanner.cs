#if ANDROID
using Android.Provider;
using Android.Content;
using Android.Content.PM;
using Android.OS;
#endif

namespace AwerZip.Services.FilesScanner;

//#if ANDROID
//public sealed record PhotoFile(string Name, Android.Net.Uri Uri);
//#else
//public sealed record PhotoFile(string Name, String Uri);
//#endif
//public sealed record PhotoFolder(string AbsolutePath, IList<PhotoFile> Files);

#if ANDROID

public static class JpgScanner
{
    public static List<PhotoFolder> GetFoldersWithJpg()
    {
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
            if (string.IsNullOrEmpty(rel)) continue;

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
    /// Сохраняет поток в локальное хранилище приложения (FileSystem.AppDataDirectory).
    /// Возвращает абсолютный путь к сохранённому файлу.
    /// Поток НЕ закрывается — это ответственность вызывающего.
    /// </summary>
    public static async Task<string> SaveToLocalAsync(
        Stream source,
        string fileName,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            throw new ArgumentException("Имя файла не задано", nameof(fileName));

        // Защита от path traversal и недопустимых символов
        var safeName = Path.GetFileName(fileName);
        if (string.IsNullOrEmpty(safeName))
            throw new ArgumentException("Некорректное имя файла", nameof(fileName));

        var localDir = Path.Combine(FileSystem.AppDataDirectory, "local");
        Directory.CreateDirectory(localDir);

        var destPath = Path.Combine(localDir, safeName);

        // Если файл уже есть — перезаписываем (FileMode.Create).
        await using var dest = new FileStream(
            destPath,
            FileMode.Create,
            FileAccess.Write,
            FileShare.None,
            bufferSize: 81920,
            useAsync: true);

        await source.CopyToAsync(dest, ct);
        await dest.FlushAsync(ct);

        return destPath;
    }

    public static async Task<string> SaveToPicturesUnpackedAsync(
        Stream source,
        string dirName,
        string fileName,
        CancellationToken ct = default)
{
    if (string.IsNullOrWhiteSpace(dirName))
        throw new ArgumentException("Папка не задана", nameof(dirName));
    if (string.IsNullOrWhiteSpace(fileName))
        throw new ArgumentException("Имя файла не задано", nameof(fileName));

    // Защита от path traversal: только имя, без слэшей
    var safeDir  = Path.GetFileName(dirName.Trim());
    var safeName = Path.GetFileName(fileName);
    if (string.IsNullOrEmpty(safeDir) || string.IsNullOrEmpty(safeName))
        throw new ArgumentException("Некорректное имя папки или файла");

    var resolver   = Android.App.Application.Context.ContentResolver!;
    var collection = MediaStore.Images.Media.GetContentUri(MediaStore.VolumeExternalPrimary)!;

    var relativePath = $"{Android.OS.Environment.DirectoryPictures}/Unpacked/{safeDir}";

    var values = new ContentValues();
    values.Put(MediaStore.Images.Media.InterfaceConsts.DisplayName, safeName);
    values.Put(MediaStore.Images.Media.InterfaceConsts.MimeType, GetMime(safeName));
    values.Put(MediaStore.Images.Media.InterfaceConsts.RelativePath, relativePath);
    // На Q+ обязательно IS_PENDING=1 на время записи, чтобы файл не был виден "наполовину"
    if (Build.VERSION.SdkInt >= BuildVersionCodes.Q)
        values.Put(MediaStore.Images.Media.InterfaceConsts.IsPending, 1);

    var uri = resolver.Insert(collection, values)
              ?? throw new IOException("Не удалось создать запись в MediaStore");

    try
    {
        await using (var dest = resolver.OpenOutputStream(uri)
                     ?? throw new IOException("Не удалось открыть поток записи"))
        {
            await source.CopyToAsync(dest, ct);
            await dest.FlushAsync(ct);
        }

        if (Build.VERSION.SdkInt >= BuildVersionCodes.Q)
        {
            var done = new ContentValues();
            done.Put(MediaStore.Images.Media.InterfaceConsts.IsPending, 0);
            resolver.Update(uri, done, null, null);
        }

        return uri.ToString()!;
    }
    catch
    {
        // При ошибке откатываем вставленную запись, чтобы не оставлять "pending"-мусор
        try { resolver.Delete(uri, null, null); } catch { /* ignore */ }
        throw;
    }
}

private static string GetMime(string name) =>
    Path.GetExtension(name).ToLowerInvariant() switch
    {
        ".jpg" or ".jpeg" => "image/jpeg",
        ".png"             => "image/png",
        ".webp"            => "image/webp",
        ".gif"             => "image/gif",
        ".heic"            => "image/heic",
        _                  => "application/octet-stream"
    };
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

    /// <summary>
    /// Сохраняет поток в папку AFS/local/.
    /// Возвращает абсолютный путь к сохранённому файлу.
    /// Поток НЕ закрывается — это ответственность вызывающего.
    /// </summary>
    public static async Task<string> SaveToLocalAsync(
        Stream source,
        string fileName,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            throw new ArgumentException("Имя файла не задано", nameof(fileName));

        var safeName = Path.GetFileName(fileName);
        if (string.IsNullOrEmpty(safeName))
            throw new ArgumentException("Некорректное имя файла", nameof(fileName));

        var localDir = Path.Combine("C:/My/Progs/MAUI/AwerZip/AFS/", "local");
        Directory.CreateDirectory(localDir);

        var destPath = Path.Combine(localDir, safeName);

        await using var dest = new FileStream(
            destPath,
            FileMode.Create,
            FileAccess.Write,
            FileShare.None,
            bufferSize: 81920,
            useAsync: true);

        await source.CopyToAsync(dest, ct);
        await dest.FlushAsync(ct);

        return destPath;
    }

    public static async Task<string> SaveToPicturesUnpackedAsync(
        Stream source,
        string dirName,
        string fileName,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dirName))
            throw new ArgumentException("Папка не задана", nameof(dirName));
        if (string.IsNullOrWhiteSpace(fileName))
            throw new ArgumentException("Имя файла не задано", nameof(fileName));

        var safeDir = Path.GetFileName(dirName.Trim());
        var safeName = Path.GetFileName(fileName);
        if (string.IsNullOrEmpty(safeDir) || string.IsNullOrEmpty(safeName))
            throw new ArgumentException("Некорректное имя папки или файла");

        var destDir = Path.Combine("C:/My/Progs/MAUI/AwerZip/AFS/", "Unpacked", safeDir);
        Directory.CreateDirectory(destDir);

        var destPath = Path.Combine(destDir, safeName);

        await using var dest = new FileStream(
            destPath, FileMode.Create, FileAccess.Write, FileShare.None,
            bufferSize: 81920, useAsync: true);

        await source.CopyToAsync(dest, ct);
        await dest.FlushAsync(ct);

        return destPath;
    }
}
#endif
