using AwerZip.Services.Packer;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace AwerZip.Services.FilesScanner;

internal static class ArchScanner
{
    private const string JsonName = "ArchivesList.json";

    public static List<PackedFile> GetArchs()
    {
        if (!AppStorage.Exists(JsonName))
            return [];

        string json = AppStorage.ReadAllText(JsonName);
        return JsonSerializer.Deserialize<List<PackedFile>>(json) ?? [];
    }

    public static Task SaveArchesAsync(List<PackedFile> files)
    {
        string json = JsonSerializer.Serialize(files);
        AppStorage.WriteAllText(JsonName, json);
        return Task.CompletedTask;
    }
}
