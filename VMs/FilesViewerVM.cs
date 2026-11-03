using AwerZip.Pages;
using AwerZip.Services.FilesScanner;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Windows.Input;

namespace AwerZip.VMs;

internal class FilesViewerVM : BaseVM
{
    public ObservableCollection<PhotoFolder> Folders
    {
        get; set;
    }

    public ICommand OpenAlbumCmd { get; set; }

    public FilesViewerVM()
    {
        Folders = new ObservableCollection<PhotoFolder>(JpgScanner.GetFoldersWithJpg());

        OpenAlbumCmd = new Command(async (object folder) =>
        {
            var g = Shell.Current?.CurrentState?.Location;
            try
            {
                await Shell.Current.GoToAsync($"{nameof(ImagesViewer)}",
                    new Dictionary<string, object> { { nameof(PhotoFolder), folder } });
            }
            catch(Exception ex)
            {
                int r = 0;
            }
            var h = Shell.Current?.CurrentState?.Location;
        });
    }

}
