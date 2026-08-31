using CCValidator;
using SimpleSud.Application.Requests.Commands;

namespace SimpleSud.Application.Validation;

public sealed class AttackCommandValidator : AbstractValidator<AttackCommand>
{
    public AttackCommandValidator()
    {
        RuleFor(command => command.SessionId).NotEmpty();
        RuleFor(command => command.MonsterName).NotEmpty().MaximumLength(50);
    }
}