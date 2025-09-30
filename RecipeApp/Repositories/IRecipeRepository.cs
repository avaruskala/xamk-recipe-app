
namespace RecipeApp.Repositories
{
    public interface IRecipeRepository : Services.IRecipeService
    {
        void SaveRecipes();
        void LoadSavedRecipes();
        bool ShouldIntroduction();
    }
}
