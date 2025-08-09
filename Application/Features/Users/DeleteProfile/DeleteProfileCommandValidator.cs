using FluentValidation;

namespace Application.Features.Users.DeleteProfile
{
    public class DeleteProfileCommandValidator : AbstractValidator<DeleteProfileCommand>
    {
        public DeleteProfileCommandValidator()
        {
            RuleFor(x => x.IdUser.ToString())
                .NotEmpty().WithMessage("Вы не указали пользователя!");
        }
    }
}
