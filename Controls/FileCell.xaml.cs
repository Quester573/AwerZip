namespace AwerZip.Controls;

public partial class FileCell : ContentView
{
    public FileCell()
    {
        InitializeComponent();
    }

	// FileName
    public static readonly BindableProperty FileNameProperty =
		BindableProperty.Create(
			nameof(FileName),
			typeof(string),
			typeof(FileCell),
			string.Empty
        );
	public string FileName
	{
		get { return (string)GetValue(FileNameProperty); }
		set { SetValue(FileNameProperty, value); }
	}

	// FileIcon
	public static readonly BindableProperty FileIconProperty =
		BindableProperty.Create(
			nameof(FileIcon),
			typeof(Image),
			typeof(FileCell)
		);
	public Image FileIcon
	{
		get { return (Image)GetValue(FileIconProperty); }
		set { SetValue(FileIconProperty, value); }
	}
}
