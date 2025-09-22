namespace Widget;

public class Select : List
{
    public Select(string[] values, string title) : base(values, title) { }

    public static int? Run(string[] values, string title)
    {
        Select list = new(values, title);
        bool exit = false;
        int? value = null;

        Console.CursorVisible = false;

        while (!exit)
        {
            list.Draw();

            ConsoleKeyInfo keyInfo = Console.ReadKey();

            exit = keyInfo.Key == ConsoleKey.Escape;


            switch (keyInfo.Key)
            {
                case ConsoleKey.Enter:
                case ConsoleKey.L:
                    value = list.SelectedIndex;
                    goto SelectExit;
                case ConsoleKey.Escape:
                case ConsoleKey.H:
                    goto SelectExit;
                default:
                    list.HandleKey(keyInfo);
                    break;
            }
        }

    SelectExit:
        Console.CursorVisible = true;
        Console.Clear();
        return value;
    }
}
