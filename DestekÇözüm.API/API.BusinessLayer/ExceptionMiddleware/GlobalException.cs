using System.Net;

namespace DestekCozum.API.API.BusinessLayer.ExceptionMiddleware
{
    public class GlobalException
    {
        // Burası merkezi try-catch kullanımını uygulayacağımız katman

        private readonly RequestDelegate _next; // Controllerı temsil eder => gelen istekler.
        private readonly ILogger<GlobalException> _logger; //Hata anında loglama yapar

        public GlobalException(RequestDelegate next, ILogger<GlobalException> logger)
        {
            _next = next;
            _logger = logger;
        }
        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {

                _logger.LogError(ex, "Bir sistem hatası oluştu : {message}", ex.Message);

                context.Response.ContentType = "application/json";

                var statusCode = HttpStatusCode.InternalServerError;
                var message = "Sunucu tarafında beklenmeyen bir hata oluştu.";

                if (ex is KeyNotFoundException || ex.Message.Contains("bulunamadı", StringComparison.OrdinalIgnoreCase))
                {
                    statusCode = HttpStatusCode.BadRequest; //404
                    message = ex.Message;
                }
                else if (ex is ArgumentException)
                {
                    statusCode = HttpStatusCode.BadRequest;
                    message = ex.Message;
                }
                else if (ex is FluentValidation.ValidationException validationEx)
                {
                    statusCode = HttpStatusCode.BadRequest;
                    message = string.Join(" | ", validationEx.Errors.Select(e => e.ErrorMessage));
                }
                else if (ex is UnauthorizedAccessException)
                {
                    statusCode = HttpStatusCode.Unauthorized;
                    message = ex.Message;
                }
                context.Response.StatusCode = (int)statusCode;

                var response = new
                {
                    StatusCode = context.Response.StatusCode,
                    Message = message,
                    InnerException = ex.InnerException?.Message //? ' nin anlamı eğer iç hata yoksa uygulamanın nullreferanceexception fırlatmasını engeller.
                };
                await context.Response.WriteAsJsonAsync(response);
            }
        }
    }
}
