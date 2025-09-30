namespace RecipeApp.Models
{
    /// <summary>
    /// Create new recipe
    /// </summary>
    /// <param name="id">Id of dish</param>
    /// <param name="name">Name for dish</param>
    /// <param name="ingredients">Ingredients for dish</param>
    /// <param name="steps">Steps making dish</param>
    public class Recipe(ulong id, string name, Dish dish, short ruokavalio, string[] ingredients, string[] steps)
    {
        public ulong Id { private set; get; } = id;
        public string Name { private set; get; } = name;
        public Dish Dish { private set; get; } = dish;
        public short Ruokavalio { private set; get; } = ruokavalio;
        public string[] Ingredients { private set; get; } = ingredients;
        public string[] Steps { private set; get; } = steps;

        public override string ToString()
        {
            string output = "";

            output += $"Resepti: {Name}\nRuokalaji: {Dish}\n\nAinesosat:\n";

            foreach (string ingredient in Ingredients)
            {
                output += $"- {ingredient}\n";
            }

            output += "\nValmistusohjeet:\n";

            for (int i = 0; i < Steps.Length; i++)
            {
                output += $"{i + 1}. {Steps[i]}\n";
            }

            return output;
        }
    }
}
