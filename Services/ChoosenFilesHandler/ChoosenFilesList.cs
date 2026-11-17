using AwerZip.Services.FilesScanner;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace AwerZip.Services.ChoosenFilesHandler;

public class ChoosenFilesList
{
    public ObservableCollection<PhotoFile> ChosenPhotos { get; } = [];

    public event Action<PhotoFile>? FileAdded;
    public event Action<PhotoFile>? FileRemoved;

    public void Add(PhotoFile file)
    {
        ChosenPhotos.Add(file);
        FileAdded?.Invoke(file);
    }

    public void Remove(PhotoFile file)
    {
        if (ChosenPhotos.Remove(file))
            FileRemoved?.Invoke(file);
    }
}
