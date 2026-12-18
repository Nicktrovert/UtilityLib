using System.Diagnostics.CodeAnalysis;
using UtilityLib.UAttributes;

namespace UtilityLib.UData.UResult;

public sealed partial class UResult<T, TError>
{
    [MemberNotNullWhen(true, nameof(_value))]
    public bool IsSuccess { get => _isSuccess; }

    [MemberNotNullWhen(true, nameof(_error))]
    public bool IsFailure { get => !_isSuccess; }

    public T Value
    {
        get
        {
            if (IsSuccess)
            {
                return _value;
            }
            else
            {
                throw new InvalidOperationException("The Method Failed. There is no valid value to retrieve.");
            }
        }
    }

    public TError Error
    {
        get
        {
            if (IsFailure)
            {
                return _error;
            }
            else
            {
                throw new InvalidOperationException("The Method succeeded. There is no error to retrieve.");
            }
        }
    }

    private readonly T? _value;
    private readonly TError? _error;
    private readonly bool _isSuccess;

    private UResult(T? _value, TError? _error, bool _isSuccess){
        this._value = _value;
        this._error = _error;
        this._isSuccess = _isSuccess;
    }

    public static UResult<T, TError> Ok(T value){
        return new UResult<T, TError>(value, default, true);
    }

    public static UResult<T, TError> Fail(TError error)
    {
        return new UResult<T, TError>(default, error, false);
    }

    public bool TryGetValue(out T value)
    {
        if (IsSuccess)
        {
            value = Value;
            return true;
        }

        value = default(T);
        return false;
    }

    public bool TryGetError(out TError error)
    {
        if (IsFailure)
        {
            error = Error;
            return true;
        }

        error = default(TError);
        return false;
    }

    public T Unwrap()
    {
        return Value;
    }

    public T UnwrapOr(T defaultValue)
    {
        try
        {
            return Unwrap();
        }
        catch
        {
            return defaultValue;
        }
    }

    public T UnwrapOrElse(Func<TError, T> fallback)
    {
        try
        {
            return Unwrap();
        }
        catch
        {
            return fallback.Invoke(Error);
        }
    }

    public UResult<TResult, TError> Map<TResult>(Func<T, TResult> mapper)
    {
        if (IsSuccess)
        {
            TResult result = mapper.Invoke(Value);
            return new UResult<TResult, TError>(result, default, true);
        }

        return new UResult<TResult, TError>(default, Error, false);
    }

    public UResult<T, TNewError> MapError<TNewError>(Func<TError, TNewError> mapper)
    {
        if (IsFailure)
        {
            TNewError newError = mapper.Invoke(Error);
            return new UResult<T, TNewError>(default, newError, false);
        }

        return new UResult<T, TNewError>(Value, default, true);
    }

    public UResult<TResult, TError> Bind<TResult>(Func<T, UResult<TResult, TError>> mapper)
    {
        if (IsSuccess)
        {
            UResult<TResult, TError> result = mapper.Invoke(Value);
            if (result.IsSuccess)
            {
                return new UResult<TResult, TError>(result.Value, default, true);
            }

            return new UResult<TResult, TError>(default, result.Error, false);
        }

        return new UResult<TResult, TError>(default, Error, false);
    }

    public TResult Match<TResult>(Func<T, TResult> onSuccess, Func<TError, TResult> onFailure)
    {
        TResult result;

        if (IsSuccess)
        {
            result = onSuccess.Invoke(Value);
            return result;
        }

        result = onFailure.Invoke(Error);
        return result;
    }

    public void Match(Action<T> onSuccess, Action<TError> onFailure)
    {
        if (IsSuccess)
        {
            onSuccess.Invoke(Value);
        }

        onFailure.Invoke(Error);
    }

    /// <summary>
    /// Allows performing side effects without transforming the result.
    /// Targets <typeparamref name="T" />.
    /// </summary>
    /// <param name="action">The action to perform on <typeparamref name="T" />.</param>
    /// <returns>The unchanged <see cref="UResult{T, TError}" /> that this was called from.</returns>
    [NotImplemented]
    public UResult<T, TError> Tap(Action<T> action)
    {
        // TODO: Implement Tap
        throw new NotImplementedException();
    }

    /// <summary>
    /// Allows performing side effects without transforming the result.
    /// Targets <typeparamref name="TError" />.
    /// </summary>
    /// <param name="action">The action to perform on <typeparamref name="TError" />.</param>
    /// <returns>The unchanged <see cref="UResult{T, TError}" /> that this was called from.</returns>
    [NotImplemented]
    public UResult<T, TError> TapError(Action<TError> action)
    {
        // TODO: Implement TapError
        throw new NotImplementedException();
    }

    /// <summary>
    /// Transforms a failed <see cref="UResult{T, TError}" /> into a successful <see cref="UResult{T, TError}" />.
    /// </summary>
    /// <param name="recovery">The supplied function to recover the failure with </param>
    /// <returns>A new <see cref="UResult{T, TError}" /> that is successful</returns>
    [NotImplemented]
    public UResult<T, TError> Recover(Func<TError, T> recovery)
    {
        // TODO: Implement Recover
        throw new NotImplementedException();
    }

    /// <summary>
    /// Allows recovery using another potentially unsuccessful operation.
    /// </summary>
    [NotImplemented]
    public UResult<T, TError> OrElse(Func<TError, UResult<T, TError>> fallback)
    {
        // TODO: Implement OrElse
        throw new NotImplementedException();
    }

    /// <summary>
    /// Validates the successful <see cref="Value" against a condition. If the condition fails, the <see cref="UResult{T, TError}" becomes a failure.
    /// </summary>
    [NotImplemented]
    public UResult<T, TError> Ensure(Func<T, bool> predicate, Func<T, TError> errorFactory)
    {
        // TODO: Implement Ensure
        throw new NotImplementedException();
    }
}
