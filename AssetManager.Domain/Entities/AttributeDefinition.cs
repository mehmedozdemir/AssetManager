using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using AssetManager.Domain.Enums;

namespace AssetManager.Domain.Entities;

public class AttributeDefinition
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int AssetTypeId { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public DataType DataType { get; set; }

    public bool IsRequired { get; set; }

    // Navigation properties
    [ForeignKey(nameof(AssetTypeId))]
    public AssetType AssetType { get; set; } = null!;

    public ICollection<AssetValue> AssetValues { get; set; } = new List<AssetValue>();
}
