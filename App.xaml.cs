using OxyPlot;
using OxyPlot.Series;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

public class MainViewModel : INotifyPropertyChanged
{
    public PlotModel PlotModel { get; private set; }

    public MainViewModel()
    {
        // Создаем модель графика
        PlotModel = new PlotModel { Title = "Пример графика" };

        // Создаем линейную серию
        var lineSeries = new LineSeries
        {
            Title = "Синус",
            Color = OxyColors.Blue,
            StrokeThickness = 2,
            MarkerType = MarkerType.Circle,
            MarkerSize = 4,
            MarkerStroke = OxyColors.Red
        };

        // Добавляем точки
        for (double x = 0; x < 2 * Math.PI; x += 0.1)
        {
            lineSeries.Points.Add(new DataPoint(x, Math.Sin(x)));
        }

        // Добавляем серию на график
        PlotModel.Series.Add(lineSeries);

        // Настройка осей
        PlotModel.Axes.Add(new OxyPlot.Axes.LinearAxis
        {
            Position = OxyPlot.Axes.AxisPosition.Bottom,
            Title = "X",
            MajorGridlineStyle = LineStyle.Solid,
            MinorGridlineStyle = LineStyle.Dot
        });

        PlotModel.Axes.Add(new OxyPlot.Axes.LinearAxis
        {
            Position = OxyPlot.Axes.AxisPosition.Left,
            Title = "Y",
            MajorGridlineStyle = LineStyle.Solid,
            MinorGridlineStyle = LineStyle.Dot
        });
    }

    public event PropertyChangedEventHandler PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}