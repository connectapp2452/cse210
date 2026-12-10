namespace ExerciseTracking;

public class StationaryBicycling : Activity
{
    private readonly double _speedInMilesPerHour;

    public StationaryBicycling(
        string date,
        int lengthInMinutes,
        double speedInMilesPerHour)
        : base(date, lengthInMinutes)
    {
        _speedInMilesPerHour = speedInMilesPerHour;
    }

    public override double GetDistance()
    {
        return _speedInMilesPerHour * GetLengthInMinutes() / 60;
    }

    public override double GetSpeed()
    {
        return _speedInMilesPerHour;
    }

    public override double GetPace()
    {
        if (_speedInMilesPerHour == 0)
        {
            return 0;
        }

        return 60 / _speedInMilesPerHour;
    }

    protected override string GetName()
    {
        return "Stationary Bicycling";
    }
}
