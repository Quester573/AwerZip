using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace AwerZip.VMs;

internal abstract class BaseVM : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    public void OnPropertyChanged([CallerMemberName]string? prp = "")
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prp));
    }
}
