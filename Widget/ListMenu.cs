namespace Widget
{
    /// <summary>
    /// List <paramref name="values"/> for user with a <paramref name="title"/>.
    /// </summary>
    /// <param name="values">Values to display.</param>
    public class ListMenu(string[] values, string title) : IInteractComponent, IDrawComponent
    {

        internal string[] _values = values;
        private readonly string _title = title;

        public int SelectedIndex { private set; get; }

        /// <returns>
        /// Number of items.
        /// </returns>
        public int Length() => _values.Length;

        internal virtual void PrintLine(uint index) => Console.WriteLine($"- {_values[index]}");

        public void Draw()
        {
            Console.Clear();
            Title.Print(_title);

            for (uint i = 0; i < Length(); i++)
            {
                if (SelectedIndex == i)
                {
                    Console.ForegroundColor = ConsoleColor.DarkBlue;
                }
                PrintLine(i);
                if (SelectedIndex == i)
                {
                    Console.ResetColor();
                }
            }
        }

        public virtual void HandleKey(ConsoleKeyInfo keyInfo)
        {
            switch (keyInfo.Key)
            {
                case ConsoleKey.J:
                case ConsoleKey.DownArrow:
                    SelectedIndex = (SelectedIndex + 1) % Length();
                    break;
                case ConsoleKey.K:
                case ConsoleKey.UpArrow:
                    if (SelectedIndex > 0)
                    {
                        SelectedIndex -= 1;
                    }
                    else
                    {
                        SelectedIndex = Length() - 1;
                    }
                    break;
            }
        }
    }
}
