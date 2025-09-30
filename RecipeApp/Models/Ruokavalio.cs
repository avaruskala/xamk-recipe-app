namespace RecipeApp.Models
{
    public enum Ruokavalio
    {
        Gluteeniton = 0b1,
        Maidoton = 0b10,
        Vegaaninen = 0b100,
    }

    public static class RuokavalioMethods
    {
        public static short AddRuokavalio(this short flag, Ruokavalio ruokavalio) => (short)(flag | (short)ruokavalio);

        public static bool ContainsRuokavalio(this short flag, Ruokavalio ruokavalio) => (flag & (short)ruokavalio) == (short)ruokavalio;

        public static short RemoveRuokavalio(this short flag, Ruokavalio ruokavalio) => (short)(flag ^ (short)ruokavalio);
    }
}
