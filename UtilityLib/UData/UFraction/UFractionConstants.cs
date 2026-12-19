namespace UtilityLib.UData.UFraction;

public readonly partial struct UFraction
{
    public static UFraction Zero
    {
        get => new(0, 1);
    }

    public static UFraction One
    {
        get => new(1, 1);
    }

    public static UFraction MinusOne
    {
        get => new(-1, 1);
    }


    public static UFraction Half
    {
        get => new(1, 2);
    }

    public static UFraction Quarter
    {
        get => new(1, 4);
    }

    public static UFraction Third
    {
        get => new(1, 3);
    }
}
