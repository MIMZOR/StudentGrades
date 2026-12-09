using CommunityToolkit.Mvvm.ComponentModel;

namespace StudentGrades.Models;

public partial class SubjectGrade : ObservableObject
{
    public int Id { get; set; }

    [ObservableProperty] private string _discipline = string.Empty;
    [ObservableProperty] private int _grade = 2;
    [ObservableProperty] private int _credits = 1;
    [ObservableProperty] private string _controlType = "Экзамен";

    public bool IsFailure => Grade == 2;
    public int WeightedPoints => Grade * Credits;

    partial void OnGradeChanged(int value)
    {
        OnPropertyChanged(nameof(IsFailure));
        OnPropertyChanged(nameof(WeightedPoints));
    }
}