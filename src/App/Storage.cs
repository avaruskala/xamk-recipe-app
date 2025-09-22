using System.Text.Json;

namespace MyApp
{
    class Storage
    {
        const string Filename = "recipes.json";

        public bool Introduction { get; set; } = true;
        public List<Recipe> Recipes { get; set; } = [];

        public Storage() { }

        static Storage? readJson(string filepath)
        {
            if (!File.Exists(Filename))
            {
                return null;
            }

            string json = File.ReadAllText(Filename);
            return JsonSerializer.Deserialize<Storage>(json);
        }

        public static Storage? LoadNew(string filepath)
        {
            return Storage.readJson(filepath);
        }

        public void Load()
        {
            Storage? parsedStorage = Storage.readJson(Filename);
            if (parsedStorage != null)
            {
                this.Introduction = parsedStorage.Introduction;
                this.Recipes = parsedStorage.Recipes;
            }
        }

        public void Save()
        {
            string json = JsonSerializer.Serialize(this);
            File.WriteAllText(Filename, json);
        }
    }
}
