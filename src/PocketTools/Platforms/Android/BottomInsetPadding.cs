using Android.Views;
using AndroidX.Core.View;
using AView = Android.Views.View;

namespace PocketTools;

/// <summary>
/// Pads the bottom of a scrolling list (the RecyclerView behind a CollectionView) by the navigation bar or keyboard
/// height, whichever is taller, so its last item can scroll clear of them. Content is still drawn in that padding,
/// so it shows through the transparent navigation bar. This is what <c>SafeAreaEdges</c> does for scroll views, which
/// doesn't apply to CollectionView.
/// </summary>
internal sealed class BottomInsetPadding : Java.Lang.Object, IOnApplyWindowInsetsListener, AView.IOnAttachStateChangeListener,
    ViewTreeObserver.IOnGlobalLayoutListener
{
    private readonly AView _view;

    private BottomInsetPadding(AView view) => _view = view;

    public static void Attach(AView view)
    {
        if (view.GetTag(Resource.Id.bottom_inset_padding) is not null)
        {
            return;
        }

        var listener = new BottomInsetPadding(view);
        view.SetTag(Resource.Id.bottom_inset_padding, listener);

        if (view is Android.Views.ViewGroup group)
        {
            group.SetClipToPadding(false);
        }

        // Insets are read from the window rather than taken from the ones dispatched to the view, as a parent may
        // have consumed them already. Layout passes are a fallback trigger in case dispatch doesn't reach the view.
        ViewCompat.SetOnApplyWindowInsetsListener(view, listener);
        view.AddOnAttachStateChangeListener(listener);

        if (view.IsAttachedToWindow)
        {
            listener.OnViewAttachedToWindow(view);
        }
    }

    public WindowInsetsCompat? OnApplyWindowInsets(AView? v, WindowInsetsCompat? insets)
    {
        Update();
        return insets;
    }

    public void OnViewAttachedToWindow(AView attachedView)
    {
        attachedView.ViewTreeObserver?.AddOnGlobalLayoutListener(this);
        ViewCompat.RequestApplyInsets(attachedView);
        Update();
    }

    public void OnViewDetachedFromWindow(AView detachedView) =>
        detachedView.ViewTreeObserver?.RemoveOnGlobalLayoutListener(this);

    public void OnGlobalLayout() => Update();

    private void Update()
    {
        if (ViewCompat.GetRootWindowInsets(_view) is not { } insets)
        {
            return;
        }

        var navigationBar = insets.GetInsets(WindowInsetsCompat.Type.NavigationBars())?.Bottom ?? 0;
        var keyboard = insets.GetInsets(WindowInsetsCompat.Type.Ime())?.Bottom ?? 0;
        var bottom = Math.Max(navigationBar, keyboard);

        if (_view.PaddingBottom != bottom)
        {
            _view.SetPadding(_view.PaddingLeft, _view.PaddingTop, _view.PaddingRight, bottom);
        }
    }
}
