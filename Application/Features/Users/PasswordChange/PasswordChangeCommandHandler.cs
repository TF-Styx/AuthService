using Application.Common;
using Application.Guards;
using Application.Services.Abstraction;
using Domain.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Users.PasswordChange
{
    public sealed class PasswordChangeCommandHandler
        (
            IApplicationDbContext context,
            IPasswordHasher hasher,
            IValidationService validationService
        ) : IRequestHandler<PasswordChangeCommand, Result>
    {
        private readonly IApplicationDbContext _context = context;
        private readonly IPasswordHasher _hasher = hasher;
        private readonly IValidationService _validationService = validationService;

        public async Task<Result> Handle(PasswordChangeCommand request, CancellationToken cancellationToken)
        {
            if (GuardRequest.TryGetFailureResult(request, out Result requestResult))
                return requestResult;

            if (GuardValidation.TryGetFailureResult(await _validationService.ValidateAsync(request), out Result validationResult))
                return validationResult;

            try
            {
                var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == request.IdUser);

                // TODO : Когда будет jwt token выкидывать с сессии
                if (user is null)
                    return Result.Failure(new Error(ErrorCode.Validation, "Пользователь не найден!"));

                var hash = _hasher.HashPassword(request.NewPassword);

                user.ChangePassword(hash);
                user.ClearEvents();

                await _context.SaveChangesAsync();

                return Result.Success();
            }
            catch (Exception)
            {
                return Result.Failure(new Error(ErrorCode.ServerError, "При смене пароля произошла ошибка на сервере!"));
            }
        }
    }
}
