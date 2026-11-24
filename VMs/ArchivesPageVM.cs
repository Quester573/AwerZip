using AwerZip.Services;
using AwerZip.Services.FileMapManager;
using AwerZip.Services.FilesScanner;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Text.Json;
using System.Windows.Input;

namespace AwerZip.VMs;

internal class ArchivesPageVM : BaseVM
{
    public ArchesManager ArchivesManager { get; }
    public object? SelectedFile { get; set; }
    public ICommand DearchCmd { get; }

    public ArchivesPageVM()
    {
        ArchivesManager = GetService<ArchesManager>();

        DearchCmd = new Command((object o) =>
        {
            if (SelectedFile is not null && SelectedFile is PackedFile f)
            {
                try
                {
                    ArchivesManager.DeleteArch(f);
                    MessageBox("Message", "Succesfully");
                }
                catch (Exception ex)
                {
                    MessageBox("Exception", ex.Message);
                }
            }
                
        });
    }
}
