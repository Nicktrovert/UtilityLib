using UtilityLib.UAttributes;

namespace UtilityLib.UData.UFraction;

public readonly partial struct UFraction
{
    public UFraction Add(UFraction f)
    {
        long denom = UMath.UtilityMath.Lcm(Denominator, f.Denominator);

        return new UFraction(
            Numerator * (denom / Denominator) + f.Numerator * (denom / f.Denominator),
            denom
        );
    }

    public UFraction Subtract(UFraction f)
    {
        long denom = UMath.UtilityMath.Lcm(Denominator, f.Denominator);

        return new UFraction(
            Numerator * (denom / Denominator) - f.Numerator * (denom / f.Denominator),
            denom
        );
    }

    public UFraction Multiply(UFraction f)
    {
        return new UFraction(
            Numerator * f.Numerator,
            Denominator * f.Denominator
        );
    }

    public UFraction Divide(UFraction f)
    {
        return new UFraction(
            Numerator * f.Denominator,
            Denominator * f.Numerator
        );
    }

    [NotImplemented]
    public UFraction Abs()
    {
        // TODO: Implement
        throw new NotImplementedException();
    }

    [NotImplemented]
    public UFraction Reciprocal()
    {
        // TODO: Implement
        throw new NotImplementedException();
    }

    [NotImplemented]
    public UFraction Pow(int exponent)
    {
        // TODO: Implement
        throw new NotImplementedException();
    }

    [NotImplemented]
    public long Floor()
    {
        // TODO: Implement
        throw new NotImplementedException();
    }

    [NotImplemented]
    public long Ceiling()
    {
        // TODO: Implement
        throw new NotImplementedException();
    }

    [NotImplemented]
    public long Truncate()
    {
        // TODO: Implement
        throw new NotImplementedException();
    }

    [NotImplemented]
    public static UFraction Min(UFraction a, UFraction b)
    {
        // TODO: Implement
        throw new NotImplementedException();
    }

    [NotImplemented]
    public static UFraction Max(UFraction a, UFraction b)
    {
        // TODO: Implement
        throw new NotImplementedException();
    }

    [NotImplemented]
    public static UFraction Clamp(UFraction value, UFraction min, UFraction max)
    {
        // TODO: Implement
        throw new NotImplementedException();
    }

    [NotImplemented]
    public long Round(MidpointRounding mode = MidpointRounding.ToEven)
    {
        // TODO: Implement
        throw new NotImplementedException();
    }
}
