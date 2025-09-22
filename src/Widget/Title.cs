namespace Widget;

public class Title
{
    static string getTitlePadding(ref string title)
    {
        string output = "";

        for (int i = 0; i < title.Length; i++)
        {
            output += '-';
        }
        return output;
    }

    public static void Print(string title)
    {
        string padding = Title.getTitlePadding(ref title);

        Console.WriteLine($"----{padding}----");
        Console.WriteLine($"    {title}    ");
        Console.WriteLine($"----{padding}----\n");
    }
}
