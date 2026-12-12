using System.Text.Json.Serialization;

namespace StorySpoilExamDec26.DTO;

public class AuthenticationDTO
{
    [JsonPropertyName("accessToken")]
    public string? AccessToken { get; set; }
}
