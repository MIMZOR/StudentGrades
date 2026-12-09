using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudentGrades.Services;

namespace StudentGrades.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly INavigationService _navService;

        public ObservableObject CurrentViewModel => _navService.CurrentViewModel;
        public IRelayCommand GoBackCommand { get; }

        public MainViewModel(INavigationService navService)
        {
            _navService = navService;

            // Слушаем изменения текущей VM для обновления UI
            if (_navService is NavigationService concreteNav)
            {
                concreteNav.PropertyChanged += (s, e) =>
                {
                    if (e.PropertyName == nameof(NavigationService.CurrentViewModel))
                        OnPropertyChanged(nameof(CurrentViewModel));
                };
            }

            GoBackCommand = new RelayCommand(() => _navService.GoBack());

            // Стартовый экран
            _navService.NavigateTo<DashboardViewModel>();
        }
    }
}

