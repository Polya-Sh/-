using System.Windows;

namespace OxyPlotExample  // Должно совпадать с x:Class
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Создаем ViewModel прямо здесь для проверки
            var viewModel = new MainViewModel();
            DataContext = viewModel;

            // Для отладки - проверим, создалась ли модель
            System.Diagnostics.Debug.WriteLine($"PlotModel created: {viewModel.PlotModel != null}");
            System.Diagnostics.Debug.WriteLine($"Series count: {viewModel.PlotModel?.Series.Count}");

        }
    }
}