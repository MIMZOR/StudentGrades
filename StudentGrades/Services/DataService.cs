using StudentGrades.Data;
using StudentGrades.Models;
using StudentGrades.Services.Interfaces;
using System.Collections.ObjectModel;

namespace StudentGrades.Services
{
    public class DataService : IDataService
    {
        private readonly AppDbContext _context;
        public ObservableCollection<SubjectGrade> Subjects { get; } = new();

        public DataService(AppDbContext context)
        {
            _context = context;
        }

        public void LoadData()
        {
            var subjectsFromDb = _context.Subjects.ToList();
            Subjects.Clear();
            foreach (var subject in subjectsFromDb)
            {
                Subjects.Add(subject);
            }
        }

        public void AddSubject(SubjectGrade subject)
        {
            _context.Subjects.Add(subject);
            _context.SaveChanges();
            Subjects.Add(subject);
        }

        public void UpdateSubject(SubjectGrade subject)
        {
            _context.Subjects.Update(subject);
            _context.SaveChanges();
        }

        public void RemoveSubject(SubjectGrade subject)
        {
            _context.Subjects.Remove(subject);
            _context.SaveChanges();
            Subjects.Remove(subject);
        }
    }
}