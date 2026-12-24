using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.Threading;

namespace Avalonia.LiteRoutePlus;

public class NavigationHost : ContentControl
{
    private TopLevel? _topLevel;
    private Navigator? _navigator;

    public static readonly StyledProperty<INavigator> NavigatorProperty = AvaloniaProperty.Register<NavigationHost, INavigator>(
        nameof(Navigator));

    public static readonly StyledProperty<Route> InitialRouteProperty = AvaloniaProperty.Register<NavigationHost, Route>(
        nameof(InitialRoute));

    public static readonly StyledProperty<IViewModelFactory> ViewModelFactoryProperty = AvaloniaProperty.Register<NavigationHost, IViewModelFactory>(
        nameof(ViewModelFactory));

    public IViewModelFactory ViewModelFactory
    {
        get => GetValue(ViewModelFactoryProperty);
        set => SetValue(ViewModelFactoryProperty, value);
    }

    public static readonly DirectProperty<NavigationHost, IViewModel?> CurrentViewModelProperty = AvaloniaProperty.RegisterDirect<NavigationHost, IViewModel?>(
        nameof(CurrentViewModel), o => o.CurrentViewModel, (o, v) => o.CurrentViewModel = v);

    public IViewModel? CurrentViewModel
    {
        get;
        set => SetAndRaise(CurrentViewModelProperty, ref field!, value);
    }

    public static readonly StyledProperty<IPageTransition> PageTransitionProperty = AvaloniaProperty.Register<NavigationHost, IPageTransition>(
        nameof(PageTransition), defaultValue: new ScaleTransition());

    public IPageTransition PageTransition
    {
        get => GetValue(PageTransitionProperty);
        set => SetValue(PageTransitionProperty, value);
    }

    public NavigationHost()
    {
        var transitioningContentControl = new TransitioningContentControl
        {
            [!ContentProperty] = this[!CurrentViewModelProperty],
            [!PageTransitionProperty] = this[!PageTransitionProperty],
            PageTransition = PageTransition
        };
        Content = transitioningContentControl;
    }

    public NavigationHost(Route initialRoute, IViewModelFactory viewModelFactory)
        : this()
    {
        InitialRoute = initialRoute;
        ViewModelFactory = viewModelFactory;
    }

    private void SetCurrentViewModel(IViewModel? viewModel)
    {
        Dispatcher.UIThread.Post(() => CurrentViewModel = viewModel);
    }

    protected override void OnInitialized()
    {
        base.OnInitialized();
        if(this.TryFindResource("ViewModelFactory", out var factory) && factory is IViewModelFactory vmFactory)
        {
            ViewModelFactory = vmFactory;
        }
        
        if (InitialRoute is null)
            throw new InvalidOperationException("The " + nameof(InitialRoute) +" has not been set on the navigation host.");
        if (ViewModelFactory is null)
            throw new InvalidOperationException("The " + nameof(ViewModelFactory) + " has not been set on the navigation host.");
        _topLevel = TopLevel.GetTopLevel(this);
        if (_topLevel != null)
            _topLevel.BackRequested += OnBackRequested;
        _navigator = new Navigator(ViewModelFactory, InitialRoute);
        Navigator = _navigator;
        _navigator.CurrentEntryChanged += OnCurrentEntryChanged;
        // SetCurrentViewModel(Navigator.CurrentEntry.ViewModel);
        CurrentViewModel = _navigator.CurrentEntry.ViewModel;
    }

    private void OnBackRequested(object? sender, RoutedEventArgs e)
    {
        if (!Navigator.CanGoBack()) return;
        
        Navigator.GoBack();
        e.Handled = true;
    }

    private void OnCurrentEntryChanged(NavEntry newEntry)
    {
        var newViewModel = newEntry.ViewModel;
        SetCurrentViewModel(newViewModel);
    }

    protected override void OnDetachedFromLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        if (_navigator is not null)
        {
            _navigator.CurrentEntryChanged -= OnCurrentEntryChanged;
            _navigator = null;
        }

        if (_topLevel is not null)
        {
            _topLevel.BackRequested -= OnBackRequested;
            _topLevel = null;
        }

        base.OnDetachedFromLogicalTree(e);
    }

    public INavigator Navigator
    {
        get => GetValue(NavigatorProperty);
        set => SetValue(NavigatorProperty, value);
    }
    public Route InitialRoute
    {
        get => GetValue(InitialRouteProperty);
        set => SetValue(InitialRouteProperty, value);
    }
}