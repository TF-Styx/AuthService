using FluentValidation;

namespace Application.Features.Users.RecoveryAccess
{
    public sealed class RecoveryAccessCommandValidator : AbstractValidator<RecoveryAccessCommand>
    {
        public RecoveryAccessCommandValidator()
        {
            RuleFor(x => x.Login)
                .NotEmpty().WithMessage("Вы не указали логин!");

            RuleFor(x => x.NewPassword)
                .NotEmpty().WithMessage("Вы не указали новый пароль!");

            RuleFor(x => x.Mail)
                .NotEmpty().WithMessage("Вы не указали почту!");
        }
    }
}
