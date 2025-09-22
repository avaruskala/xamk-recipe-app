namespace MyApp
{
    public class App
    {
        static Storage storage = new();

        static string[] menuValues = [
          "Näytä kaikki reseptit",
          "Lisää uusi resepti",
          "Hae reseptejä ainesosien perustella",
          "Hae reseptejä ruokalajin perustella",
          "Hae reseptejä ruokavalion perustella",
          "Ohje",
          "Lopeta ohjelma",
        ];

        static bool Exit = false;

        public static void Run()
        {
            Console.CancelKeyPress += new ConsoleCancelEventHandler(exitHandler);

            storage.Load();

            if (storage.Introduction)
            {
                Introduction();
                storage.Introduction = false;
            }

            while (!Exit)
            {
                int? menuSelection = Widget.Select.Run(
                  menuValues,
                  "Resepti-ohjelma - Päävalikko"
                );

                if (menuSelection == null || menuSelection == 6)
                {
                    Console.WriteLine("Bye bye.");
                    storage.Save();
                    break;
                }
                else
                {
                    switch (menuSelection)
                    {
                        case 0:
                            RecipeSelectDisplay(storage.Recipes, f => f);
                            break;
                        case 1:

                            string? name = Widget.Input.Run(
                                "[1/5] Lisää uusi resepti",
                                "Syötä reseptin nimi"
                            );

                            if (string.IsNullOrEmpty(name))
                            {
                                break;
                            }

                            Dish? dish = SelectDish("[2/5] Valitse ruokalaji");
                            if (dish == null)
                            {
                                break;
                            }

                            string[] ingredients = Widget.ListInput.Run("[3/5] Syötä reseptin ainesosat", "");
                            Int16? ruokalaji = SelectRuokavalio("[4/5 Ruokavaliot]");
                            if (ruokalaji == null)
                            {
                                break;
                            }

                            string[] steps = Widget.ListInput.Run(
                              "[5/5] Syötä valmistusohjeet askelettain",
                              "",
                              true
                            );

                            Widget.Notify.Run("Resepti lisätty onnistuneesti!", "", 2);

                            storage.Recipes.Add(new Recipe(name, (Dish)dish, (Int16)ruokalaji, ingredients, steps));

                            break;
                        case 2:
                            {
                                string? select;

                                do
                                {
                                    select = Widget.Search.Run(
                                      "Hae reseptejä ainesosien perustella",
                                      input =>
                                      {
                                          string[] ingredients = input.Split(
                                              new string[] { ", " },
                                              StringSplitOptions.None
                                              ).Where(i => !string.IsNullOrEmpty(i)).ToArray();

                                          return storage.Recipes.FindAll(r => !ingredients.Except(r.Ingredients).Any())
                                                                          .Select(r => r.Name)
                                                                          .ToArray();
                                      });

                                    Recipe? recipe = storage.Recipes.Find(r => r.Name == select);
                                    if (recipe != null)
                                    {
                                        DisplayRecipe(ref recipe);
                                    }

                                } while (select != null);
                            }
                            break;
                        case 3:
                            {
                                Dish? select;

                                do
                                {
                                    select = SelectDish("Hae reseptejä ruokalajin perustella");
                                    if (select != null)
                                    {
                                        RecipeSelectDisplay(
                                            storage.Recipes,
                                            recipes => recipes.FindAll(r => r.Dish == select));
                                    }
                                } while (select != null);
                            }
                            break;
                        case 4:
                            {
                                Int16? select;

                                do
                                {
                                    select = SelectRuokavalio("Hae reseptejä ruokavalion perustella");

                                    if (select != null)
                                    {
                                        RecipeSelectDisplay(
                                            storage.Recipes,
                                            recipes => recipes.FindAll(r => (r.Ruokavalio & select) == select));
                                    }
                                } while (select != null);
                            }
                            break;
                        case 5:
                            Introduction();
                            break;
                        default:
                            Widget.Message.Run($"TODO: {menuValues[(int)menuSelection]}", "");
                            continue;
                    }
                }
            }
        }

        protected static void exitHandler(object? sender, ConsoleCancelEventArgs args)
        {
            Console.CursorVisible = true;
            Exit = true;
            storage.Save();
        }

        static Int16? SelectRuokavalio(string title)
        {
            Int16 ruokavalio = 0;

            int[]? input = Widget.MultiSelect.Run(
              [
                "Gluteeniton",
                "Maidoton",
                "Vegaaninen",
              ],
              title
            );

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
                }
            }

            return ruokavalio;
        }

        static void DisplayRecipe(ref Recipe recipe)
        {
            Widget.Message.Run($"Resepti: {recipe.Name}", recipe.ToString());
        }

        static void RecipeSelectDisplay(List<Recipe> recipes, Func<List<Recipe>, List<Recipe>> filter)
        {
            List<Recipe> filteredRecipes = filter(recipes);
            string[] names = filteredRecipes.Select(r => r.Name).ToArray();
            int? select;

            do
            {
                select = Widget.Select.Run(names, "Valitse resepti");
                if (select != null && filteredRecipes.Count > select)
                {
                    Recipe recipe = filteredRecipes[(int)select];
                    DisplayRecipe(ref recipe);
                }
            } while (select != null);
        }

        static Dish? SelectDish(string title)
        {
            return (Dish?)Widget.Select.Run(
              [
                "Pääruoka",
                "Jälkiruoka",
                "Alkuruoka",
                "Välipala",
                "Juoma",
              ],
              title
            );
        }

        static void Introduction()
        {
            Widget.Message.Run("Ohje", """
              Tervetuloa kättämään resepti ohjelmaa.
              
              Tämä on ohje kuinka tätä ohjelmaa käytetään.
              """);

            Widget.Message.Run("Valikko osio", """
              Valikkoa liikutaan alaspäin (j, ↡) näppäimillä ja ylöspäin (k, ↟) näppäimillä.
              Valinta tapahtuu (Enter, l) näppäimillä ja poistuminen (Escm h) näppäimillä.
              """);

            int? selectedInt = Widget.Select.Run(["Arvo1", "Arvo2", "Arvo3"], "Valikko kokeilu");
            Widget.Notify.Run(
                "Valittu arvo",
                $"{selectedInt + 1}",
                1);

            Widget.Message.Run("Monivalinta osio", """
              Valikkoa liikutaan alaspäin (j, ↡) näppäimillä ja ylöspäin (k, ↟) näppäimillä.
              Listalta valitaan välilyönti-näppäimellä ja lopullinen valinta tapahtuu (Enter, l) näppäimillä.
              """);

            int[]? selectedInts = Widget.MultiSelect.Run(["Arvo1", "Arvo2", "Arvo3"], "Monivalinta kokeilu");
            Widget.Notify.Run(
                "Valittujen arvojen määrä",
                $"{(selectedInts != null ? selectedInts.Length.ToString() : "ei mitään")}",
                1);

            Widget.Message.Run("Haku osio", """
              Valikkoa liikutaan alaspäin ↡ näppäimellä ja ylöspäin ↟ näppäimellä.
              Kirjoittamalla haku suodattaa arvoja ja Enter näppäimellä valitaan arvo.
              """);

            List<string> searchValues = new(["Testi1", "Arvo2", "Sana"]);
            string? selectedString = Widget.Search.Run("Monivalinta kokeilu", i => searchValues.FindAll(v => v.StartsWith(i)).ToArray());
            Widget.Notify.Run(
                "Valittu arvo",
                $"{selectedString}",
                1);
        }
    }
}
