using RecipeApp;

RecipeApp.Repositories.FileRepository fileRepository = new("recipes.json");
App app = new(fileRepository);
app.Run();
