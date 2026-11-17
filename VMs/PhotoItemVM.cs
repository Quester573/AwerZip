using AwerZip.Services.FilesScanner;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace AwerZip.VMs;

public class PhotoItemVM : BaseVM
{
    public PhotoFile File { get; }
    private bool _isSelected;
    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            if (_isSelected == value) return;
            _isSelected = value;
            OnPropertyChanged();
        }
    }
    public PhotoItemVM(PhotoFile file, bool selected) { File = file; IsSelected = selected; }
}
