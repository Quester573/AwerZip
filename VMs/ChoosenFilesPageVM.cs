using AwerZip.Services;
using AwerZip.Services.ChoosenFilesHandler;
using AwerZip.Services.FileMapManager;
using AwerZip.Services.FilesScanner;
using AwerZip.Services.Packer;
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
    public ArchesManager ArchivesManager { get; private set; }

    public ICommand RemoveFromChosenCmd { get; }
    public ICommand CreateArch { get; }

    private string _archName = string.Empty;
    public string ArchName
    {
        get { return _archName; }
        set
        {
            _archName = value;
            OnPropertyChanged();
            ((Command)CreateArch).ChangeCanExecute();
        }
    }

    public ChoosenFilesPageVM()
    {
        Manager = GetService<FilesManager>();
        ArchivesManager = GetService<ArchesManager>();

        CreateArch = new Command((object btn) =>
        {
            try
            {
                ArchivesManager.AddArch(ArchName, Manager.ChosenFiles);
                Manager.ChosenFiles.Clear();
                ArchName = string.Empty;
                MessageBox("Message", "Succesfully");
            }
            catch (Exception ex)
            {
                MessageBox("Exception", ex.Message);
            }
        },
        (object btn) =>
        {
            return ArchName != string.Empty && Manager.ChosenFiles.Count != 0;
        });
        RemoveFromChosenCmd = new Command((object file) =>
        {
            if (file is PhotoFile f)
                Manager.Deselect(f);
            ((Command)CreateArch).ChangeCanExecute();
        });
    }
}
