namespace Widget
{
    public class Input
    {
        public static string? Run(string title, string prompt)
        {
            Console.Clear();
            Title.Print(title);

            Console.Write($"{prompt}: ");
            string? input = Console.ReadLine();
            Console.Clear();
            return input;
        }
    }
}
