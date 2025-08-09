using Application.Features.Users.Authentication;
using Application.Features.Users.DeleteProfile;
using Application.Features.Users.PasswordChange;
using Application.Features.Users.RecoveryAccess;
using Application.Features.Users.Registration;
using AuthService.Models.Request;
using AutoMapper;
using Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.Controllers
{
    [ApiController]
    [Route("api/users")]
    public sealed class UserController(IMediator mediator, IMapper mapper) : BaseController
    {
        private readonly IMediator _mediator = mediator;
        private readonly IMapper _mapper = mapper;

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> RegisterUser([FromBody] RegisterUserRequest request)
        {
            var command = new RegisterCommand(request.Login, request.Password, request.UserName, request.Mail, (int)Roles.User);

            var result = await _mediator.Send(command);

            return result.Match
                (
                    onSuccess: () => Ok("Регистрация прошла успешно!"),
                    onFailure: errors => SwitchResult(errors.FirstOrDefault()!)
                );
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> AuthenticationUser([FromBody] AuthenticationUserRequest request)
        {
            var command = new AuthenticationCommand(request.Login, request.Password);

            var result = await _mediator.Send(command);

            return result.Match
                (
                    onSuccess: () => Ok(result.Value),
                    onFailure: errors => SwitchResult(errors.FirstOrDefault()!)
                );
        }

        [HttpPatch("recovery-access")]
        [AllowAnonymous]
        public async Task<IActionResult> RecoveryAccessUser([FromBody] RecoveryAccessUserRequest request)
        {
            var command = new RecoveryAccessCommand(request.Login, request.Mail, request.NewPassword);

            var result = await _mediator.Send(command);

            return result.Match
                (
                    onSuccess: () => Ok("Восстановление доступа произошло успешно!"),
                    onFailure: errors => SwitchResult(errors.FirstOrDefault()!)
                );
        }

        [HttpPatch("password-change")]
        [AllowAnonymous]
        public async Task<IActionResult> PasswordChangeUser([FromBody] PasswordChangeUserRequest request)
        {
            var command = new PasswordChangeCommand(request.IdUser, request.OldPassword, request.NewPassword);

            var result = await _mediator.Send(command);

            return result.Match
                (
                    onSuccess: () => Ok("Смена пароля произошло успешно!"),
                    onFailure: errors => SwitchResult(errors.FirstOrDefault()!)
                );
        }

        [HttpDelete]
        [AllowAnonymous]
        public async Task<IActionResult> DeleteProfileUser([FromBody] DeleteProfileUserRequest request)
        {
            var command = new DeleteProfileCommand(request.IdUser);

            var result = await _mediator.Send(command);

            return result.Match
                (
                    onSuccess: () => Ok("Удаление пользователя произошло успешно!"),
                    onFailure: errors => SwitchResult(errors.FirstOrDefault()!)
                );
        }
    }
}
