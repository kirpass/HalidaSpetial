using System.Windows;

namespace SmakLivery
{
    public partial class AddOrEditWindow : Window
    {
        public bool ResultOk { get; private set; } = false;

        public AddOrEditWindow(Activity? activity)
        {
            InitializeComponent();
            DataContext = new AddEditViewModel(activity);
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            var vm = DataContext as AddEditViewModel;
            if (vm?.SaveCommand.CanExecute(null) == true)
            {
                vm.SaveCommand.Execute(null);
                ResultOk = true;
                Close();
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}