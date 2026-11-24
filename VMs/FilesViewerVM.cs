using AwerZip.Pages;
using AwerZip.Services;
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

    public ICommand OpenAlbumCmd { get; }

    public FilesViewerVM()
    {
        Manager = GetService<FilesManager>();

        OpenAlbumCmd = new Command((object folder) =>
        {
            if (Shell.Current is not null)
                Shell.Current.GoToAsync(nameof(ImagesViewer),
                    new Dictionary<string, object> { { nameof(PhotoFolder), folder } });
        });
    }
}
