namespace Redakas.Results;

/// <summary>
/// What kind of failure an <see cref="Error"/> is. In an HTTP API it decides the status, as each
/// member's summary says; map it with a <c>switch</c> that has no discard arm, so a member added in
/// a later version is a build error (CS8509) instead of a silent 500.
/// </summary>
public enum ErrorType
{
    /// <summary>400: input the domain refuses, past the request validator.</summary>
    Invalid,

    /// <summary>401: no signed-in caller where one is needed.</summary>
    Unauthorized,

    /// <summary>403: the caller may see the resource but not do this.</summary>
    Forbidden,

    /// <summary>404: no such resource, or the caller mustn't know it exists.</summary>
    NotFound,

    /// <summary>409: a business rule refuses the action.</summary>
    Conflict,

    /// <summary>412: a stale <c>If-Match</c>.</summary>
    PreconditionFailed,

    /// <summary>503: a dependency failed in a way the caller can retry. Generic detail.</summary>
    Unavailable,

    /// <summary>500: something the caller can't fix. Generic detail.</summary>
    Unexpected,
}
