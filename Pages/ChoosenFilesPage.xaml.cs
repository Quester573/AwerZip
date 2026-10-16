using AwerZip.VMs;

namespace AwerZip.Pages;

public partial class ChoosenFilesPage : ContentPage
{
	public ChoosenFilesPage()
	{
        InitializeComponent();
		BindingContext = new ChoosenFilesPageVM();
	}
}
