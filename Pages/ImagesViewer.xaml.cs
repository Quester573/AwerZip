using AwerZip.VMs;

namespace AwerZip.Pages;

public partial class ImagesViewer : ContentPage
{
	public ImagesViewer()
	{
		InitializeComponent();
		BindingContext = new ImagesViewerVM();
	}
}
