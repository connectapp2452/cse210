class Program
{
    static void Main(string[] args)
    {
        // Creativity: choose a passage at random and hide only words that are still visible.
        Scripture[] scriptureLibrary =
        {
            new Scripture(
                new Reference("Proverbs", 3, 5, 6),
                "Trust in the LORD with all thine heart; and lean not unto thine own understanding. " +
                "In all thy ways acknowledge him, and he shall direct thy paths."),
            new Scripture(
                new Reference("John", 3, 16),
                "For God so loved the world, that he gave his only begotten Son, " +
                "that whosoever believeth in him should not perish, but have everlasting life."),
            new Scripture(
                new Reference("Psalm", 23, 1),
                "The LORD is my shepherd; I shall not want.")
        };

        Scripture scripture = scriptureLibrary[Random.Shared.Next(scriptureLibrary.Length)];

        while (true)
        {
            if (!Console.IsOutputRedirected)
            {
                Console.Clear();
            }

            Console.WriteLine(scripture.GetDisplayText());

            if (scripture.IsCompletelyHidden())
            {
                break;
            }

            Console.WriteLine();
            Console.Write("Press Enter to hide up to three words, or type 'quit' to exit: ");
            string response = Console.ReadLine();

            if (response == null || response.Trim().Equals("quit", StringComparison.OrdinalIgnoreCase))
            {
                break;
            }

            scripture.HideRandomWords(3);
        }
    }
}