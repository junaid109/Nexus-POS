using CommunityToolkit.Mvvm.ComponentModel;

namespace NexusPOS.Shell.Interfaces;

public interface INavigationService
{
    /// <summary>Shows the screen for <typeparamref name="T"/> and returns its view model.</summary>
    T NavigateTo<T>() where T : ObservableObject;
}
