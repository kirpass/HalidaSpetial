using System;
using System.Windows;

namespace SmakLivery
{
    public partial class App : Application
    {
        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            try
            {
                await DbHelper.CreateDbAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось подключиться к БД:\n{ex.Message}",
                                "Ошибка инициализации",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown(1);
            }
        }
    }
}