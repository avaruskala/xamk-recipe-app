namespace Widget
{
    public class ListInput(string title, string prompt) : IDrawComponent
    {
        private readonly string _title = title;
        private readonly string _prompt = prompt;
        private bool _numbered;
        private readonly HashSet<string> _values = [];

        /// <summary>
        /// Set if list is numbered or displayed with '-'.
        /// </summary>
        public void SetNumbered(bool numbered) => _numbered = numbered;

        public static string[] Run(string title, string prompt, bool numbered = false)
        {
            ListInput input = new(title, prompt);
            input.SetNumbered(numbered);
            bool exit = false;

            while (!exit)
            {
                input.Draw();
                exit = !input.Prompt();
            }

            Console.Clear();
            return [.. input._values];
        }

        /// <summary>
        /// Read item from user.
        /// </summary>
        /// <returns>
        /// <see langword="true"/> if input was read.
        /// </returns>
        private bool Prompt()
        {
            string? input = Console.ReadLine();

            if (string.IsNullOrEmpty(input))
            {
                return false;
            }
            else
            {
                _ = _values.Add(input);
                return true;
            }
        }

        public void Draw()
        {
            Console.Clear();
            Title.Print(_title);

            foreach ((int index, string item) in _values.Index())
            {
                string prefix = _numbered ? $"{index + 1}." : "-";
                Console.WriteLine($"{prefix} {item}");
            }

            Console.Write($"\n{_prompt}: ");
        }
    }
}
