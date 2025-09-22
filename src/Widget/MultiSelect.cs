namespace Widget;

public class MultiSelect : List
{
    HashSet<int> selected = new();

    public MultiSelect(string[] values, string title) : base(values, title) { }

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
        return list.selected.ToArray();
    }

    public override void PrintLine(uint index)
    {
        string selectionText = this.selected.Contains((int)index) ? "[x]" : "[ ]";

        Console.WriteLine($"{selectionText} {base.values[index]}");
    }

    public void Toggle(int index)
    {
        if (this.selected.Contains(index))
        {
            selected.Remove(index);
        }
        else
        {
            selected.Add(index);
        }
    }

    public override void HandleKey(ConsoleKeyInfo keyInfo)
    {
        if (keyInfo.Key == ConsoleKey.Spacebar)
        {
            this.Toggle(this.SelectedIndex);
        }
        else
        {
            base.HandleKey(keyInfo);
        }
    }
}
