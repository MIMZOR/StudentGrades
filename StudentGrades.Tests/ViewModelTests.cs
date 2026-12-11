using System.Collections.ObjectModel;
using Moq;
using StudentGrades.Models;
using StudentGrades.Services;
using StudentGrades.Services.Interfaces;
using StudentGrades.ViewModels;
using Xunit;

namespace StudentGrades.Tests;

public class ViewModelTests
{
    // Тест 1 - оценка должна быть от 2 до 5
    [Theory]
    [InlineData(1, false)] // Меньше минимума
    [InlineData(2, true)]  // Нижняя граница
    [InlineData(5, true)]  // Верхняя граница
    [InlineData(6, false)] // Больше максимума
    public void SaveCommand_CanExecute_ValidatesGradeBoundaries(int grade, bool expectedCanExecute)
    {
        // Arrange
        var mockDataService = new Mock<IDataService>();
        var mockNavService = new Mock<INavigationService>();
        var vm = new EditSubjectViewModel(mockDataService.Object, mockNavService.Object);

        vm.Discipline = "Математика";
        vm.Credits = 1;

        // Act
        vm.Grade = grade;

        // Assert
        Assert.Equal(expectedCanExecute, vm.SaveCommand.CanExecute(null));
    }

    // Тест 2 - расчет GPA при пустой коллекции
    [Fact]
    public void Gpa_WhenSubjectsListIsEmpty_ReturnsZero()
    {
        // Arrange
        var mockDataService = new Mock<IDataService>();
        var mockNavService = new Mock<INavigationService>();
        var mockDialogService = new Mock<IDialogService>();

        // Возвращаем пустую коллекцию
        mockDataService.Setup(s => s.Subjects).Returns(new ObservableCollection<SubjectGrade>());

        var vm = new DashboardViewModel(mockDataService.Object, mockNavService.Object, mockDialogService.Object);

        // Act
        var result = vm.Gpa;

        // Assert
        Assert.Equal(0, result); // Убеждаемся, что нет деления на ноль (исключения)
    }
}