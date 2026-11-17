using AwerZip.Services.ChoosenFilesHandler;
using AwerZip.Services.FileMapManager;
using AwerZip.Services.FilesScanner;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Text;
using System.Windows.Input;

namespace AwerZip.VMs;

internal class ChoosenFilesPageVM : BaseVM
{
    public FilesManager Manager { get; private set; }

    public ICommand RemoveFromChosenCmd { get; }

    public ChoosenFilesPageVM()
    {
        Manager = GetService<FilesManager>();

        RemoveFromChosenCmd = new Command((object file) =>
        {
            if (file is PhotoFile f)
                Manager.Deselect(f);
        });
    }
}
