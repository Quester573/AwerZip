using AwerZip.Services.ChoosenFilesHandler;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace AwerZip.VMs;

public abstract class BaseVM : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName]string? prp = "")
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prp));
    }
    protected T GetService<T>() where T : notnull
    {
        var services = Application.Current?.Handler?.MauiContext?.Services
            ?? throw new InvalidOperationException("MAUI context services is unavaliable");

        return services.GetRequiredService<T>();
    }
}
