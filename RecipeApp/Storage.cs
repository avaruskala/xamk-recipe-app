namespace RecipeApp
{
    public class Storage
    {
        public bool Introduction { get; set; } = true;
        public List<Models.Recipe> Recipes { get; set; } = [];
        public ulong NextId { get; set; } = 1;
    }
}
