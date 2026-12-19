namespace UtilityLib.UData.UFraction;

public readonly partial struct UFraction
{
    public UFraction(long numerator)
    {
        new UFraction(numerator, 1);
    }

    public UFraction(long numerator, long denominator)
    {
        if (denominator == 0)
            throw new ArithmeticException("Division by zero");

        long gcd = UMath.UtilityMath.Gcd(numerator, denominator);

        numerator /= gcd;
        denominator /= gcd;

        if (denominator < 0)
        {
            numerator = -numerator;
            denominator = -denominator;
        }

        this._numerator = numerator;
        this._denominator = denominator;
    }

    private readonly long _numerator;
    private readonly long _denominator;

    public long Numerator
    {
        get
        {
            return _numerator;
        }
    }

    public long Denominator
    {
        get
        {
            if (_denominator == 0)
            {
                return 1;
            }

            return _denominator;
        }
    }

    public bool IsZero
    {
        get
        {
            if (Numerator == 0 && Denominator == 1)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }

    public bool IsInteger
    {
        get
        {
            return Numerator % Denominator == 0;
        }
    }

    public bool IsPositive
    {
        get
        {
            if (Numerator >= 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }

    public bool IsNegative
    {
        get
        {
            if (Numerator < 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }

    public bool IsProper
    {
        get
        {
            if (Numerator > Denominator)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
    }

    public int Sign
    {
        get
        {
            if (Numerator < 0)
            {
                return -1;
            }
            else if (Numerator == 0)
            {
                return 0;
            }
            else
            {
                return 1;
            }
        }
    }
}
