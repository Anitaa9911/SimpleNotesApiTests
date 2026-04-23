using System.Text.Json.Serialization;

namespace SimpleNotesApiTests.Models
{
    public class ApiResponseDto
    {
        [JsonPropertyName("msg")]
        public string Msg { get; set; }
    }
}