Console.Clear();
Console.Write("Enter a number (1-12): ");
var month = Convert.ToInt32(Console.ReadLine());
switch (month)
{
    case 1:
    case 2:
    case 3:
        Console.ForegroundColor=ConsoleColor.Green;
        Console.WriteLine("Spring");
        break;
    case 4:
    case 5:
    case 6:
        Console.ForegroundColor=ConsoleColor.Yellow;
        Console.WriteLine("Summer");
        break;
    case 7:
    case 8:
    case 9:
        Console.ForegroundColor=ConsoleColor.Red;
        Console.WriteLine("Fall");
        break;
    case 10:
    case 11:
    case 12:
        Console.ForegroundColor=ConsoleColor.Blue;
        Console.WriteLine("Witer");
        break;
    default:
        Console.WriteLine("Wrong number!");
        break;
}
Console.ForegroundColor=ConsoleColor.White;