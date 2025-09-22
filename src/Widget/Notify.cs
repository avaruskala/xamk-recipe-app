namespace Widget;

public class Notify
{
    public static void Run(string title, string body, int secondsTime)
    {
        Title.Print(title);
        Console.WriteLine(body);
        Thread.Sleep(secondsTime * 1000);
    }
}
