using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudentGrades.Models;
using StudentGrades.Services;
using StudentGrades.Services.Interfaces;
using System.Linq;

namespace StudentGrades.ViewModels
{
    public partial class DashboardViewModel : ObservableObject
    {
        private readonly IDataService _dataService;
        private readonly INavigationService _navService;
        private readonly IDialogService _dialogService;

        public System.Collections.ObjectModel.ObservableCollection<SubjectGrade> Subjects => _dataService.Subjects;

        public double Gpa => Subjects.Any() ? System.Math.Round(Subjects.Sum(s => s.Grade * s.Credits) / (double)Subjects.Sum(s => s.Credits), 2) : 0;
        public int FailuresCount => Subjects.Count(s => s.IsFailure);
        public int TotalCredits => Subjects.Sum(s => s.Credits);

        public DashboardViewModel(IDataService dataService, INavigationService navService, IDialogService dialogService)
        {
            _dataService = dataService;
            _navService = navService;
            _dialogService = dialogService;
            _dataService.Subjects.CollectionChanged += (s, e) => RefreshStats();
        }

        private void RefreshStats()
        {
            OnPropertyChanged(nameof(Gpa));
            OnPropertyChanged(nameof(FailuresCount));
            OnPropertyChanged(nameof(TotalCredits));
        }

        [RelayCommand]
        private void AddNew() => _navService.NavigateTo<EditSubjectViewModel>();

        [RelayCommand]
        private void Edit(SubjectGrade? item)
        {
            if (item != null)
                _navService.NavigateTo<EditSubjectViewModel>(item);
        }

        [RelayCommand]
        private void Delete(SubjectGrade? item)
        {
            if (item == null) return;

            if (_dialogService.ShowConfirmation($"Удалить дисциплину \"{item.Discipline}\"?", "Подтверждение"))
            {
                _dataService.RemoveSubject(item);
            }
        }
    }
}

