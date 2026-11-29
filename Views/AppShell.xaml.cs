namespace EcommerceMAUI;

public partial class AppShell : Shell
{
    /// <summary>
    /// Idle time after the shell shows before the other tabs are built, then between each of them.
    /// </summary>
    private const int WARM_UP_GAP_MS = 800;

    public AppShell()
    {
        InitializeComponent();
        Loaded += (_, _) => WarmUpTabs();
    }

    /// <summary>
    /// Builds the tab pages that are not showing yet, one at a time while the app is idle,
    /// so the first visit to each tab is as quick as every later one.
    /// </summary>
    private async void WarmUpTabs()
    {
        foreach (ShellContent content in Items.SelectMany(item => item.Items).SelectMany(section => section.Items))
        {
            await Task.Delay(WARM_UP_GAP_MS);

            if (Handler is null)
            {
                return;
            }

            ((IShellContentController)content).GetOrCreateContent();
        }
    }
}
