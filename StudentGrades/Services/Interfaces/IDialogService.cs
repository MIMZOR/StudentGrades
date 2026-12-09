namespace StudentGrades.Services.Interfaces
{
    public interface IDialogService
    {
        bool ShowConfirmation(string message, string title);
        void ShowMessage(string message, string title);
    }
}
