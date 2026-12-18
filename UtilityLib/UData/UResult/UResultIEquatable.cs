namespace UtilityLib.UData.UResult;

public sealed partial class UResult<T, TError> : IEquatable<UResult<T, TError>>
{
    public bool Equals(UResult<T, TError>? other)
    {
        if (other is null || IsSuccess != other.IsSuccess)
            return false;

        if (IsSuccess)
        {
            return EqualityComparer<T>.Default.Equals(_value, other._value);
        }

        return EqualityComparer<TError>.Default.Equals(_error, other._error);
    }

    public override bool Equals(object? obj)
    {
        return obj is UResult<T, TError> other && Equals(other);
    }

    public override int GetHashCode()
    {
        return IsSuccess ? HashCode.Combine(true, _value) : HashCode.Combine(false, _error);
    }

    public static bool operator ==(UResult<T, TError> result, UResult<T, TError> oResult)
    {
        return result.Equals(oResult);
    }

    public static bool operator !=(UResult<T, TError> result, UResult<T, TError> oResult)
    {
        return !result.Equals(oResult);
    }

    public static bool operator ==(UResult<T, TError> result, object? other)
    {
        return result.Equals(other);
    }

    public static bool operator !=(UResult<T, TError> result, object? other)
    {
        return !result.Equals(other);
    }
}
