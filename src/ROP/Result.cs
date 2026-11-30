namespace EdCourtenay.ROP;

/// <summary>A value that is either a success of type <typeparamref name="TSuccess"/> or a failure of type <typeparamref name="TFailure"/>.</summary>
/// <typeparam name="TSuccess">The success type.</typeparam>
/// <typeparam name="TFailure">The failure type.</typeparam>
/// <remarks>A result must be created from one of its cases. A default-initialised value, a null reference, or a null
/// value of a nullable value type matches neither case; <see cref="IsValid"/> reports <see langword="false"/> for such
/// a value and every operation throws <see cref="System.ArgumentOutOfRangeException"/>.</remarks>
public union Result<TSuccess, TFailure>(TSuccess, TFailure)
{
    /// <summary>Whether the result was created from one of its two cases.</summary>
    public bool IsValid => Value is not null;

    /// <summary>Returns the success value, the failure value, or a marker for an uninitialised result.</summary>
    public override string ToString() => Value switch
    {
        TSuccess success => $"Success: {success}",
        TFailure failure => $"Failure: {failure}",
        _ => "(uninitialised)"
    };
}