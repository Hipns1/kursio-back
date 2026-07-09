namespace Asisya.Plantilla.Application.Common.Exceptions
{
    public class ValidationException : ApplicationException
    {
        public Dictionary<string, string[]> Errors { get; }

        public ValidationException(Dictionary<string, string[]> errors)
            : base("Se encontraron uno o más errores de validación.")
        {
            Errors = errors;
        }

        public ValidationException(string field, string error)
            : base($"Error de validación en {field}: {error}")
        {
            Errors = new Dictionary<string, string[]>
        {
            { field, new[] { error } }
        };
        }
    }
}
