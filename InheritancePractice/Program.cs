namespace InheritancePractice
{
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Inheritance practice workspace");
        UserSession session1 = new UserSession();
        session1.FirstName = "John";
        session1.LastName = "Doe";
        Console.WriteLine($"User session full name: {session1.FullName}");
        
    }
}

}
