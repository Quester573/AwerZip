namespace AwerZip.Controls;

public partial class FileCell : ContentView
{
    public FileCell()
    {
        InitializeComponent();
    }

    public static readonly BindableProperty FileNameProperty =
		BindableProperty.Create(
			nameof(FileName),
			typeof(string),
			typeof(FileCell),
			string.Empty,
            propertyChanged: OnFileNameChanged
        );
	public string FileName
	{
		get { return (string)GetValue(FileNameProperty); }
		set { SetValue(FileNameProperty, value); }
	}
	static void OnFileNameChanged(BindableObject bindable, object oldValue, object newValue)
	{
		var cell = (FileCell)bindable;
		cell.FileName = (string)newValue;
		cell.FileNameLabel.Text = (string)newValue;
	}
}