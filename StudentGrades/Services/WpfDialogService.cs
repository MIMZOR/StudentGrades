using StudentGrades.Services.Interfaces;
using System.Windows;

namespace StudentGrades.Services
{
    public class WpfDialogService : IDialogService
    {
        public bool ShowConfirmation(string message, string title)
            => MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;

        public void ShowMessage(string message, string title)
            => MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);
    }
}

