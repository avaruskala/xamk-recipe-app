namespace Widget
{
    public class MultiSelect(string[] values, string title) : ListMenu(values, title)
    {
        private readonly HashSet<int> _selected = [];

        public static int[]? Run(string[] values, string title)
        {
            MultiSelect list = new(values, title);
            bool exit = false;

            Console.CursorVisible = false;

            while (!exit)
            {
                list.Draw();
                ConsoleKeyInfo keyInfo = Console.ReadKey();

                exit = keyInfo.Key == ConsoleKey.Enter;

                if (keyInfo.Key == ConsoleKey.Escape)
                {
                    return null;
                }
                else if (!exit)
                {
                    list.HandleKey(keyInfo);
                }
            }

            Console.CursorVisible = true;
            Console.Clear();
            return [.. list._selected];
        }

        internal override void PrintLine(uint index)
        {
            string selectionText = _selected.Contains((int)index) ? "[x]" : "[ ]";

            Console.WriteLine($"{selectionText} {_values[index]}");
        }

        /// <summary>
        /// Toggle value at <paramref name="index"/>.
        /// </summary>
        /// <param name="index">
        /// Index of item.
        /// </param>
        public void Toggle(int index)
        {
            if (!_selected.Remove(index))
            {
                _ = _selected.Add(index);
            }
        }

        public override void HandleKey(ConsoleKeyInfo keyInfo)
        {
            if (keyInfo.Key == ConsoleKey.Spacebar)
            {
                Toggle(SelectedIndex);
            }
            else
            {
                base.HandleKey(keyInfo);
            }
        }
    }
}
