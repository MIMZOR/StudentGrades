using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudentGrades.Models;
using StudentGrades.Services;
using StudentGrades.Services.Interfaces;
using System.Windows.Automation;

namespace StudentGrades.ViewModels 
{
    public partial class EditSubjectViewModel : ObservableObject
    {
        private readonly IDataService _dataService;
        private readonly INavigationService _navService;
        private readonly SubjectGrade? _originalItem;

        public string Title => _originalItem == null ? "Добавление дисциплины" : "Редактирование дисциплины";

        [ObservableProperty] private string _discipline = string.Empty;

        // Добавляем уведомление кнопки Сохранить при изменении оценки
        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
        private int _grade = 5;

        [ObservableProperty] private int _credits = 1;
        [ObservableProperty] private string _controlType = "Экзамен";

        // Свойство для отображения ошибки в XAML
        public bool IsGradeInvalid => Grade < 2 || Grade > 5;

        // Обновляем свойство IsGradeInvalid при изменении оценки
        partial void OnGradeChanged(int value)
        {
            OnPropertyChanged(nameof(IsGradeInvalid));
        }

        public EditSubjectViewModel(IDataService dataService, INavigationService navService, object? parameter = null)
        {
            _dataService = dataService;
            _navService = navService;

            if (parameter is SubjectGrade item)
            {
                _originalItem = item;
                Discipline = item.Discipline;
                Grade = item.Grade;
                Credits = item.Credits;
                ControlType = item.ControlType;
            }
        }

        [RelayCommand(CanExecute = nameof(CanSave))]
        private void Save()
        {
            if (_originalItem == null)
            {
                _dataService.AddSubject(new SubjectGrade
                {
                    Discipline = Discipline,
                    Grade = Grade,
                    Credits = Credits,
                    ControlType = ControlType
                });
            }
            else
            {
                _originalItem.Discipline = Discipline;
                _originalItem.Grade = Grade;
                _originalItem.Credits = Credits;
                _originalItem.ControlType = ControlType;
                _dataService.UpdateSubject(_originalItem);
            }
            _navService.GoBack();
        }

        private bool CanSave() =>
        !string.IsNullOrWhiteSpace(Discipline) &&
        Grade is >= 2 and <= 5 &&
        Credits > 0;

        [RelayCommand]
        private void Cancel() => _navService.GoBack();
    }
}


