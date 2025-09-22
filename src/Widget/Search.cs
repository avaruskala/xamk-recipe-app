namespace Widget;

public class Search : IInteractComponent, IDrawComponent
{

    string title;
    string _input = "";

    Func<string, string[]> search;

    public Search(string title, Func<string, string[]> search)
    {
        this.title = title;
        this.search = search;
        this.Values = search(this._input);
    }

    public string Input
    {
        private set
        {
            this._input = value;
            this.Values = search(this._input);
        }
        get
        {
            return this._input;
        }
    }

    public string[] Values
    {
        private set;
        get;

    } = [];

    public int SelectedIndex
    {
        private set;
        get;

    } = 0;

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
            case System.ConsoleKey.J when control:
            case System.ConsoleKey.DownArrow:
                if (this.Values.Length > 0)
                {
                    this.SelectedIndex = (this.SelectedIndex + 1) % this.Values.Length;
                }
                break;
            case System.ConsoleKey.K when control:
            case System.ConsoleKey.UpArrow:
                if (this.SelectedIndex > 0)
                {
                    this.SelectedIndex -= 1;
                }
                else
                {
                    this.SelectedIndex = this.Values.Length - 1;
                }
                break;
            case System.ConsoleKey.Backspace:
                this.Input = this._input.Substring(0, Math.Max(this._input.Length - 1, 0));
                break;
            default:
                this.Input += keyInfo.KeyChar;
                break;
        }
    }

    public void Draw()
    {
        Console.Clear();
        Title.Print(this.title);

        for (uint i = 0; i < this.Values.Length; i++)
        {
            if (this.SelectedIndex == i)
            {
                Console.ForegroundColor = ConsoleColor.DarkBlue;
            }
            Console.WriteLine($"- {Values[i]}");
            if (this.SelectedIndex == i)
            {
                Console.ResetColor();
            }
        }

        Console.Write($"\n\n: {this.Input}");
    }

}
