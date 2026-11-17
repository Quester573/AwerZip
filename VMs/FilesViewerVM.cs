using AwerZip.Pages;
using AwerZip.Services.FileMapManager;
using AwerZip.Services.FilesScanner;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using System.Windows.Input;

namespace AwerZip.VMs;

internal class FilesViewerVM : BaseVM
{
    public FilesManager Manager { get; private set; }

    public ICommand OpenAlbumCmd { get; set; }

    public FilesViewerVM()
    {
        Manager = GetService<FilesManager>();

        OpenAlbumCmd = new Command(async (object folder) =>
        {
            if (Shell.Current is not null)
                await Shell.Current.GoToAsync(nameof(ImagesViewer),
                    new Dictionary<string, object> { { nameof(PhotoFolder), folder } });
        });
    }
}
