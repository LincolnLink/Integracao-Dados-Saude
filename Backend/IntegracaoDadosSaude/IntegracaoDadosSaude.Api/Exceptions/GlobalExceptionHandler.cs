using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using IntegracaoDadosSaude.Application.Exceptions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

namespace IntegracaoDadosSaude.Api.Exceptions
{
    public sealed class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            int statusCode;
            string title;
            string detail;

            if (exception is ValidationException validationException)
            {
                statusCode = StatusCodes.Status400BadRequest;
                title = "Erro de validação";

                detail = string.Join("; ",
                    validationException.Errors.Select(e => e.ErrorMessage));

                _logger.LogWarning(
                    "Falha de validação na requisição {Path}",
                    httpContext.Request.Path);
            }
            else if (exception is ConflictException)
            {
                statusCode = StatusCodes.Status409Conflict;
                title = "Conflito";
                detail = exception.Message;

                _logger.LogWarning(
                    "Conflito de negócio na requisição {Path}: {Message}",
                    httpContext.Request.Path,
                    exception.Message);
            }
            else if (exception is DbUpdateException dbException
                && dbException.InnerException is SqlException sqlException
                && sqlException.Number is 2601 or 2627)
            {
                statusCode = StatusCodes.Status409Conflict;
                title = "Conflito";
                detail = "Já existe um registro com um valor que deve ser único.";

                _logger.LogWarning(
                    "Violação de unicidade no banco de dados. Rota: {Path}",
                    httpContext.Request.Path);
            }
            else
            {
                statusCode = StatusCodes.Status500InternalServerError;
                title = "Erro interno do servidor";
                detail = "Ocorreu um erro inesperado.";

                _logger.LogError(
                    exception,
                    "Erro inesperado na requisição {Path}",
                    httpContext.Request.Path);
            }

            var problem = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail,
                Instance = httpContext.Request.Path
            };

            httpContext.Response.StatusCode = statusCode;

            await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);

            return true;
        }
    }
}
