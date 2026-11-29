using EcommerceMAUI.Views;

namespace EcommerceMAUI;

public partial class App : Application
{
    private static bool _IsNavigating;

    public App()
    {
        InitializeComponent();
        UserAppTheme = AppTheme.Light;
    }

    protected override Window CreateWindow(IActivationState activationState) => new(new LoginView());

    /// <summary>
    /// The page at the root of the window.
    /// </summary>
    public static Page RootPage
    {
        get => Current.Windows[0].Page;
        set => Current.Windows[0].Page = value;
    }

    /// <summary>
    /// Runs one navigation at a time: a second tap while a page is still opening is ignored,
    /// so a double tap never pushes the same page twice.
    /// </summary>
    public static async Task NavigateAsync(Func<INavigation, Task> navigate)
    {
        if (_IsNavigating)
        {
            return;
        }

        _IsNavigating = true;

        try
        {
            await navigate(RootPage.Navigation);
        }
        finally
        {
            _IsNavigating = false;
        }
    }

    public static Task<bool> ConfirmAsync(string title, string message, string accept, string cancel) =>
        RootPage.DisplayAlertAsync(title, message, accept, cancel);

    public static Task AlertAsync(string title, string message, string cancel) =>
        RootPage.DisplayAlertAsync(title, message, cancel);
}
