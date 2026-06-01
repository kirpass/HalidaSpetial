using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;

namespace SmakLivery
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<Activity> Activities { get; } = new ObservableCollection<Activity>();

        private RelayCommand? _deleteCommand;
        private RelayCommand? _addCommand;
        private RelayCommand? _editCommand;
        private RelayCommand? _searchCommand;
        private RelayCommand? _resetSearchCommand; 
        private RelayCommand? _firstPageCommand;
        private RelayCommand? _prevPageCommand;
        private RelayCommand? _nextPageCommand;
        private RelayCommand? _lastPageCommand;
        private RelayCommand? _exitCommand; 

        private Activity? _selectedActivity;
        private string _searchText = "";
        private int _currentPage = 1;
        private int _pageSize = 10;
        private int _totalPages = 1;
        private int _totalItems = 0;
        private string _sortBy = "date";
        private bool _sortDescending = true;

        public RelayCommand DeleteCommand => _deleteCommand ??= new RelayCommand(
            async (o) => {
                if (o is Activity activity)
                {
                    if (MessageBox.Show($"Удалить активность '{activity.Type}'?", "Подтверждение",
                        MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                    {
                        await DbHelper.DeleteActivityAsync(activity.Id);
                        await LoadActivitiesAsync();
                    }
                }
            },
            (o) => o is Activity
        );

        public RelayCommand AddCommand => _addCommand ??= new RelayCommand(
            async (o) => {
                var window = new AddOrEditWindow(null);
                window.ShowDialog();
                if (window.ResultOk)
                    await LoadActivitiesAsync();
            }
        );

        public RelayCommand EditCommand => _editCommand ??= new RelayCommand(
            async (o) => {
                if (SelectedActivity != null)
                {
                    var window = new AddOrEditWindow(SelectedActivity);
                    window.ShowDialog();
                    if (window.ResultOk)
                        await LoadActivitiesAsync();
                }
            },
            (o) => SelectedActivity != null
        );

        public RelayCommand SearchCommand => _searchCommand ??= new RelayCommand(
            async (o) => {
                CurrentPage = 1;
                await LoadActivitiesAsync();
            }
        );

        
        public RelayCommand ResetSearchCommand => _resetSearchCommand ??= new RelayCommand(
            async (o) => {
                SearchText = "";
                CurrentPage = 1;
                await LoadActivitiesAsync();
            }
        );

        public RelayCommand FirstPageCommand => _firstPageCommand ??= new RelayCommand(
            async (o) => {
                CurrentPage = 1;
                await LoadActivitiesAsync();
            },
            (o) => CurrentPage > 1
        );

        public RelayCommand PrevPageCommand => _prevPageCommand ??= new RelayCommand(
            async (o) => {
                CurrentPage--;
                await LoadActivitiesAsync();
            },
            (o) => CurrentPage > 1
        );

        public RelayCommand NextPageCommand => _nextPageCommand ??= new RelayCommand(
            async (o) => {
                CurrentPage++;
                await LoadActivitiesAsync();
            },
            (o) => CurrentPage < TotalPages
        );

        public RelayCommand LastPageCommand => _lastPageCommand ??= new RelayCommand(
            async (o) => {
                CurrentPage = TotalPages;
                await LoadActivitiesAsync();
            },
            (o) => CurrentPage < TotalPages
        );

        public RelayCommand SortCommand => new RelayCommand(
            async (o) => {
                if (o is string sortBy)
                {
                    if (SortBy == sortBy)
                        SortDescending = !SortDescending;
                    else
                        SortBy = sortBy;
                    await LoadActivitiesAsync();
                }
            }
        );

        public RelayCommand ExitCommand => _exitCommand ??= new RelayCommand(
            (o) => Application.Current.Shutdown()
        );

        public Activity? SelectedActivity
        {
            get => _selectedActivity;
            set
            {
                _selectedActivity = value;
                OnPropertyChanged();
                (EditCommand as RelayCommand)?.RaiseCanExecuteChanged();
                (DeleteCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
            }
        }

        public int CurrentPage
        {
            get => _currentPage;
            set
            {
                _currentPage = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(PageInfo));
                (FirstPageCommand as RelayCommand)?.RaiseCanExecuteChanged();
                (PrevPageCommand as RelayCommand)?.RaiseCanExecuteChanged();
                (NextPageCommand as RelayCommand)?.RaiseCanExecuteChanged();
                (LastPageCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public int TotalPages
        {
            get => _totalPages;
            set
            {
                _totalPages = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(PageInfo));
            }
        }

        public string PageInfo => $"Страница {CurrentPage} из {TotalPages} (всего: {TotalItems})";

        public int TotalItems
        {
            get => _totalItems;
            set
            {
                _totalItems = value;
                OnPropertyChanged();
            }
        }

        public string SortBy
        {
            get => _sortBy;
            set
            {
                _sortBy = value;
                OnPropertyChanged();
            }
        }

        public bool SortDescending
        {
            get => _sortDescending;
            set
            {
                _sortDescending = value;
                OnPropertyChanged();
            }
        }

        public async Task LoadActivitiesAsync()
        {
            try
            {
                TotalItems = await DbHelper.GetTotalCountAsync(SearchText);
                TotalPages = (int)Math.Ceiling((double)TotalItems / _pageSize);

                if (CurrentPage > TotalPages && TotalPages > 0)
                    CurrentPage = TotalPages;

                var data = await DbHelper.GetActivitiesAsync(CurrentPage, _pageSize, SearchText, SortBy, SortDescending);
                Activities.Clear();
                foreach (var activity in data)
                    Activities.Add(activity);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}