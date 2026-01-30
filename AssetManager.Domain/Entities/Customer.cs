using System.ComponentModel.DataAnnotations;

namespace AssetManager.Domain.Entities;

public class Customer
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation property - One Customer has Many Environments
    public ICollection<Environment> Environments { get; set; } = new List<Environment>();
}
