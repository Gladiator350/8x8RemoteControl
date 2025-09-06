using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace _8x8RemoteCar;

public partial class MainWindow : Window
{
    private MainViewModel _viewModel;
    
    public MainWindow()
    {
        InitializeComponent();
        _viewModel = new MainViewModel();
        DataContext = _viewModel;
        
        _viewModel.PropertyChanged += ViewModel_PropertyChanged;
        DrawVehicle();
    }
    
    private void ViewModel_PropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MainViewModel.Vehicle) || 
            e.PropertyName == nameof(MainViewModel.SteeringAngle))
        {
            DrawVehicle();
        }
    }
    
    private void DrawVehicle()
{
    VehicleCanvas.Children.Clear();
    
    if (_viewModel.Vehicle == null) return;
    
    // Центральные точки для размещения машины
    double centerX = VehicleCanvas.ActualWidth / 2;
    double centerY = VehicleCanvas.ActualHeight / 2;
    
    // Рисуем шасси
    var chassis = new Rectangle
    {
        Stroke = Brushes.Black,
        StrokeThickness = 2,
        Fill = new SolidColorBrush(Color.FromArgb(0x60, 0xAD, 0xD8, 0xE6)),
        Width = _viewModel.Vehicle.Length,
        Height = _viewModel.Vehicle.Width
    };
    
    Canvas.SetLeft(chassis, centerX - _viewModel.Vehicle.Length / 2);
    Canvas.SetTop(chassis, centerY - _viewModel.Vehicle.Width / 2);
    VehicleCanvas.Children.Add(chassis);
    
    // Рисуем оси и колеса
    foreach (var axle in _viewModel.Vehicle.Axles)
    {
        // Позиция оси по длине машины
        double axleX = centerX - _viewModel.Vehicle.Length / 2 + axle.Position;
        
        // Ось (линия между колесами)
        var axleLine = new Line
        {
            Stroke = Brushes.Gray,
            StrokeThickness = 2,
            X1 = axleX,
            X2 = axleX,
            Y1 = centerY - _viewModel.Vehicle.Width / 2,
            Y2 = centerY + _viewModel.Vehicle.Width / 2
        };
        
        VehicleCanvas.Children.Add(axleLine);
        
        // Левое колесо (верхнее)
        DrawWheel(axleX, centerY + _viewModel.Vehicle.Width / 2, axle.LeftWheel.Angle, Brushes.Black);
        
        // Правое колесо (нижнее)
        DrawWheel(axleX, centerY - _viewModel.Vehicle.Width / 2, axle.RightWheel.Angle, Brushes.Black);
    }
}

    private void DrawWheel(double centerX, double centerY, double angle, Brush color)
    {
        var wheel = new Rectangle
        {
            Stroke = color,
            StrokeThickness = 2,
            Fill = Brushes.LightGray,
            Width = 30,
            Height = 10,
            RenderTransformOrigin = new Point(0.5, 0.5)
        };

        var transform = new RotateTransform(angle);
        wheel.RenderTransform = transform;

        Canvas.SetLeft(wheel, centerX - wheel.Width / 2);
        Canvas.SetTop(wheel, centerY - wheel.Height / 2);

        VehicleCanvas.Children.Add(wheel);
    }
}