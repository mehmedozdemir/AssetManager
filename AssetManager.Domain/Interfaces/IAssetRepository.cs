using AssetManager.Domain.Entities;

namespace AssetManager.Domain.Interfaces;

public interface IAssetRepository
{
    Task<List<Customer>> GetAllCustomersAsync();
    Task<List<Environment>> GetEnvironmentsByCustomerIdAsync(int customerId);
    Task<List<AssetType>> GetAllAssetTypesAsync();
    Task<AssetType?> GetAssetTypeWithAttributesAsync(int assetTypeId);
    Task<Asset?> GetAssetByIdAsync(int assetId);
    Task<Asset> CreateAssetAsync(Asset asset);
    Task<AssetValue> CreateAssetValueAsync(AssetValue assetValue);
    Task SaveChangesAsync();
}
