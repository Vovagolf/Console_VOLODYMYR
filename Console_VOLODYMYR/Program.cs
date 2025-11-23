using System;
class Program
{
    static void Main()
    {
        string greeting = "Hello, World! Hey guys!";
        string name = "Бабiйчук Володимир Миколайович";
        int age = 36;
        string group = "KN-23";
        bool isStudent = true;

        string result = $"{greeting}\n" +
            $"Мене звати {name}.\n" +
            $"Менi {age} рокiв.\n" +
            $"Я навчаюсь в групi: {group}.\n" +
            $"Я був на парi: {isStudent}.";
        Console.ForegroundColor = ConsoleColor.DarkGreen;
        Console.WriteLine(result);
    }
}