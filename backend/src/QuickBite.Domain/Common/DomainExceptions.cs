namespace QuickBite.Domain.Common;

/// <summary>
/// A request was understood but cannot be carried out. The message is shown to the caller,
/// so write it for them. Any other exception type is treated as a bug (500).
/// </summary>
public abstract class DomainException(string message) : Exception(message);

/// <summary>The thing asked for does not exist (404).</summary>
public sealed class NotFoundException(string message) : DomainException(message);

/// <summary>The request clashes with the current state, such as a duplicate email (409).</summary>
public sealed class ConflictException(string message) : DomainException(message);

/// <summary>A valid request that a business rule blocks, such as ordering from a closed restaurant (422).</summary>
public sealed class BusinessRuleException(string message) : DomainException(message);
