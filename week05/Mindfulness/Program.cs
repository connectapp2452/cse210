namespace Mindfulness;

class Program
{
    static void Main(string[] args)
    {
        // Creativity: reflection and listing prompts cycle without repeats until each set is used.
        bool finished = false;

        while (!finished)
        {
            Console.WriteLine("=== Mindfulness Program ===");
            Console.WriteLine("1. Breathing Activity");
            Console.WriteLine("2. Reflection Activity");
            Console.WriteLine("3. Listing Activity");
            Console.WriteLine("0. Quit");
            Console.Write("Choose an option: ");

            string choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    new BreathingActivity().Run();
                    break;
                case "2":
                    new ReflectionActivity().Run();
                    break;
                case "3":
                    new ListingActivity().Run();
                    break;
                case "0":
                    finished = true;
                    break;
                case null:
                    finished = true;
                    break;
                default:
                    Console.WriteLine("Please choose 1, 2, 3, or 0.");
                    break;
            }

            Console.WriteLine();
        }

        Console.WriteLine("Thank you for taking time to be mindful.");
    }
}
