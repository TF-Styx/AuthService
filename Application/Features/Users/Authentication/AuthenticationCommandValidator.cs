using FluentValidation;

namespace Application.Features.Users.Authentication
{
    public sealed class AuthenticationCommandValidator : AbstractValidator<AuthenticationCommand>
    {
        public AuthenticationCommandValidator()
        {
            RuleFor(x => x.Login)
                .NotEmpty().WithMessage("Вы не указали логин!");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Вы не указали пароль!");
        }
    }
}
