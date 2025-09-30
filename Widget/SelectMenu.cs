namespace Widget
{
    /// <summary>
    /// List <paramref name="values"/> for user to select with a <paramref name="title"/>.
    /// </summary>
    /// <param name="values">Values to select from.</param>
    public class SelectMenu(string[] values, string title) : ListMenu(values, title)
    {
        public static int? Run(string[] values, string title)
        {
            SelectMenu list = new(values, title);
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
}
