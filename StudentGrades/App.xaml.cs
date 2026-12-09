using CommunityToolkit.Mvvm.ComponentModel;
using StudentGrades.Data;
using StudentGrades.Services;
using StudentGrades.ViewModels;
using StudentGrades.Views;
using System;
using System.Windows;

namespace StudentGrades
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // 1. Создаем контекст БД
            var dbContext = new AppDbContext();

            // 2. Создаем сервисы
            var dataService = new DataService(dbContext);
            var dialogService = new WpfDialogService();

            // 3. Загружаем данные из БД при старте
            dataService.LoadData();

            // 4. Настраиваем навигацию
            NavigationService? navService = null;

            Func<Type, object?, ObservableObject> vmFactory = (type, param) =>
            {
                if (type == typeof(DashboardViewModel))
                    return new DashboardViewModel(dataService, navService!, dialogService);

                if (type == typeof(EditSubjectViewModel))
                    return new EditSubjectViewModel(dataService, navService!, param);

                throw new ArgumentException($"Unknown VM type: {type}");
            };

            navService = new NavigationService(vmFactory);

            // 5. Главная ViewModel и запуск окна
            var mainVm = new MainViewModel(navService);
            var mainWindow = new MainWindow { DataContext = mainVm };
            mainWindow.Show();
        }
    }
}