using AwerZip.VMs;

namespace AwerZip.Pages;

public partial class ImagesViewer : ContentPage
{
	public ImagesViewer(ImagesViewerVM vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}
