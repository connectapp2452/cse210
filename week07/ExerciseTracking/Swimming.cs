namespace ExerciseTracking;

public class Swimming : Activity
{
    private readonly int _numberOfLaps;

    public Swimming(string date, int lengthInMinutes, int numberOfLaps)
        : base(date, lengthInMinutes)
    {
        _numberOfLaps = numberOfLaps;
    }

    public override double GetDistance()
    {
        // One lap is 50 meters. Convert meters to kilometers, then kilometers to miles.
        double kilometers = _numberOfLaps * 50 / 1000.0;
        return kilometers / 1.60934;
    }

    public override double GetSpeed()
    {
        if (GetLengthInMinutes() == 0)
        {
            return 0;
        }

        return GetDistance() / GetLengthInMinutes() * 60;
    }

    public override double GetPace()
    {
        if (GetDistance() == 0)
        {
            return 0;
        }

        return GetLengthInMinutes() / GetDistance();
    }

    protected override string GetName()
    {
        return "Swimming";
    }
}
