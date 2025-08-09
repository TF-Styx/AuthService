using FluentValidation;

namespace Application.Features.Users.PasswordChange
{
    public sealed class PasswordChangeCommandValidator : AbstractValidator<PasswordChangeCommand>
    {
        public PasswordChangeCommandValidator()
        {
            RuleFor(x => x.IdUser.ToString())
                .NotEmpty().WithMessage("Вы не указали пользователя!");

            RuleFor(x => x.OldPassword)
                .NotEmpty().WithMessage("Вы не указали почту!");

            RuleFor(x => x.NewPassword)
                .NotEmpty().WithMessage("Вы не указали новый пароль!");
        }
    }
}
