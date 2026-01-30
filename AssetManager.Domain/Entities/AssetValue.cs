using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AssetManager.Domain.Entities;

public class AssetValue
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int AssetId { get; set; }

    [Required]
    public int AttributeDefinitionId { get; set; }

    public string? Value { get; set; }

    // Navigation properties
    [ForeignKey(nameof(AssetId))]
    public Asset Asset { get; set; } = null!;

    [ForeignKey(nameof(AttributeDefinitionId))]
    public AttributeDefinition AttributeDefinition { get; set; } = null!;
}
