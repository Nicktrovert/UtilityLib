namespace UtilityLib.UData.UFraction;

public readonly partial struct UFraction
{
    public static UFraction operator +(UFraction a, UFraction b)
    {
        return a.Add(b);
    }

    public static UFraction operator -(UFraction a, UFraction b)
    {
        return a.Subtract(b);
    }

    public static UFraction operator *(UFraction a, UFraction b)
    {
        return a.Multiply(b);
    }

    public static UFraction operator /(UFraction a, UFraction b)
    {
        return a.Divide(b);
    }

    public static UFraction operator -(UFraction value)
    {
        return new UFraction(value.Numerator * -1, value.Denominator);
    }

    public static UFraction operator +(UFraction value)
    {
        return new UFraction(value.Numerator, value.Denominator);
    }

    public static UFraction operator ++(UFraction value)
    {
        return new UFraction(value.Numerator + value.Denominator, value.Denominator);
    }

    public static UFraction operator --(UFraction value)
    {
        return new UFraction(value.Numerator - value.Denominator, value.Denominator);
    }
}
