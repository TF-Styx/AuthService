using Application.Common;
using Domain.ValueObjects.User;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Users.Registration
{
    public sealed class RegisterCommandValidator : AbstractValidator<RegisterCommand>
    {
        private readonly IApplicationDbContext _context;

        public RegisterCommandValidator(IApplicationDbContext context)
        {
            _context = context;

            RuleFor(x => x.Login)
                .NotEmpty().WithMessage("Вы не указали логин!")
                .MaximumLength(Login.MAX_LENGTH).WithMessage($"Максимальная допустимая длина логина {Login.MAX_LENGTH}!")
                .MinimumLength(Login.MIN_LENGTH).WithMessage($"Минимальная допустимая длина логина {Login.MIN_LENGTH}!")
                .MustAsync(BeUniqueLogin).WithMessage("Данный пользователь уже существует!");

            RuleFor(x => x.UserName)
                .NotEmpty().WithMessage("Вы не указали имя пользователя!")
                .MaximumLength(UserName.MAX_LENGTH).WithMessage($"Максимальная допустимая длина имени пользователя {UserName.MAX_LENGTH}!")
                .MinimumLength(UserName.MIN_LENGTH).WithMessage($"Минимальная допустимая длина имени пользователя {UserName.MIN_LENGTH}!");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Вы не указали пароль!")
                .MinimumLength(8).WithMessage("Пароль должен быть больше 8 символов!");

            RuleFor(x => x.Mail)
                .NotEmpty().WithMessage("Вы не указали почту!")
                .EmailAddress().WithMessage("Вы указали не валидные данные почтового адреса!");
        }

        private async Task<bool> BeUniqueLogin(string login, CancellationToken cancellationToken) 
            => !await _context.Users.AnyAsync(x => x.Login == login, cancellationToken);
    }
}
