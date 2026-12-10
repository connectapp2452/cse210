namespace ExerciseTracking;

public class Running : Activity
{
    private readonly double _distanceInMiles;

    public Running(string date, int lengthInMinutes, double distanceInMiles)
        : base(date, lengthInMinutes)
    {
        _distanceInMiles = distanceInMiles;
    }

    public override double GetDistance()
    {
        return _distanceInMiles;
    }

    public override double GetSpeed()
    {
        if (GetLengthInMinutes() == 0)
        {
            return 0;
        }

        return _distanceInMiles / GetLengthInMinutes() * 60;
    }

    public override double GetPace()
    {
        if (_distanceInMiles == 0)
        {
            return 0;
        }

        return GetLengthInMinutes() / _distanceInMiles;
    }

    protected override string GetName()
    {
        return "Running";
    }
}
