using RecipeApp.Models;

namespace RecipeApp
{
    /// <summary>
    /// RecipeApp TUI.
    /// </summary>
    public class App
    {
        private readonly Repositories.IRecipeRepository _repository;
        private bool _exit;

        private static readonly string[] s_menuValues = [
          "Näytä kaikki reseptit",
          "Lisää uusi resepti",
          "Hae reseptejä ainesosien perustella",
          "Hae reseptejä ruokalajin perustella",
          "Hae reseptejä ruokavalion perustella",
          "Ohje",
          "Lopeta ohjelma",
        ];

        /// <summary>
        /// TUI for managing recipes with <paramref name="repository"/> as backend for storing.
        /// </summary>
        /// <param name="repository">
        /// Backend for storing recipes.
        /// </param>
        public App(Repositories.IRecipeRepository repository)
        {
            _repository = repository;
            _repository.LoadSavedRecipes();
        }

        /// <summary>
        /// Show TUI.
        /// </summary>
        public void Run()
        {
            Console.CancelKeyPress += new ConsoleCancelEventHandler(exitHandler);

            bool runIntroduction = _repository.ShouldIntroduction();

            if (runIntroduction)
            {
                ShowIntroduction();
            }

            Widget.SelectMenu mainMenu = new(s_menuValues, "Resepti-ohjelma - Päävalikko");

            while (!_exit)
            {
                int? menuSelection = mainMenu.Run();

                if (menuSelection is null or 6)
                {
                    Console.WriteLine("Bye bye.");
                    _repository.SaveRecipes();
                    break;
                }
                else
                {
                    switch (menuSelection)
                    {
                        case 0:
                            RecipeSelectAndDisplay(static recipe => true);
                            break;
                        case 1:

                            if (!ShowAddRecipe())
                            {
                                break;
                            }

                            break;
                        case 2:
                            ShowSearchRecipesByIngredients();
                            break;
                        case 3:
                            ShowSearchRecipesByDish();
                            break;
                        case 4:
                            ShowSearchRecipesByRuokavalio();
                            break;
                        case 5:
                            ShowIntroduction();
                            break;
                        default:
                            throw new InvalidOperationException($"TODO menu: {s_menuValues[(int)menuSelection]}");
                    }
                }
            }
        }


        protected void exitHandler(object? sender, ConsoleCancelEventArgs args)
        {
            Console.CursorVisible = true;
            _exit = true;
            _repository.SaveRecipes();
        }

        /// <summary>
        /// Prompt user to select Ruokavalio.
        /// </summary>
        /// <returns>
        /// User selected <see cref="Ruokavalio"/>s represented as bits in <see langword="short"/>.
        /// </returns>
        private static short? SelectRuokavaliot(string title)
        {
            short ruokavalio = 0;

            int[]? input = new Widget.MultiSelect(
              [
                "Gluteeniton",
                "Maidoton",
                "Vegaaninen",
              ],
              title
            ).Run();

            if (input == null)
            {
                return null;
            }

            foreach (int item in input)
            {
                switch (item)
                {
                    case 0:
                        ruokavalio = ruokavalio.AddRuokavalio(Ruokavalio.Gluteeniton);
                        break;
                    case 1:
                        ruokavalio = ruokavalio.AddRuokavalio(Ruokavalio.Maidoton);
                        break;
                    case 2:
                        ruokavalio = ruokavalio.AddRuokavalio(Ruokavalio.Vegaaninen);
                        break;
                    default:
                        break;
                }
            }

            return ruokavalio;
        }

        /// <summary>
        /// Displays <see cref="Recipe"/> to user.
        /// </summary>
        private static void DisplayRecipe(ref Recipe recipe) => Widget.Message.Run($"Resepti: {recipe.Name}", recipe.ToString());

        /// <summary>
        /// Select <see cref="Recipe"/> that matches <paramref name="filter"/> and display it to user.
        /// </summary>
        private void RecipeSelectAndDisplay(Func<Recipe, bool> filter)
        {
            List<Recipe> filteredRecipes = [.. _repository.FilterRecipes(filter)];
            string[] names = [.. filteredRecipes.Select(static r => r.Name)];
            int? select;
            Widget.SelectMenu chooseMenu = new(names, "Valitse resepti");

            do
            {
                select = chooseMenu.Run();
                if (select != null && filteredRecipes.Count > select)
                {
                    Recipe recipe = filteredRecipes[(int)select];
                    DisplayRecipe(ref recipe);
                }
            } while (select != null);
        }

        /// <summary>
        /// Prompt user to select <see cref="Dish"/>.
        /// </summary>
        /// <returns>
        /// <see cref="Dish"/> selected by user.
        /// </returns>
        private static Dish? SelectDish(string title) => (Dish?)new Widget.SelectMenu(
              [
                "Pääruoka",
                "Jälkiruoka",
                "Alkuruoka",
                "Välipala",
                "Juoma",
              ],
              title
            ).Run();

