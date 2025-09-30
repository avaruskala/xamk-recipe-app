namespace Widget
{
    public class Search : IInteractComponent, IDrawComponent
    {

        private readonly string _title;
        private string _input = "";
        private readonly Func<string, string[]> _search;

        /// <summary>
        /// Filter values with <paramref name="search"/>.
        /// </summary>
        /// <param name="title">Title</param>
        /// <param name="search">Function which is run earch time input changes. Returns values for user to select.</param>
        public Search(string title, Func<string, string[]> search)
        {
            _title = title;
            _search = search;
            Values = search(_input);
        }

        public string Input
        {
            private set
            {
                _input = value;
                Values = _search(_input);
            }

            get => _input;
        }

        public string[] Values
        {
            private set;
            get;

        } = [];

        public int SelectedIndex { private set; get; }

        /// <returns>
        /// User selected value as <see langword="string"/>.
        /// </returns>
        public static string? Run(string title, Func<string, string[]> search)
        {
            Search widget = new(title, search);
            bool exit = false;
            string? value = null;
            bool control;

            Console.CursorVisible = false;

            while (!exit)
            {
                widget.Draw();
                ConsoleKeyInfo keyInfo = Console.ReadKey();

                exit = keyInfo.Key == ConsoleKey.Escape;
                control = (keyInfo.Modifiers & ConsoleModifiers.Control) != 0;

                switch (keyInfo.Key)
                {
                    case ConsoleKey.Enter:
                    case ConsoleKey.L when control:
                        if (widget.Values.Length > 0 && widget.SelectedIndex <= widget.Values.Length)
                        {
                            value = widget.Values[widget.SelectedIndex];
                            goto SelectExit;
                        }
                        break;
                    case ConsoleKey.Escape:
                    case ConsoleKey.H when control:
                        goto SelectExit;
                    default:
                        widget.HandleKey(keyInfo);
                        break;
                }
            }

        SelectExit:
            Console.CursorVisible = true;
            Console.Clear();
            return value;
        }

        public virtual void HandleKey(ConsoleKeyInfo keyInfo)
        {
            bool control = (keyInfo.Modifiers & ConsoleModifiers.Control) != 0;

            switch (keyInfo.Key)
            {
                case ConsoleKey.J when control:
                case ConsoleKey.DownArrow:
                    if (Values.Length > 0)
                    {
                        SelectedIndex = (SelectedIndex + 1) % Values.Length;
                    }
                    break;
                case ConsoleKey.K when control:
                case ConsoleKey.UpArrow:
                    if (SelectedIndex > 0)
                    {
                        SelectedIndex -= 1;
                    }
                    else
                    {
                        SelectedIndex = Values.Length - 1;
                    }
                    break;
                case ConsoleKey.Backspace:
                    Input = _input.Substring(0, Math.Max(_input.Length - 1, 0));
                    break;
                default:
                    Input += keyInfo.KeyChar;
                    break;
            }
        }

        public void Draw()
        {
            Console.Clear();
            Title.Print(_title);

            for (uint i = 0; i < Values.Length; i++)
            {
                if (SelectedIndex == i)
                {
                    Console.ForegroundColor = ConsoleColor.DarkBlue;
                }
                Console.WriteLine($"- {Values[i]}");
                if (SelectedIndex == i)
                {
                    Console.ResetColor();
                }
            }

            Console.Write($"\n\n: {Input}");
        }
    }
}
