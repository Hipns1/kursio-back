namespace Asisya.Plantilla.Application.Common.Patterns
{
    public static class ValidationMessages
    {
        public const string EmailInvalid = "El formato del email no es válido";
        public const string EmailRequired = "El email es obligatorio";

        public const string PhoneInvalid = "El formato del teléfono no es válido (ej: 3001234567)";
        public const string PhoneRequired = "El teléfono es obligatorio";

        public const string CedulaInvalid = "El formato de la cédula no es válido";
        public const string CedulaRequired = "La cédula es obligatoria";

        public const string PasswordWeak = "La contraseña debe tener al menos 8 caracteres, una mayúscula, una minúscula, un número y un carácter especial";
        public const string PasswordRequired = "La contraseña es obligatoria";

        public const string NameInvalid = "El nombre solo puede contener letras y espacios (2-50 caracteres)";
        public const string NameRequired = "El nombre es obligatorio";

        public const string IdInvalid = "El ID debe ser un número mayor a 0";
        public const string IdRequired = "El ID es obligatorio";

        public const string UsernameInvalid = "El nombre de usuario debe tener el formato nombre.apellido";
        public const string UsernameRequired = "El nombre de usuario es obligatorio";
    }
}
