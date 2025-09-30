using RecipeApp.Models;
using RecipeApp.Repositories;

namespace RecipeApp.Tests.Repositories
{
    public class FileRepositoryTests : IDisposable
    {

        private readonly string _filepath;
        private readonly FileRepository _repository;

        public FileRepositoryTests()
        {
            _filepath = Path.Combine(Path.GetTempPath(), $"test_recipes_{Guid.NewGuid()}.json");
            _repository = new(_filepath);
        }

        public void Dispose()
        {
            if (File.Exists(_filepath))
            {
                File.Delete(_filepath);
            }
            GC.SuppressFinalize(this);
        }

        [Fact]
        public void AddRecipeId()
        {
            _repository.AddRecipe("Test", Dish.Alkuruoka, (short)Ruokavalio.Gluteeniton, [], []);

            Recipe recipe = Assert.Single(_repository.GetAllRecipes());

            Assert.Equal("Test", recipe.Name);
            Assert.Equal(1u, recipe.Id);
        }

        [Fact]
        public void DeleteRecipeById()
        {
            FillTestData();

            Assert.True(_repository.RemoveRecipeById(1));
            Assert.Null(_repository.GetAllRecipes().FirstOrDefault(static recipe => recipe.Id == 1));
        }

        [Fact]
        public void SaveRecipes()
        {
            FillTestData();

            _repository.SaveRecipes();

            FileRepository tempRepository = new(_filepath);
            tempRepository.LoadSavedRecipes();

            Recipe[] recipesA = [.. _repository.GetAllRecipes()];
            Recipe[] recipesB = [.. tempRepository.GetAllRecipes()];

            for (int i = 0; i < recipesA.Length; i++)
            {
                Recipe a = recipesA[i];
                Recipe b = recipesB[i];

                Assert.Equal(a.Id, b.Id);
                Assert.Equal(a.Name, b.Name);
                Assert.Equal(a.Dish, b.Dish);
                Assert.Equal(a.Ruokavalio, b.Ruokavalio);
                Assert.Equal(a.Ingredients, b.Ingredients);
                Assert.Equal(a.Steps, b.Steps);
            }
        }

        [Fact]
        public void RemoveAllRecipes()
        {
            FillTestData();

            _repository.RemoveAllRecipes();

            Assert.Empty(_repository.GetAllRecipes());
        }

        private void FillTestData()
        {
            _repository.AddRecipe(
                    "Suklaakakku",
                    Dish.Jälkiruoka,
                    0,
                    ["Suklaa", "Vehnäjauho", "Sokeri", "Muna", "Voi"],
                    [
                        "Sulata suklaa ja voi yhdessä.",
                        "Sekoita keskenään kuivat aineet.",
                        "Lisää muna seokseen",
                        "Kaada taikina vuokaan ja paista 180*C 25 minuutin ajan"
                    ]);
            _repository.AddRecipe("Test", Dish.Alkuruoka, (short)Ruokavalio.Gluteeniton, [], []);

        }

    }
}
