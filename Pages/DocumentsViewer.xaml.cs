using AwerZip.VMs;

namespace AwerZip.Pages;

public partial class DocumentsViewer : ContentPage
{
	public DocumentsViewer()
	{
		InitializeComponent();
		BindingContext = new DocumentsViewerVM();
	}
}
