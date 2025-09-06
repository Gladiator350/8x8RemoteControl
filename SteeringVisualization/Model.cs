namespace _8x8RemoteCar;
public class Wheel
{
    public double Angle { get; set; }
}

public class Axle
{
    public int Number { get; set; }
    public Wheel LeftWheel { get; set; }
    public Wheel RightWheel { get; set; }
    public double Position { get; set; }
}

public class Vehicle
{
    public double Length { get; set; }
    public double Width { get; set; }
    public List<Axle> Axles { get; set; } = new List<Axle>();
    public double PositionOfThePivotPoint { get; set; }

    public Vehicle(double length, double width, int axleCount, double positionOfThePivotPoint)
    {
        Length = length * 100;
        Width = width * 100;
        PositionOfThePivotPoint = positionOfThePivotPoint * 100;

        // Равномерно распределяем оси по длине машины
        double spacing = (100 * length) / (axleCount - 1);
        for (int i = 0; i < axleCount; i++)
        {
            double position = i * spacing;
            Axles.Add(new Axle
            {
                Number = i + 1,
                LeftWheel = new Wheel(),
                RightWheel = new Wheel(),
                Position = position
            });
        }
    }
}