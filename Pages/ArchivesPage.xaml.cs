using AwerZip.VMs;

namespace AwerZip.Pages;

public partial class ArchivesPage : ContentPage
{
	public ArchivesPage()
	{
		InitializeComponent();
		BindingContext = new ArchivesPageVM();
	}
}
