using AwerZip.Pages;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using System.Windows.Input;

namespace AwerZip.VMs;

internal class MainPageVM : BaseVM
{
    public ICommand DocsViewerCmd { get; set; }
    public ICommand ImgsViewerCmd { get; set; }

    public MainPageVM()
    {
        DocsViewerCmd = new Command(() =>
        {
            Shell.Current.GoToAsync(nameof(FilesViewer));
        });
        ImgsViewerCmd = new Command(() =>
        {
            Shell.Current.GoToAsync(nameof(FilesViewer));
        });
    }
}
