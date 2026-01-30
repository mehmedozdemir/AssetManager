using System.ComponentModel.DataAnnotations;

namespace AssetManager.Domain.Entities;

public class AssetType
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    // Navigation properties
    public ICollection<AttributeDefinition> AttributeDefinitions { get; set; } = new List<AttributeDefinition>();
    public ICollection<Asset> Assets { get; set; } = new List<Asset>();
}
