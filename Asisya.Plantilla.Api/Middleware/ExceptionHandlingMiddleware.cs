using Asisya.Plantilla.Application.Common.Exceptions;
using FluentValidation;
using Serilog;
using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Data.Common;


namespace Asisya.Plantilla.Api.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                httpContext.Request.EnableBuffering();
                await _next(httpContext);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(httpContext, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            var correlationId = Guid.NewGuid().ToString();

            LogExceptionDetails(exception, correlationId, context);

            var response = context.Response;
            var responseModel = new ErrorResponse();

            switch (exception)
            {
                case FluentValidation.ValidationException ex:
                    response.StatusCode = (int)HttpStatusCode.BadRequest;
                    responseModel.Message = "Error de validación (FluentValidation)";
                    responseModel.Details = ex.Errors.Select(e => new ValidationError
                    {
                        Field = e.PropertyName,
                        Message = e.ErrorMessage
                    }).ToList();
                    break;

                case Application.Common.Exceptions.ValidationException ex:
                    response.StatusCode = (int)HttpStatusCode.BadRequest;
                    responseModel.Message = "Error de validación (Custom)";
                    responseModel.Details = ExtractValidationErrors(ex);
                    break;

                case UnauthorizedAccessException:
                    response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    responseModel.Message = "No autorizado";
                    break;

                case KeyNotFoundException:
                    response.StatusCode = (int)HttpStatusCode.NotFound;
                    responseModel.Message = "Recurso no encontrado";
                    break;

                case ArgumentException:
                    response.StatusCode = (int)HttpStatusCode.BadRequest;
                    responseModel.Message = "Parámetros inválidos";
                    break;

                case InvalidOperationException:
                    response.StatusCode = (int)HttpStatusCode.BadRequest;
                    responseModel.Message = "Operación no válida";
                    break;

                case TimeoutException:
                    response.StatusCode = (int)HttpStatusCode.RequestTimeout;
                    responseModel.Message = "La operación ha excedido el tiempo límite";
                    break;

                case HttpRequestException:
                    response.StatusCode = (int)HttpStatusCode.ServiceUnavailable;
                    responseModel.Message = "Error de comunicación con servicios externos";
                    break;

                case NotImplementedException:
                    response.StatusCode = (int)HttpStatusCode.NotImplemented;
                    responseModel.Message = "Funcionalidad no implementada";
                    break;

                case TaskCanceledException:
                    response.StatusCode = (int)HttpStatusCode.RequestTimeout;
                    responseModel.Message = "La operación fue cancelada o excedió el tiempo límite";
                    break;

                case Npgsql.PostgresException pgEx:
                    response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    responseModel.Message = "Error en la base de datos (PostgreSQL)";
                    _logger.LogError("PostgreSQL Error Code: {ErrorCode}, SqlState: {SqlState}", pgEx.ErrorCode, pgEx.SqlState);
                    break;

                case DbException:
                    response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    responseModel.Message = "Error en la base de datos";
                    break;

                case JsonException:
                    response.StatusCode = (int)HttpStatusCode.BadRequest;
                    responseModel.Message = "Error en el formato de los datos (JSON)";
                    break;

                case System.Security.SecurityException:
                    response.StatusCode = (int)HttpStatusCode.Forbidden;
                    responseModel.Message = "Acceso denegado";
                    break;

                default:
                    response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    responseModel.Message = "Ocurrió un error interno del servidor";
                    break;
            }

            responseModel.CorrelationId = correlationId;
            responseModel.Timestamp = DateTime.UtcNow;

            var jsonResponse = JsonSerializer.Serialize(responseModel, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = false
            });

            await context.Response.WriteAsync(jsonResponse);
        }

        private void LogExceptionDetails(Exception exception, string correlationId, HttpContext context)
        {
            var requestBody = string.Empty;

            try
            {
                if (context.Request.ContentLength > 0 && context.Request.Body.CanRead)
                {
                    context.Request.Body.Position = 0;
                    using var reader = new StreamReader(context.Request.Body, encoding: System.Text.Encoding.UTF8, leaveOpen: true);
                    requestBody = reader.ReadToEndAsync().Result;
                    context.Request.Body.Position = 0;
                }
            }
            catch
            {
                requestBody = "[No se pudo leer el body del request]";
            }

            var logData = new
            {
                CorrelationId = correlationId,
                Timestamp = DateTime.UtcNow,
                Request = new
                {
                    Path = context.Request.Path.Value,
                    Method = context.Request.Method,
                    QueryString = context.Request.QueryString.Value,
                    Headers = context.Request.Headers.ToDictionary(h => h.Key, h => h.Value.ToString()),
                    ContentType = context.Request.ContentType,
                    ContentLength = context.Request.ContentLength,
                    Body = requestBody,
                    UserAgent = context.Request.Headers["User-Agent"].ToString(),
                    RemoteIpAddress = context.Connection.RemoteIpAddress?.ToString(),
                    Host = context.Request.Host.Value
                },
                User = new
                {
                    Identity = context.User?.Identity?.Name ?? "Anonymous",
                    IsAuthenticated = context.User?.Identity?.IsAuthenticated ?? false,
                    Claims = context.User?.Claims?.Select(c => new { c.Type, c.Value })?.ToList()
                },
                Exception = new
                {
                    Type = exception.GetType().FullName,
                    Message = exception.Message,
                    StackTrace = exception.StackTrace,
                    Source = exception.Source,
                    InnerException = exception.InnerException != null ? new
                    {
                        Type = exception.InnerException.GetType().FullName,
                        Message = exception.InnerException.Message,
                        StackTrace = exception.InnerException.StackTrace
                    } : null,
                    Data = exception.Data.Count > 0 ? exception.Data : null
                }
            };

            _logger.LogError(exception,
                "EXCEPCIÓN CAPTURADA: {ExceptionType} | CorrelationId: {CorrelationId} | Path: {Path} | Method: {Method} | User: {User} | Message: {Message} | RequestDetails: {@RequestDetails}",
                exception.GetType().Name,
                correlationId,
                context.Request.Path,
                context.Request.Method,
                context.User?.Identity?.Name ?? "Anonymous",
                exception.Message,
                logData);
        }

        private List<ValidationError> ExtractValidationErrors(Application.Common.Exceptions.ValidationException ex)
        {
            var errors = new List<ValidationError>();

            if (ex.Data.Contains("ValidationErrors") && ex.Data["ValidationErrors"] is IEnumerable<FluentValidation.Results.ValidationFailure> failures)
            {
                errors.AddRange(failures.Select(f => new ValidationError
                {
                    Field = f.PropertyName,
                    Message = f.ErrorMessage
                }));
            }
            else
            {
                errors.Add(new ValidationError
                {
                    Field = "General",
                    Message = ex.Message
                });
            }

            return errors;
        }
    }

    public class ErrorResponse
    {
        public string Message { get; set; }
        public string CorrelationId { get; set; }
        public DateTime Timestamp { get; set; }
        public List<ValidationError> Details { get; set; } = new List<ValidationError>();
    }

    public class ValidationError
    {
        public string Field { get; set; }
        public string Message { get; set; }
    }
}