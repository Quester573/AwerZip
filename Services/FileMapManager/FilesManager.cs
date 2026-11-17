using AwerZip.Services.FilesScanner;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace AwerZip.Services.FileMapManager;

public class FilesManager
{
    public ObservableCollection<PhotoFolder> Albums { get; private set; }
    public ObservableCollection<PhotoFile> ChosenFiles { get; private set; }

    public event Action<PhotoFile, PhotoFolder, int>? AddToChosen; // int for index of PhotoFile in PhotoFolder
    public event Action<PhotoFile, PhotoFolder, int>? RemoveFromChosen;

    public FilesManager()
    {
        Albums = new(JpgScanner.GetFoldersWithJpg());
        ChosenFiles = [];
    }

    /// <summary>
    /// Добавляет файл в ChosenFiles (из Albums не удаляет).
    /// </summary>
    public void Select(PhotoFolder folder, PhotoFile file)
    {
        ArgumentNullException.ThrowIfNull(folder);
        ArgumentNullException.ThrowIfNull(file);

        int index = folder.Files.IndexOf(file);
        if (index < 0)
            throw new ArgumentException("Файл не принадлежит указанной папке.", nameof(file));

        if (ChosenFiles.Contains(file))
            return; // уже выбран — идемпотентно

        ChosenFiles.Add(file);
        AddToChosen?.Invoke(file, folder, index);
    }

    /// <summary>
    /// Убирает файл из ChosenFiles (в Albums он остаётся).
    /// </summary>
    public void Deselect(PhotoFolder folder, PhotoFile file)
    {
        ArgumentNullException.ThrowIfNull(folder);
        ArgumentNullException.ThrowIfNull(file);

        int index = folder.Files.IndexOf(file);
        if (index < 0)
            throw new ArgumentException("Файл не принадлежит указанной папке.", nameof(file));

        if (!ChosenFiles.Remove(file))
            return; // не был выбран — идемпотентно

        RemoveFromChosen?.Invoke(file, folder, index);
    }
    /// <summary>
    /// Перегрузка для тех, кто не знает, где PhotoFile
    /// (хуже по производительности)
    /// </summary>
    public void Deselect(PhotoFile file)
    {
        ArgumentNullException.ThrowIfNull(file);

        if (!ChosenFiles.Remove(file))
            return; // не был выбран — no-op

        foreach (var folder in Albums)
        {
            int index = folder.Files.IndexOf(file);
            if (index >= 0)
            {
                RemoveFromChosen?.Invoke(file, folder, index);
                return;
            }
        }

        // Файл был в ChosenFiles, но не найден ни в одной папке —
        // значит Albums изменился или это несогласованное состояние.
        // Событие не шлём (или можно Debug.Fail / бросать).
    }

    /// <summary>
    /// Возвращает массив индексов файлов из <paramref name="folder"/>,
    /// которые присутствуют в ChosenFiles.
    /// </summary>
    public List<int> GetChosen(PhotoFolder folder)
    {
        ArgumentNullException.ThrowIfNull(folder);

        var chosenSet = new HashSet<PhotoFile>(ChosenFiles);
        var result = new List<int>();
        for (int i = 0; i < folder.Files.Count; i++)
        {
            if (chosenSet.Contains(folder.Files[i]))
                result.Add(i);
        }
        return result;
    }
}
