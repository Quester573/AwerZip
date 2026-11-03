using AwerZip.Pages;

namespace AwerZip
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(MainPage), typeof(MainPage));
            Routing.RegisterRoute(nameof(DocumentsViewer), typeof(DocumentsViewer));
            Routing.RegisterRoute(nameof(FilesViewer), typeof(FilesViewer));
            Routing.RegisterRoute(nameof(ImagesViewer), typeof(ImagesViewer));
        }
    }
}
