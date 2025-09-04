using System.ComponentModel.DataAnnotations;
namespace CandidateApi.Models
{
    public record RegisterRequest(
    [Required, EmailAddress] string Email,
    [Required, MinLength(6)] string Password,
    string Role = "User"
    );
    public record LoginRequest(
    [Required, EmailAddress] string Email,
    [Required] string Password
    );
    public record ProductCreateRequest(
    [Required, StringLength(100)] string Name,
    [Range(0.01, 1_000_000)] decimal Price,
    [StringLength(200)] string? Description
    );
}