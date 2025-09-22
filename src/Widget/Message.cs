namespace Widget;

public class Message
{
    public static void Run(string title, string body)
    {
        Console.Clear();
        Title.Print(title);
        Console.WriteLine(body);
        Console.WriteLine("\nPaina mitä tahansa näppäintä jatkaaksesi...");
        Console.CursorVisible = false;
        Console.ReadKey();
        Console.CursorVisible = true;
    }
}

