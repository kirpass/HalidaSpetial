using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;

namespace SmakLivery
{
    public class AddEditViewModel
    {
        public Activity Activity { get; set; }
        public ObservableCollection<User> Users { get; set; } = new ObservableCollection<User>();
        public ObservableCollection<string> ActivityTypes { get; set; } = new ObservableCollection<string>
        {
            "Бег", "Ходьба", "Плавание", "Велосипед", "Тренажерный зал", "Йога"
        };

        public RelayCommand SaveCommand { get; set; }
        public RelayCommand CancelCommand { get; set; }
        public RelayCommand AddNewUserCommand { get; set; }

        private User? _selectedUser;
        private string _newUserName = "";
        private string _newUserGoal = "";

        public User? SelectedUser
        {
            get => _selectedUser;
            set
            {
                _selectedUser = value;
                if (value != null)
                    Activity.UserId = value.Id;
                (SaveCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public string NewUserName
        {
            get => _newUserName;
            set
            {
                _newUserName = value;
                (AddNewUserCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public string NewUserGoal
        {
            get => _newUserGoal;
            set
            {
                _newUserGoal = value;
                (AddNewUserCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public string SaveButtonText => Activity.Id == 0 ? "Добавить активность" : "Сохранить изменения";

        public AddEditViewModel(Activity? activity)
        {
            Activity = activity != null ? new Activity
            {
                Id = activity.Id,
                UserId = activity.UserId,
                UserFullName = activity.UserFullName,
                Type = activity.Type,
                Calories = activity.Calories,
                Date = activity.Date
            } : new Activity { Date = DateTime.Now, Calories = 0 };

            // ИСПРАВЛЕНО: используем лямбды без вызова CanExecute
            SaveCommand = new RelayCommand(async (o) => await SaveAsync(), (o) => IsValid());
            CancelCommand = new RelayCommand((o) => { });
            AddNewUserCommand = new RelayCommand(async (o) => await AddNewUserAsync(),
                (o) => !string.IsNullOrWhiteSpace(NewUserName) && !string.IsNullOrWhiteSpace(NewUserGoal));

            _ = LoadUsersAsync(); // ИСПРАВЛЕНО: добавляем _= для игнорирования предупреждения
        }

        private bool IsValid()
        {
            return Activity.UserId > 0 &&
                   !string.IsNullOrWhiteSpace(Activity.Type) &&
                   Activity.Calories > 0;
        }

        private async Task LoadUsersAsync()
        {
            try
            {
                var users = await DbHelper.GetUsersAsync();
                Users.Clear();
                foreach (var user in users)
                    Users.Add(user);

                if (Activity.UserId > 0)
                {
                    foreach (var user in Users)
                    {
                        if (user.Id == Activity.UserId)
                        {
                            SelectedUser = user;
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пользователей: {ex.Message}");
            }
        }

        private async Task AddNewUserAsync()
        {
            try
            {
                var newUser = new User
                {
                    FullName = NewUserName,
                    Goal = NewUserGoal
                };

                var userId = await DbHelper.AddUserAsync(newUser);
                newUser.Id = userId;
                Users.Add(newUser);
                SelectedUser = newUser;

                NewUserName = "";
                NewUserGoal = "";

                MessageBox.Show("Пользователь успешно добавлен!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления пользователя: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task SaveAsync()
        {
            try
            {
                if (Activity.Id == 0)
                    await DbHelper.AddActivityAsync(Activity);
                else
                    await DbHelper.UpdateActivityAsync(Activity);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                throw;
            }
        }
    }
}