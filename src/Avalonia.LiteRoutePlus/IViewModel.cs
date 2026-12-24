namespace Avalonia.LiteRoutePlus;

public interface IViewModel
{
    void OnBecomeVisible();
    void OnMoveToBackground();
    void OnDestroy();
}