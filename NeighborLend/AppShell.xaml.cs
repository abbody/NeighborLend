using NeighborLend.Views;

namespace NeighborLend
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(ToolDetailsPage), typeof(ToolDetailsPage));
            Routing.RegisterRoute(nameof(AddToolPage), typeof(AddToolPage));
            Routing.RegisterRoute(nameof(EditToolPage), typeof(EditToolPage));
            Routing.RegisterRoute(nameof(AboutPage), typeof(AboutPage));
        }
    }
}
