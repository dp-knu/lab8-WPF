using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using LiveCharts;
using LiveCharts.Wpf;

namespace lab8
{
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        private readonly ExpCalculator calculator = new ExpCalculator();

        public double StartX { get; set; } = -9.42;
        public double EndX { get; set; } = 9.42;
        public double Step { get; set; } = 0.5;

        public ObservableCollection<ResultRow> Results { get; set; } = new ObservableCollection<ResultRow>();
        public SeriesCollection ChartSeries { get; set; } = new SeriesCollection();

        public ICommand CalculateCommand { get; }

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
            CalculateCommand = new RelayCommand(Calculate);
            Calculate();
        }

        private void Calculate()
        {
            Results.Clear();
            ChartSeries.Clear();

            var loopValues = new ChartValues<double>();
            var recValues = new ChartValues<double>();
            var exactValues = new ChartValues<double>();

            for (double x = StartX; x <= EndX + 0.001; x += Step)
            {
                double loopRes = calculator.CalculateByLoop(x);
                double recRes = calculator.CalculateByRecursion(x);
                double exact = Math.Exp(x);

                Results.Add(new ResultRow
                {
                    X = x,
                    LoopValue = loopRes,
                    RecValue = recRes,
                    Exact = exact,
                    Error = Math.Abs(loopRes - exact)
                });

                loopValues.Add(loopRes);
                recValues.Add(recRes);
                exactValues.Add(exact);
            }

            ChartSeries.Add(new LineSeries { Title = "Math.Exp(x)", Values = exactValues, Stroke = System.Windows.Media.Brushes.Red });
            ChartSeries.Add(new LineSeries { Title = "Цикл", Values = loopValues, Stroke = System.Windows.Media.Brushes.Blue });
            ChartSeries.Add(new LineSeries { Title = "Рекурсія", Values = recValues, Stroke = System.Windows.Media.Brushes.Green });

            OnPropertyChanged(nameof(Results));
            OnPropertyChanged(nameof(ChartSeries));
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string prop) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }

    public class ResultRow
    {
        public double X { get; set; }
        public double LoopValue { get; set; }
        public double RecValue { get; set; }
        public double Exact { get; set; }
        public double Error { get; set; }
    }

    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        public RelayCommand(Action execute) => _execute = execute;
        public bool CanExecute(object parameter) => true;
        public void Execute(object parameter) => _execute();
        public event EventHandler CanExecuteChanged;
    }
}