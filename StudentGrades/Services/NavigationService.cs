using System;
using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;

namespace StudentGrades.Services
{
    public partial class NavigationService : ObservableObject, INavigationService
    {
        private readonly Stack<ObservableObject> _history = new();
        private readonly Func<Type, object?, ObservableObject> _viewModelFactory;

        private ObservableObject _currentViewModel = null!;
        public ObservableObject CurrentViewModel
        {
            get => _currentViewModel;
            private set => SetProperty(ref _currentViewModel, value);
        }

        public NavigationService(Func<Type, object?, ObservableObject> viewModelFactory)
        {
            _viewModelFactory = viewModelFactory;
        }

        public void NavigateTo<TViewModel>(object? parameter = null) where TViewModel : ObservableObject
        {
            if (CurrentViewModel != null)
                _history.Push(CurrentViewModel);

            CurrentViewModel = _viewModelFactory(typeof(TViewModel), parameter);
        }

        public void GoBack()
        {
            if (_history.Count > 0)
                CurrentViewModel = _history.Pop();
        }
    }
}

