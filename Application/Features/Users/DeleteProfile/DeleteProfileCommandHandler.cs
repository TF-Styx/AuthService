using Application.Common;
using Application.Guards;
using Application.Services.Abstraction;
using Domain.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Users.DeleteProfile
{
    public sealed class DeleteProfileCommandHandler
        (
            IApplicationDbContext context,
            IPasswordHasher hasher,
            IValidationService validationService
        ) : IRequestHandler<DeleteProfileCommand, Result>
    {
        private readonly IApplicationDbContext _context = context;
        private readonly IPasswordHasher _hasher = hasher;
        private readonly IValidationService _validationService = validationService;

        public async Task<Result> Handle(DeleteProfileCommand request, CancellationToken cancellationToken)
        {
            if (GuardRequest.TryGetFailureResult(request, out Result requestResult))
                return requestResult;

            if (GuardValidation.TryGetFailureResult(await _validationService.ValidateAsync(request), out Result validationResult))
                return validationResult;

            try
            {
                var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == request.IdUser);

                if (user is null)
                    return Result.Failure(new Error(ErrorCode.Validation, "Пользователь не найден!"));

                var deleteUser = await _context.Users.Where(x => x.Id == user.Id).ExecuteDeleteAsync();

                user.ClearEvents();

                await _context.SaveChangesAsync();

                return Result.Success();
            }
            catch (Exception ex)
            {
                // "При удалении профиля произошла ошибка на сервере!"
                return Result.Failure(new Error(ErrorCode.ServerError, ex.Message));
            }
        }
    }
}
