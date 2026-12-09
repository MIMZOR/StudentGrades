using CommunityToolkit.Mvvm.ComponentModel;
using System.ComponentModel;

namespace StudentGrades.Services
{
    public interface INavigationService : INotifyPropertyChanged
    {
        ObservableObject CurrentViewModel { get; }
        void NavigateTo<TViewModel>(object parameter = null) where TViewModel : ObservableObject;
        void GoBack();
    }
}

