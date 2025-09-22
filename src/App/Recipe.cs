namespace MyApp;

class Recipe
{
    public string Name { private set; get; }
    public Dish Dish { private set; get; }
    public Int16 Ruokavalio { private set; get; }
    public string[] Ingredients { private set; get; }
    public string[] Steps { private set; get; }

    public Recipe(string name, Dish dish, Int16 ruokavalio, string[] ingredients, string[] steps)
    {
        this.Name = name;
        this.Dish = dish;
        this.Ruokavalio = ruokavalio;
        this.Ingredients = ingredients;
        this.Steps = steps;
    }

    public override string ToString()
    {
        string output = "";

        output += $"Resepti: {this.Name}\nRuokalaji: {this.Dish}\n\nAinesosat:\n";

        foreach (string ingredient in this.Ingredients)
        {
            output += $"- {ingredient}\n";
        }

        output += "\nValmistusohjeet:\n";

        for (int i = 0; i < this.Steps.Length; i++)
        {
            output += $"{i + 1}. {this.Steps[i]}\n";
        }

        return output;
    }
}
