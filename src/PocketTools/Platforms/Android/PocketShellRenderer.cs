using Google.Android.Material.AppBar;
using Microsoft.Maui.Controls.Handlers.Compatibility;
using Microsoft.Maui.Controls.Platform.Compatibility;
using Microsoft.Maui.Platform;
using AToolbar = AndroidX.AppCompat.Widget.Toolbar;
using MauiColor = Microsoft.Maui.Graphics.Color;

namespace PocketTools;

/// <summary>
/// Shell renderer whose top bar fills the status bar strip with its own colour. Shell draws the toolbar in
/// <c>Shell.BackgroundColor</c>, but the bar around it (which also sits behind the clock and battery) keeps the
/// Android theme's <c>colorPrimary</c>, so the two don't match when the toolbar colour differs (dark theme).
/// </summary>
internal sealed class PocketShellRenderer : ShellRenderer
{
    protected override IShellToolbarAppearanceTracker CreateToolbarAppearanceTracker() =>
        new StatusBarMatchingToolbarTracker(this);

    private sealed class StatusBarMatchingToolbarTracker(IShellContext shellContext)
        : ShellToolbarAppearanceTracker(shellContext)
    {
        // Called on every appearance change, including theme switches, so the strip follows the toolbar live.
        protected override void SetColors(AToolbar toolbar, IShellToolbarTracker toolbarTracker,
            MauiColor foreground, MauiColor background, MauiColor title)
        {
            base.SetColors(toolbar, toolbarTracker, foreground, background, title);

            if (background is not null && toolbar.Parent is AppBarLayout appBar)
            {
                appBar.SetBackgroundColor(background.ToPlatform());
            }
        }
    }
}
