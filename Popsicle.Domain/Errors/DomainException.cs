using System.Runtime.Serialization;
using PopsicleFactoryAPI.Domain.Constants;

namespace PopsicleFactoryAPI.Domain.Errors;

[Serializable]
public abstract class DomainException(string message) : Exception(message)
{
    public abstract string ErrorCode { get; }
}

public class EntityNotFoundException(string entity, Guid id) : DomainException($"{entity} with id '{id}' was not found.")
{
    public Guid Id { get; } = id;
    public string Entity { get; } = entity;
    public override string ErrorCode => DomainConstants.ErrorCodes.NotFound;
}

public class ValidationFailedException(IEnumerable<string> errors) : DomainException(DomainConstants.ErrorCodes.ValidationFailed)
{
    public IList<string> Errors { get; } = errors.ToList();
    public override string ErrorCode => DomainConstants.ErrorCodes.ValidationFailed;
}

public class DomainRuleViolationException : DomainException
{
    public DomainRuleViolationException(string message) : base(message) { }
    public override string ErrorCode => DomainConstants.ErrorCodes.DomainRuleViolation;
}