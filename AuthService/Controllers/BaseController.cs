using Domain.Results;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.Controllers
{
    public abstract class BaseController : Controller
    {
        public virtual IActionResult SwitchResult(Error error)
        {
            if (error is null)
                return Ok();

            Func<IActionResult> func = error.ErrorCode switch
            {
                ErrorCode.InvalidRequest => () => StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Title = "Ошибка сервера!",
                    Message = error.Message
                }),

                ErrorCode.Validation => () => BadRequest(new
                {
                    Title = "Ошибка валидации!",
                    Message = error.Message
                }),

                ErrorCode.Conflict => () => Conflict(new
                {
                    Title = "Конфликт данных!",
                    Message = error.Message
                }),

                ErrorCode.ServerError => () => StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Title = "Ошибка сервера!",
                    Message = error.Message
                }),

                _ => () => StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Title = "Неизвестная ошибка!",
                    Message = "Произошла непредвиденная ошибка."
                }),
            };

            return func.Invoke();
        }
    }
}
