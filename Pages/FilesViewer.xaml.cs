using AwerZip.VMs;

namespace AwerZip.Pages;

public partial class FilesViewer : ContentPage
{
	public FilesViewer()
	{
		InitializeComponent();
		BindingContext = new FilesViewerVM();
	}
}
