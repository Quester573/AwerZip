using AwerZip.Services.FilesScanner;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace AwerZip.VMs;


public class ImagesViewerVM : BaseVM, IQueryAttributable
{
    PhotoFolder? Album { get; set; }

    ObservableCollection<PhotoFile> Photos { get; set; }

    public ImagesViewerVM()
    {
        Photos = new ObservableCollection<PhotoFile>();
        //Photos.Add(album.Files[0]);
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue(nameof(PhotoFolder), out var value) && value is PhotoFolder f)
            Album = f;
    }
}
