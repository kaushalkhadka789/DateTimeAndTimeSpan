using System;

public class Program
{
    public static void Main(string[] args)
    {
        // Create a DateTime birthdate
        DateTime birthDate = new DateTime(2003, 5, 10);

        // Creating a DateTime variable for the current date and time
        DateTime currentDate = DateTime.Now;

        // Calculatating the difference between current date and birthdate
        TimeSpan ageSpan = currentDate - birthDate;

        // Converting total days to years (approximation)
        int ageInYears = (int)(ageSpan.TotalDays / 365.25);

        // Add 10 days to birthdate
        DateTime newDate = birthDate.AddDays(10);

        //  Display 
        Console.WriteLine("=== DateTime and TimeSpan Example ===");
        Console.WriteLine($"Your Birthdate: {birthDate.ToShortDateString()}");
        Console.WriteLine($"Current Date: {currentDate.ToShortDateString()}");
        Console.WriteLine($"Your Age: {ageInYears} years");
        Console.WriteLine($"Birthdate + 10 days: {newDate.ToShortDateString()}");
    }
}
