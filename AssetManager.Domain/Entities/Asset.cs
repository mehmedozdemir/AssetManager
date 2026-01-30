using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AssetManager.Domain.Entities;

public class Asset
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public int EnvironmentId { get; set; }

    [Required]
    public int AssetTypeId { get; set; }

    // Navigation properties
    [ForeignKey(nameof(EnvironmentId))]
    public Environment Environment { get; set; } = null!;

    [ForeignKey(nameof(AssetTypeId))]
    public AssetType AssetType { get; set; } = null!;

    public ICollection<AssetValue> AssetValues { get; set; } = new List<AssetValue>();
}
