using StudentGrades.Models;
using System.Collections.ObjectModel;

namespace StudentGrades.Services.Interfaces
{
    public interface IDataService
    {
        ObservableCollection<SubjectGrade> Subjects { get; }
        void LoadData();
        void AddSubject(SubjectGrade subject);
        void UpdateSubject(SubjectGrade subject);
        void RemoveSubject(SubjectGrade subject);
    }
}
