using Application.Common;
using Application.Guards;
using Application.Services.Abstraction;
using AutoMapper;
using Domain.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Users.Authentication
{
    public sealed class AuthenticationCommandHandler
        (
            IApplicationDbContext context, 
            IPasswordHasher hasher, 
            IValidationService validationService, 
            IMapper mapper
        ) : IRequestHandler<AuthenticationCommand, Result<UserDTO>>
    {
        private readonly IApplicationDbContext _context = context;
        private readonly IValidationService _validationService = validationService;
        private readonly IPasswordHasher _hasher = hasher;
        private readonly IMapper _mapper = mapper;

        public async Task<Result<UserDTO>> Handle(AuthenticationCommand request, CancellationToken cancellationToken)
        {
            if (GuardRequest.TryGetFailureResult(request, out Result<UserDTO> requestResult))
                return requestResult;

            if (GuardValidation.TryGetFailureResult(await _validationService.ValidateAsync(request), out Result<UserDTO> validationResult))
                return validationResult;

            try
            {
                var user = await _context.Users.FirstOrDefaultAsync(x => x.Login == request.Login);

                if (user is null)
                    return Result<UserDTO>.Failure(new Error(ErrorCode.InvalidRequest, "Вы ввели не верные данные!"));

                var hash = _hasher.VerifyPassword(request.Password, user.HashPassword);

                if (!hash)
                    return Result<UserDTO>.Failure(new Error(ErrorCode.InvalidRequest, "Вы ввели не верные данные!"));

                user.UpdateDateEntry();
                user.ClearEvents();

                await _context.SaveChangesAsync();

                var dto = _mapper.Map<UserDTO>(user);

                return Result<UserDTO>.Success(dto, true);
            }
            catch (Exception ex)
            {
                return Result<UserDTO>.Failure(new Error(ErrorCode.ServerError, "При аутентификации произошла ошибка на сервере!"));
            }
        }
    }
}
