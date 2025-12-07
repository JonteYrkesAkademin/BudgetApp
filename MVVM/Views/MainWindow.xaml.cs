using BudgetApp.MVVM.ViewModels;
using System.Windows;

namespace BudgetApp.MVVM.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            var app = (App)Application.Current;
            DataContext = new MainViewModel(app.DataService);
        }
    }
}