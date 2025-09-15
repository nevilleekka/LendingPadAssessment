using BusinessEntities.Base;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace WebApi.Models.Users
{
    public record UserModel
    {
        [JsonPropertyName("Name")]
        [Required(ErrorMessage = "Name is required.")]
        public required string Name { get; set; }

        [JsonPropertyName("Email")]
        [Required(ErrorMessage = "Email is required.")]
        public required string Email { get; set; }

        [JsonPropertyName("Type")]
        public UserTypes Type { get; set; }

        [JsonPropertyName("AnnualSalary")]
        public decimal? AnnualSalary { get; set; }

        [JsonPropertyName("Tags")]
        public IEnumerable<string> Tags { get; set; }
    }



}
