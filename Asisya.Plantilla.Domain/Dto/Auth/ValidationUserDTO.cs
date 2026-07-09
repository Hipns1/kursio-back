using System.Text.Json.Serialization;

namespace Asisya.Plantilla.Domain.Dto.Auth
{
    public class ValidationUserDTO
    {
        [JsonPropertyName("Dominio")]
        public string Domain { get; set; }

        [JsonPropertyName("Usuario")]
        public string Username { get; set; }

        [JsonPropertyName("Clave")]
        public string Password { get; set; }

        [JsonPropertyName("Firma")]
        public string Signature { get; set; }

        [JsonPropertyName("Otp")]
        public string Otp { get; set; }
    }
}