using RecipeApp.Models;

namespace RecipeApp.Services
{
    public interface IRecipeService
    {
        /// <returns>
        /// All recipes.
        /// </returns>
        IEnumerable<Recipe> GetAllRecipes();
        /// <summary>
        /// Get <see cref="Recipe"/> by id.
        /// </summary>
        /// <returns>
        /// <see cref="Recipe"/> with it's <see cref="Recipe.Id"/> matching <paramref name="id"/>.
        /// </returns>
        Recipe? GetRecipeById(ulong id);
        /// <summary>
        /// Adds recipe.
        /// </summary>
        void AddRecipe(string name, Dish dish, short ruokavalio, string[] ingredients, string[] steps);
        /// <summary>
        /// Removes <see cref="Recipe"/> which <see cref="Recipe.Id"/> matches <paramref name="id"/>
        /// </summary>
        /// <returns>
        /// <see langword="true"/> if it was removed.
        /// </returns>
        bool RemoveRecipeById(ulong id);
        /// <summary>
        /// Removes all recipes.
        /// </summary>
        void RemoveAllRecipes();
        /// <summary>
        /// Get recipes filtered by <paramref name="filter"/>.
        /// </summary>
        /// <returns>
        /// <see cref="Recipe"/>s filtered <paramref name="filter"/>.
        /// </returns>
        IEnumerable<Recipe> FilterRecipes(Func<Recipe, bool> filter) =>
            (IEnumerable<Recipe>)GetAllRecipes()
            .Select(f => filter(f) ? f : null)
            .Where(r => r != null);
    }
}
