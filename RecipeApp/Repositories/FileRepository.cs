using System.Text.Json;
using RecipeApp.Models;

namespace RecipeApp.Repositories
{
    /// <summary>
    /// Manages recipes in filesystem in a specified file as <paramref name="filepath"/>.
    /// </summary>
    public class FileRepository(string filepath) : IRecipeRepository
    {
        private readonly string _filepath = filepath;
        private Storage _storage = new();

        /// <summary>
        /// Loads <see cref="Recipe"/>s from filepath.
        /// </summary>
        public void LoadSavedRecipes()
        {
            string json = File.ReadAllText(_filepath);
            Storage result = JsonSerializer.Deserialize<Storage>(json) ?? throw new InvalidDataException($"error parsing Storage from file: {_filepath}");
            _storage = result;
        }

        /// <summary>
        /// Saves <see cref="Recipe"/>s to filepath in JSON encoding.
        /// </summary>
        public void SaveRecipes()
        {
            string json = JsonSerializer.Serialize(_storage);
            File.WriteAllText(_filepath, json);
        }

        public bool RemoveRecipeById(ulong id)
        {
            foreach (Recipe recipe in _storage.Recipes)
            {
                if (recipe.Id == id)
                {
                    return _storage.Recipes.Remove(recipe);
                }
            }
            return false;
        }

        public void RemoveAllRecipes() => _storage.Recipes.Clear();

        public void AddRecipe(string name, Dish dish, short ruokavalio, string[] ingredients, string[] steps)
        {
            _storage.Recipes.Add(new Recipe(_storage.NextId, name, dish, ruokavalio, ingredients, steps));
            _storage.NextId += 1;
        }

        public Recipe? GetRecipeById(ulong id) => _storage.Recipes.Find(r => r.Id == id);

        /// <returns>
        /// <see langword="true"/> when user should be presented with a introduction to application.
        /// <see langword="true"/> is returned only once.
        /// </returns>
        public bool ShouldIntroduction()
        {
            if (_storage.Introduction)
            {
                _storage.Introduction = false;
                return true;
            }
            return _storage.Introduction;
        }

        public IEnumerable<Recipe> GetAllRecipes() => _storage.Recipes.AsEnumerable();
    }
}
