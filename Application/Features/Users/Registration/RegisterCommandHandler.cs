using Application.Common;
using Application.Guards;
using Application.Services.Abstraction;
using Domain.Models;
using Domain.Results;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Users.Registration
{
    public sealed class RegisterCommandHandler
        (
            IApplicationDbContext context, 
            IPasswordHasher hasher, 
            IValidationService validationService
        ) : IRequestHandler<RegisterCommand, Result>
    {
        private readonly IApplicationDbContext _context = context;
        private readonly IPasswordHasher _hasher = hasher;
        private readonly IValidationService _validationService = validationService;

        public async Task<Result> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            if (GuardRequest.TryGetFailureResult<RegisterCommand>(request, out Result requestResult))
                return requestResult;

            if (GuardValidation.TryGetFailureResult(await _validationService.ValidateAsync(request), out Result validResult))
                return validResult;

            try
            {
                var hash = _hasher.HashPassword(request.Password);

                var domain = User.Create(request.Login, request.UserName, hash, request.Mail, request.IdRole);

                await _context.Users.AddAsync(domain);
                await _context.SaveChangesAsync();

                domain.ClearEvents();

                return Result.Success();
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx && (sqlEx.Number == 2601 || sqlEx.Number == 2627))
            {
                return Result.Failure(new Error(ErrorCode.Conflict, "Данный пользователь уже существует!!"));
            }
            catch (Exception ex)
            {
                return Result.Failure(new Error(ErrorCode.ServerError, "При регистрации произошла ошибка на сервере!"));
            }
        }
    }
}
