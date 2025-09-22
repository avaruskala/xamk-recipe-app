namespace Widget;

public class ListInput : IDrawComponent
{
    string title;
    string prompt;
    bool numbered = false;
    HashSet<string> values = new();

    public ListInput(string title, string prompt)
    {
        this.title = title;
        this.prompt = prompt;
    }

    public void SetNumbered(bool numbered)
    {
        this.numbered = numbered;
    }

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
        return input.values.ToArray();
    }

    public bool Prompt()
    {
        string? input = Console.ReadLine();

        if (string.IsNullOrEmpty(input))
        {
            return false;
        }
        else
        {
            this.values.Add(input);
            return true;
        }
    }

    public void Draw()
    {
        Console.Clear();
        Title.Print(this.title);

        foreach ((int index, string item) in this.values.Index())
        {
            string prefix = this.numbered ? $"{index + 1}." : "-";
            Console.WriteLine($"{prefix} {item}");
        }

        Console.Write($"\n{this.prompt}: ");
    }
}
