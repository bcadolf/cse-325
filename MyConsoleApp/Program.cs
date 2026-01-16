// See https://aka.ms/new-console-template for more information
using System.Security.Authentication.ExtendedProtection;

Console.WriteLine("Hello, World!");
Console.WriteLine($"The current time is {DateTime.Now}");

Console.WriteLine($"There are {DaysToChristmas()} until Christmas.");

// function to calculate days left till christmas
static int DaysToChristmas()
{
    // current date
    DateTime today = DateTime.Today;
    // set christmas date
    DateTime Christmas = new DateTime(today.Year, 12, 25);
    // check if it already passed this year
    if (Christmas < today)
    {
        Christmas = Christmas.AddYears(1);
    }
    // get number of days
    TimeSpan daysLeft = Christmas - today;
    // pass it back
    return (int)daysLeft.TotalDays;
}