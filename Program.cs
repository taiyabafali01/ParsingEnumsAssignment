using System;

// Enum for the days of the week
public enum DaysOfWeek
{
    Monday,
    Tuesday,
    Wednesday,
    Thursday,
    Friday,
    Saturday,
    Sunday
}

class Program
{
    static void Main()
    {
        try
        {
            // Ask the user to enter the current day of the week
            Console.WriteLine("Enter the current day of the week:");

            // Read the user's input
            string userInput = Console.ReadLine();

            // Convert the user's input into the enum data type
            DaysOfWeek currentDay = (DaysOfWeek)Enum.Parse(typeof(DaysOfWeek), userInput, true);

            // Display the successfully parsed day
            Console.WriteLine("You entered: " + currentDay);
        }
        catch
        {
            // Display this message if the user enters an invalid day
            Console.WriteLine("Please enter an actual day of the week.");
        }

        // Keep the console window open
        Console.ReadKey();
    }
}