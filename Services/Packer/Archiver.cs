using AwerZip.Services.FilesScanner;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Threading.Tasks;

namespace AwerZip.Services.Packer;

internal class Archiver
{
    private const uint Magic = 0x4177C872;
    private const ushort Version = 0x8001;

    public static string Extention { get; } = ".awz";

    public void Pack(string archName, IList<PhotoFile> items)
    {
        using var fileStream = AppStorage.OpenWrite(archName);
        using var writer = new BinaryWriter(fileStream, Encoding.UTF8, leaveOpen: true);

        writer.Write(Magic);
        writer.Write(Version);
        writer.Write((uint)items.Count);

        foreach (var item in items)
        {
            var nameBytes = Encoding.UTF8.GetBytes(item.Name);
            writer.Write((uint)nameBytes.Length);
            writer.Write(nameBytes);

            // Сжимаем в память, чтобы знать длину блока
            using var compressed = new MemoryStream();
            using (var deflate = new DeflateStream(compressed, CompressionLevel.Optimal, leaveOpen: true))
            using (var source = JpgScanner.OpenStream(item))
            {
                source.CopyTo(deflate);
            }

            var compressedBytes = compressed.ToArray();
            writer.Write((uint)compressedBytes.Length);
            writer.Write(compressedBytes);
        }
    }

    public void Unpack(string archName, string targetFolder)
    {
        using var fileStream = AppStorage.OpenRead(archName);
        using var reader = new BinaryReader(fileStream, Encoding.UTF8, leaveOpen: true);

        var magic = reader.ReadUInt32();
        if (magic != Magic)
            throw new InvalidDataException("Неверный формат архива (magic).");

        var version = reader.ReadUInt16();
        if (version != Version)
            throw new InvalidDataException($"Неподдерживаемая версия архива: 0x{version:X4}.");

        var count = reader.ReadUInt32();

        // Файлы сохраняем последовательно через JpgScanner (он сам знает,
        // куда писать на каждой платформе). targetFolder оставлен для совместимости
        // сигнатуры; фактическое расположение определяет JpgScanner.
        var tasks = new List<Task>((int)count);

        for (uint i = 0; i < count; i++)
        {
            var nameLen = reader.ReadUInt32();
            var name = Encoding.UTF8.GetString(reader.ReadBytes((int)nameLen));

            var compressedLen = reader.ReadUInt32();
            var compressedBytes = reader.ReadBytes((int)compressedLen);

            var targetName = name;
            tasks.Add(Task.Run(async () =>
            {
                using var compressedStream = new MemoryStream(compressedBytes);
                using var deflate = new DeflateStream(compressedStream, CompressionMode.Decompress);
                using var decompressed = new MemoryStream();
                deflate.CopyTo(decompressed);
                decompressed.Position = 0;

                //await JpgScanner.SaveToLocalAsync(decompressed, targetName);
                await JpgScanner.SaveToPicturesUnpackedAsync(
                    decompressed, Path.GetFileNameWithoutExtension(archName), targetName);
            }));
        }

        Task.WaitAll(tasks.ToArray());
    }
}


//await JpgScanner.SaveToLocalAsync(decompressed, targetName);
//                await JpgScanner.SaveToPicturesUnpackedAsync(
//                    decompressed, Path.GetFileNameWithoutExtension(ArchName), targetName);
//            }));
//        }

//        Task.WaitAll(tasks.ToArray());
//    }
//}
