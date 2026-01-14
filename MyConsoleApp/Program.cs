// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
Console.WriteLine($"The current time is {DateTime.Now}");
DateTime christmasDay = new DateTime(2026,12, 25);
DateTime currentDay = DateTime.Now;

TimeSpan countdown = christmasDay - currentDay;
Console.WriteLine($"The number of days until Christmas is {countdown.Days}");
