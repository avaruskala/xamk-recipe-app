using RecipeApp.Models;
using RecipeApp.Services;
using Moq;

namespace RecipeApp.Tests.Services
{
    public class RecipeServiceTests
    {
        private readonly Mock<IRecipeService> _mockRepository;

        public RecipeServiceTests() => _mockRepository = new Mock<IRecipeService>();

        [Fact]
        public void Test()
        {
            _mockRepository.Object.AddRecipe("Test", Dish.Alkuruoka, (short)Ruokavalio.Gluteeniton, [], []);
            Assert.Empty(_mockRepository.Object.GetAllRecipes());
        }

    }
}
