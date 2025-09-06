using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Input;
namespace _8x8RemoteCar;
public class MainViewModel : INotifyPropertyChanged
{
    private Vehicle _vehicle;
    private double _turnRadius = 10;
    private double _steeringAngle;
    private double _positionOfThePivotPoint = 4;
    private double _length = 4;
    private double _width = 2;

    private double _firstWheelAngle;
    private double _secondWheelAngle;
    private double _thirdWheelAngle;
    private double _fourthWheelAngle;
    private double _fifthWheelAngle;
    private double _sixthWheelAngle;
    private double _seventhWheelAngle;
    private double _eighthWheelAngle;
    public Vehicle Vehicle
    {
        get => _vehicle;
        set
        {
            _vehicle = value;
            OnPropertyChanged();
        }
    }

    public double PositionOfThePivotPointS
    {
        get => _positionOfThePivotPoint;
        set
        {
            _positionOfThePivotPoint = value;
            OnPropertyChanged();
        }
    }
    public double Length
    {
        get => _length;
        set
        {
            _length = value;
            OnPropertyChanged();
        }
    }
    
    public double Width
    {
        get => _width;
        set
        {
            _width = value;
            OnPropertyChanged();
        }
    }
    public double TurnRadius
    {
        get => _turnRadius;
        set
        {
            _turnRadius = value;
            OnPropertyChanged();
        }
    }
    
    public double SteeringAngle
    {
        get => _steeringAngle;
        set
        {
            _steeringAngle = value;
            OnPropertyChanged();
            UpdateWheelAngles();
        }
    }
    public double FirstWheelAngle
    {
        get => _firstWheelAngle;
        set
        {
            _firstWheelAngle = value;
            OnPropertyChanged();
        }
    }
    public double SecondWheelAngle
    {
        get => _secondWheelAngle;
        set
        {
            _secondWheelAngle = value;
            OnPropertyChanged();
        }
    }
    public double ThirdWheelAngle
    {
        get => _thirdWheelAngle;
        set
        {
            _thirdWheelAngle = value;
            OnPropertyChanged();
        }
    }
    public double FourthWheelAngle
    {
        get => _fourthWheelAngle;
        set
        {
            _fourthWheelAngle = value;
            OnPropertyChanged();
        }
    }
    public double FifthWheelAngle
    {
        get => _fifthWheelAngle;
        set
        {
            _fifthWheelAngle = value;
            OnPropertyChanged();
        }
    }
    public double SixthWheelAngle
    {
        get => _sixthWheelAngle;
        set
        {
            _sixthWheelAngle = value;
            OnPropertyChanged();
        }
    }
    public double SeventhWheelAngle
    {
        get => _seventhWheelAngle;
        set
        {
            _seventhWheelAngle = value;
            OnPropertyChanged();
        }
    }
    public double EighthWheelAngle
    {
        get => _eighthWheelAngle;
        set
        {
            _eighthWheelAngle = value;
            OnPropertyChanged();
        }
    }
    public ICommand InitializeVehicleCommand { get; }
    
    public MainViewModel()
    {
        InitializeVehicleCommand = new RelayCommand(InitializeVehicle);
        InitializeVehicle(null);
    }
    
    private void InitializeVehicle(object parameter)
    {
        // Значения по умолчанию
        Vehicle = new Vehicle(Length*1, Width*1, 4, PositionOfThePivotPointS*1);
        UpdateWheelAngles();
    }
    
    private void UpdateWheelAngles()
    {

        var mainTuringRadius = Vehicle.PositionOfThePivotPoint / Math.Tan((SteeringAngle / 180) * Math.PI);
        TurnRadius = mainTuringRadius / 100;
        // Здесь будет логика расчета углов поворота колес
        // на основе радиуса поворота и угла рулевого колеса
        // Пример простой логики (замените на свою):
        foreach (var axle in Vehicle.Axles)
        {
            double factor = Math.Round(1.0 - Math.Round(Math.Abs(axle.Position / Vehicle.Length), 2), 2);
            
            axle.LeftWheel.Angle = (180/Math.PI) * Math.Atan((Vehicle.PositionOfThePivotPoint-axle.Position)/(mainTuringRadius + Vehicle.Width/2));
            axle.RightWheel.Angle = (180/Math.PI) * Math.Atan((Vehicle.PositionOfThePivotPoint-axle.Position)/(mainTuringRadius - Vehicle.Width/2));
            switch (factor)
            {
                case 1:
                    FirstWheelAngle = axle.LeftWheel.Angle;
                    SecondWheelAngle = axle.RightWheel.Angle;
                    break;
                case 0.67:
                    ThirdWheelAngle = axle.LeftWheel.Angle;
                    FourthWheelAngle = axle.RightWheel.Angle;
                    break;
                case 0.33:
                    FifthWheelAngle = axle.LeftWheel.Angle;
                    SixthWheelAngle = axle.RightWheel.Angle;
                    break;
                case 0:
                    SeventhWheelAngle = axle.LeftWheel.Angle;
                    EighthWheelAngle = axle.RightWheel.Angle;
                    break;
            }
        }
    }
    
    public event PropertyChangedEventHandler PropertyChanged;
    
    protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

public class RelayCommand : ICommand
{
    private readonly Action<object> _execute;
    private readonly Func<object, bool> _canExecute;

    public RelayCommand(Action<object> execute, Func<object, bool> canExecute = null)
    {
        _execute = execute;
        _canExecute = canExecute;
    }

    public bool CanExecute(object parameter) => _canExecute == null || _canExecute(parameter);

    public void Execute(object parameter) => _execute(parameter);

    public event EventHandler CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }
}