using PocketTools.Services;

namespace PocketTools;

public partial class App : Application
{
    private readonly AppShell _shell;

    public App(AppShell shell, ThemeService theme)
    {
        InitializeComponent();
        _shell = shell;
        theme.Apply(this);
    }

    protected override Window CreateWindow(IActivationState? activationState) => new(_shell);
}