        /// <summary>
        /// Show prompts for creating a <see cref="Recipe"/> to user and add it.
        /// </summary>
        private bool ShowAddRecipe()
        {
            string? name = Widget.Input.Run(
                "[1/5] Lisää uusi resepti",
                "Syötä reseptin nimi"
            );

            if (string.IsNullOrEmpty(name))
            {
                return false;
            }

            Dish? dish = SelectDish("[2/5] Valitse ruokalaji");
            if (dish == null)
            {
                return false;
            }

            string[] ingredients = new Widget.ListInput("[3/5] Syötä reseptin ainesosat", "").Run();
            short? ruokalaji = SelectRuokavaliot("[4/5 Ruokavaliot]");
            if (ruokalaji == null)
            {
                return false;
            }

            string[] steps = new Widget.ListInput(
              "[5/5] Syötä valmistusohjeet askelettain",
              ""
            ).Run(true);

            Widget.Notify.Run("Resepti lisätty onnistuneesti!", "", 2);

            _repository.AddRecipe(name, (Dish)dish, (short)ruokalaji, ingredients, steps);
            return true;
        }


        /// <summary>
        /// Search <see cref="Recipe"/>s based on <see cref="Recipe.Ingredients"/>s and display it to user.
        /// </summary>
        private void ShowSearchRecipesByIngredients()
        {
            string? select;

            do
            {
                select = new Widget.Search(
                  "Hae reseptejä ainesosien perustella",
                  input =>
                  {
                      string[] ingredients = [.. input.Split(
                          [", "],
                          StringSplitOptions.None).Where(i => !string.IsNullOrEmpty(i))];

                      return [.. _repository.GetAllRecipes().Where(r => !ingredients.Except(r.Ingredients).Any()).Select(r => r.Name)];
                  }).Run();

                Recipe? recipe = _repository.GetAllRecipes().First(r => r.Name == select);
                if (recipe != null)
                {
                    DisplayRecipe(ref recipe);
                }

            } while (select != null);
        }

        /// <summary>
        /// Search <see cref="Recipe"/>s based on <see cref="Dish"/>s and display it to user.
        /// </summary>
        private void ShowSearchRecipesByDish()
        {
            Dish? select;

            do
            {
                select = SelectDish("Hae reseptejä ruokalajin perustella");
                if (select != null)
                {
                    RecipeSelectAndDisplay(r => r.Dish == select);
                }
            } while (select != null);
        }


        /// <summary>
        /// Search <see cref="Recipe"/>s based on <see cref="Ruokavalio"/>s and display it to user.
        /// </summary>
        private void ShowSearchRecipesByRuokavalio()
        {
            short? select;

            do
            {
                select = SelectRuokavaliot("Hae reseptejä ruokavalion perustella");

                if (select != null)
                {
                    RecipeSelectAndDisplay(r => (r.Ruokavalio & select) == select);
                }
            } while (select != null);
        }

        /// <summary>
        /// Show user a guide on how to use the TUI.
        /// </summary>
        private static void ShowIntroduction()
        {
            Widget.Message.Run("Ohje", """
              Tervetuloa kättämään resepti ohjelmaa.

              Tämä on ohje kuinka tätä ohjelmaa käytetään.
              """);

            Widget.Message.Run("Valikko osio", """
              Valikkoa liikutaan alaspäin (j, ↡) näppäimillä ja ylöspäin (k, ↟) näppäimillä.
              Valinta tapahtuu (Enter, l) näppäimillä ja poistuminen (Escm h) näppäimillä.
              """);


            int? selectedInt = new Widget.SelectMenu(["Arvo1", "Arvo2", "Arvo3"], "Valikko kokeilu").Run();
            Widget.Notify.Run(
                "Valittu arvo",
                $"{selectedInt + 1}",
                1);

            Widget.Message.Run("Monivalinta osio", """
              Valikkoa liikutaan alaspäin (j, ↡) näppäimillä ja ylöspäin (k, ↟) näppäimillä.
              Listalta valitaan välilyönti-näppäimellä ja lopullinen valinta tapahtuu (Enter, l) näppäimillä.
              """);

            int[]? selectedInts = new Widget.MultiSelect(["Arvo1", "Arvo2", "Arvo3"], "Monivalinta kokeilu").Run();
            Widget.Notify.Run(
                "Valittujen arvojen määrä",
                $"{(selectedInts != null ? $"{selectedInts.Length}" : "ei mitään")}",
                1);

            Widget.Message.Run("Haku osio", """
              Valikkoa liikutaan alaspäin ↡ näppäimellä ja ylöspäin ↟ näppäimellä.
              Kirjoittamalla haku suodattaa arvoja ja Enter näppäimellä valitaan arvo.
              """);

            List<string> searchValues = new(["Testi1", "Arvo2", "Sana"]);
            string? selectedString = new Widget.Search("Monivalinta kokeilu", i => [.. searchValues.FindAll(v => v.StartsWith(
                i,
                StringComparison.OrdinalIgnoreCase))]).Run();
            Widget.Notify.Run(
                "Valittu arvo",
                $"{selectedString}",
                1);
        }
    }
}

