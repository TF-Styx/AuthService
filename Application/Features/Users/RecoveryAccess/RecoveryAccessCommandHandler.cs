using Application.Common;
using Application.Guards;
using Application.Services.Abstraction;
using Domain.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Users.RecoveryAccess
{
    public sealed class RecoveryAccessCommandHandler
        (
            IApplicationDbContext context,
            IPasswordHasher hasher,
            IValidationService validationService
        ) : IRequestHandler<RecoveryAccessCommand, Result>
    {
        private readonly IApplicationDbContext _context = context;
        private readonly IPasswordHasher _hasher = hasher;
        private readonly IValidationService _validationService = validationService;

        public async Task<Result> Handle(RecoveryAccessCommand request, CancellationToken cancellationToken)
        {
            if (GuardRequest.TryGetFailureResult(request, out Result requestResult))
                return requestResult;

            if (GuardValidation.TryGetFailureResult(await _validationService.ValidateAsync(request), out Result validationResult))
                return validationResult;

            try
            {
                var user = await _context.Users.FirstOrDefaultAsync(x => x.Login == request.Login && x.Mail == request.Mail);

                if (user is null)
                    return Result.Failure(new Error(ErrorCode.Validation, "Пользователь не найден!"));

                var hash = _hasher.HashPassword(request.NewPassword);

                user.ChangePassword(hash);
                user.ClearEvents();

                await _context.SaveChangesAsync();

                return Result.Success();
            }
            catch (Exception ex)
            {
                return Result.Failure(new Error(ErrorCode.ServerError, "При восстановлении доступа произошла ошибка на сервере!"));
            }
        }
    }
}
