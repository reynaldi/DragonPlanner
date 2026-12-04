namespace DragonPlanner;

public static class Program
{
    public static void Main()
    {
        int swordsmen = ReadCount("Enter the number of swordsmen: ");
        int archers = ReadCount("Enter the number of archers: ");
        int mages = ReadCount("Enter the number of mages: ");
        int healers = ReadCount("Enter the number of healers: ");

        var dragons = DragonPlanner.Plan(swordsmen, archers, mages, healers);

        Console.WriteLine();
        if (dragons.Count == 0)
            Console.WriteLine("No warriors to transport.");
        else
            Console.WriteLine(DragonPlanner.Format(dragons));
    }

    // Keeps asking until the user types a whole number that is 0 or more.
    private static int ReadCount(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (input == null)                 // end of input (e.g. piped file ran out)
                throw new InvalidOperationException("No more input.");

            if (int.TryParse(input.Trim(), out int value) && value >= 0)
                return value;

            Console.WriteLine("Please enter a whole number of 0 or more.");
        }
    }
}