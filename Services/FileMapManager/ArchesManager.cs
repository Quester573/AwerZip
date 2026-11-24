using AwerZip.Services.FilesScanner;
using AwerZip.Services.Packer;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace AwerZip.Services.FileMapManager;

internal class ArchesManager
{
#if ANDROID
    public string TargetArchFolder { get; set; } = "Unpa";
#else
    public string TargetArchFolder { get; set; } = "C:/My/Progs/MAUI/AwerZip/AFS/Unpacked/";
#endif
    public ObservableCollection<PackedFile> Arches { get; }

    public event Action<PackedFile>? AddArchEv;
    public event Action<PackedFile>? DeleteArchEv;

    public ArchesManager()
    {
        Arches = new(ArchScanner.GetArchs());
    }

    public void AddArch(string ArchName, IList<PhotoFile> files)
    {
        Archiver arch = new();
        if (!Path.HasExtension(ArchName))
            ArchName += Archiver.Extention;
        arch.Pack(ArchName, files);
        Arches.Add(new(ArchName));
        AddArchEv?.Invoke(new(ArchName));
        ArchScanner.SaveArchesAsync([.. Arches]);
    }

    public void DeleteArch(PackedFile file)
    {
        Archiver arch = new();
        arch.Unpack(file.Name, TargetArchFolder);
        Arches.Remove(file);
        DeleteArchEv?.Invoke(file);
        ArchScanner.SaveArchesAsync([.. Arches]);
    }
}
