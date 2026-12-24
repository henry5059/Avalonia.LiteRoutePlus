namespace Avalonia.LiteRoutePlus;

public interface IViewModelFactory
{
    IViewModel CreateViewModel(Route route, INavigator navigator);
}