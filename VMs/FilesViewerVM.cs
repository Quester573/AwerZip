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

    public FilesViewerVM()
    {
        Folders = new ObservableCollection<PhotoFolder>(JpgScanner.GetFoldersWithJpg());
    }

    
}
