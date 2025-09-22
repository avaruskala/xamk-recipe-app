namespace MyApp;

enum Ruokavalio
{
    Gluteeniton = 0b1,
    Maidoton = 0b10,
    Vegaaninen = 0b100,
}

static class RuokavalioMethods
{
    public static Int16 AddRuokavalio(this Int16 flag, Ruokavalio ruokavalio)
    {
        return (Int16)(flag | (Int16)ruokavalio);
    }

    public static bool ContainsRuokavalio(this Int16 flag, Ruokavalio ruokavalio)
    {
        return (flag & (Int16)ruokavalio) == (Int16)ruokavalio;
    }

    public static Int16 RemoveRuokavalio(this Int16 flag, Ruokavalio ruokavalio)
    {
        return (Int16)(flag ^ (Int16)ruokavalio);
    }
}

