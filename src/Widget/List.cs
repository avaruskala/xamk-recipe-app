namespace Widget;

public class List : IInteractComponent, IDrawComponent
{

    internal string[] values;
    string title;

    public List(string[] values, string title)
    {
        this.values = values;
        this.title = title;
    }

    public int SelectedIndex
    {
        private set;
        get;

    } = 0;

    public int Length()
    {
        return this.values.Length;
    }

    public virtual void PrintLine(uint index)
    {
        Console.WriteLine($"- {this.values[index]}");
    }

    public void Draw()
    {
        Console.Clear();
        Title.Print(this.title);

        for (uint i = 0; i < this.Length(); i++)
        {
            if (this.SelectedIndex == i)
            {
                Console.ForegroundColor = ConsoleColor.DarkBlue;
            }
            this.PrintLine(i);
            if (this.SelectedIndex == i)
            {
                Console.ResetColor();
            }
        }
    }

    public virtual void HandleKey(ConsoleKeyInfo keyInfo)
    {

        switch (keyInfo.Key)
        {
            case System.ConsoleKey.J:
            case System.ConsoleKey.DownArrow:
                this.SelectedIndex = (this.SelectedIndex + 1) % this.Length();
                break;
            case System.ConsoleKey.K:
            case System.ConsoleKey.UpArrow:
                if (this.SelectedIndex > 0)
                {
                    this.SelectedIndex -= 1;
                }
                else
                {
                    this.SelectedIndex = this.Length() - 1;
                }
                break;
        }
    }

}
