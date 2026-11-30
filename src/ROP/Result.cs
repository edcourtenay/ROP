namespace EdCourtenay.ROP;

/// <summary>A value that is either a success of type <typeparamref name="TSuccess"/> or a failure of type <typeparamref name="TFailure"/>.</summary>
/// <typeparam name="TSuccess">The success type.</typeparam>
/// <typeparam name="TFailure">The failure type.</typeparam>
public union Result<TSuccess, TFailure>(TSuccess, TFailure);