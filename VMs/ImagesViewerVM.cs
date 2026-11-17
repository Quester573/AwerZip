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

public class ImagesViewerVM : BaseVM, IQueryAttributable
{
    public FilesManager Manager { get; }
    private PhotoFolder? Album { get; set; }

    public ObservableCollection<PhotoItemVM> Photos { get; } = [];

    public ICommand TapElemCmd { get; }

    public ImagesViewerVM()
    {
        Manager = GetService<FilesManager>();
        Manager.RemoveFromChosen += OnRemovedElsewhere;

        TapElemCmd = new Command<PhotoItemVM>(item =>
        {
            if (item is null || Album is null) return;

            if (item.IsSelected)
            {
                item.IsSelected = false;
                Manager.Deselect(Album, item.File);
            }
            else
            {
                item.IsSelected = true;
                Manager.Select(Album, item.File);
            }
        });
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue(nameof(PhotoFolder), out var value) && value is PhotoFolder f)
        {
            Album = f;
            Photos.Clear();
            foreach (var p in f.Files)
                Photos.Add(new PhotoItemVM(p, Manager.ChosenFiles.Contains(p)));
        }
    }

    // файл сняли с выбора в другом месте (например, на странице ChosenFiles)
    private void OnRemovedElsewhere(PhotoFile file, PhotoFolder folder, int index)
    {
        if (folder != Album) return;
        var item = Photos.FirstOrDefault(x => x.File == file);
        if (item is not null) item.IsSelected = false;
    }
}
