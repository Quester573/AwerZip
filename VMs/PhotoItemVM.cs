using AwerZip.Services;
using AwerZip.Services.FilesScanner;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace AwerZip.VMs;

public class PhotoItemVM(PhotoFile file, bool selected) : BaseVM
{
    public PhotoFile File { get; } = file;
    private bool _isSelected = selected;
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
}
