namespace ExerciseTracking;

class Program
{
    static void Main(string[] args)
    {
        // Creativity: added a Cycling activity that calculates distance, speed,
        // and pace using cycling data. It is also stored in the common Activity list.
        List<Activity> activities = new List<Activity>
        {
            new Running("03 Nov 2022", 30, 3.0),
            new Running("04 Nov 2022", 45, 4.5),
            new StationaryBicycling("05 Nov 2022", 60, 15.0),
            new StationaryBicycling("06 Nov 2022", 40, 12.0),
            new Swimming("07 Nov 2022", 30, 20),
            new Swimming("08 Nov 2022", 45, 32),
            new Cycling("09 Nov 2022", 75, 18.0)
        };

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}
