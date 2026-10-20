//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace AwerZip.Services.FilesScanner;

//internal static class JpgScannerW
//{
//    //private readonly string _root;

//    //public JpgScannerW() : this(DefaultRoot()) { }

//    //public JpgScannerW(string root) => _root = root;

//    //private static string DefaultRoot()
//    //{
//    //    // Ищем ASF/Paths рядом с exe, потом — вверх по дереву (для запуска из bin/...).
//    //    var dir = new DirectoryInfo(AppContext.BaseDirectory);
//    //    while (dir is not null)
//    //    {
//    //        var candidate = Path.Combine(dir.FullName, "ASF", "Paths");
//    //        if (Directory.Exists(candidate)) return candidate;
//    //        dir = dir.Parent;
//    //    }
//    //    // fallback — рядом с exe
//    //    return Path.Combine(AppContext.BaseDirectory, "ASF", "Paths");
//    //}

//    public static List<PhotoFolder> GetFoldersWithJpg()
//    {
//        var result = new List<PhotoFolder>();

//        foreach (var top in new[] { "DCIM", "Pictures" })
//        {
//            var topPath = Path.Combine("C:/My/Progs/Csharp/AwerZip/", top);
//            if (!Directory.Exists(topPath)) continue;

//            foreach (var dir in Directory.EnumerateDirectories(topPath, "*", SearchOption.AllDirectories))
//            {
//                var jpgs = Directory.EnumerateFiles(dir, "*.jpg", SearchOption.TopDirectoryOnly)
//                                    .OrderBy(p => p, StringComparer.Ordinal)
//                                    .Select(p => new PhotoFile(Path.GetFileName(p), p))
//                                    .ToList();

//                if (jpgs.Count == 0) continue;

//                result.Add(new PhotoFolder(Path.GetFileName(dir), jpgs));
//            }
//        }

//        return result.OrderBy(f => f.AbsolutePath, StringComparer.Ordinal).ToList();
//    }

//    public static Stream OpenStream(PhotoFile file)
//    {
//        if (!File.Exists(file.Uri))
//            throw new FileNotFoundException($"Не найден {file.Name}");
//        return File.OpenRead(file.Uri);
//    }
//}
