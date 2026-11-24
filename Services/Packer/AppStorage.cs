#if ANDROID
using Android.App;
using System.IO;
using System.Text;
#else
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Threading.Tasks;
#endif

namespace AwerZip.Services.Packer;

/// <summary>
/// Платформенно-зависимый доступ к локальной папке приложения.
/// </summary>
internal static partial class AppStorage
{
    /// <summary>Открывает файл архива на запись (создаёт/перезаписывает).</summary>
    public static partial Stream OpenWrite(string fileName);

    /// <summary>Открывает файл архива на чтение.</summary>
    public static partial Stream OpenRead(string fileName);

    public static string ReadAllText(string fileName)
    {
        using var stream = OpenRead(fileName);
        using var reader = new StreamReader(stream, Encoding.UTF8);
        return reader.ReadToEnd();
    }

    public static void WriteAllText(string fileName, string content)
    {
        using var stream = OpenWrite(fileName);
        using var writer = new StreamWriter(stream, new UTF8Encoding(false));
        writer.Write(content);
    }

    public static bool Exists(string fileName)
    {
        try
        {
            using var _ = OpenRead(fileName);
            return true;
        }
        catch (FileNotFoundException)
        {
            return false;
        }
    }
}

#if ANDROID
internal static partial class AppStorage
{
    private static string ResolvePath(string fileName)
    {
        var ctx = Android.App.Application.Context;
        // Файлы приложения, доступные только ему; для кэша можно взять ctx.CacheDir
        return Path.Combine(ctx.FilesDir!.AbsolutePath, fileName);
    }

    public static partial Stream OpenWrite(string fileName)
        => File.Create(ResolvePath(fileName));

    public static partial Stream OpenRead(string fileName)
        => File.OpenRead(ResolvePath(fileName));
}
#else

internal static partial class AppStorage
{
    private static string ResolvePath(string fileName)
    {
        // На десктопе/прочих — рабочая папка или AppData
        return Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            fileName);
    }

    public static partial Stream OpenWrite(string fileName)
        => File.Create(ResolvePath(fileName));

    public static partial Stream OpenRead(string fileName)
        => File.OpenRead(ResolvePath(fileName));
}
#endif
