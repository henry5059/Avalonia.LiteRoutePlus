using CommunityToolkit.Mvvm.ComponentModel;

namespace Avalonia.LiteRoutePlus;

public abstract class ViewModelNavigator : ObservableValidator, IViewModel
{
    protected internal INavigator Navigator
    {
        get => field
               ?? throw new InvalidOperationException("The Navigator is not available in the constructor. " +
                                                      "Use it only after the ViewModel has been created.");
        internal set;
    }

    public virtual void OnBecomeVisible() {}

    public virtual void OnMoveToBackground() {}
    
    public virtual void OnDestroy() {}
}