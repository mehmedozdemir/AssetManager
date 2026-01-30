using AssetManager.Domain.Entities;
using AssetManager.Domain.Interfaces;
using AssetManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AssetManager.Infrastructure.Repositories;

public class AssetRepository : IAssetRepository
{
    private readonly ApplicationDbContext _context;

    public AssetRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Customer>> GetAllCustomersAsync()
    {
        return await _context.Customers
            .OrderBy(c => c.Name)
            .ToListAsync();
    }

    public async Task<List<Domain.Entities.Environment>> GetEnvironmentsByCustomerIdAsync(int customerId)
    {
        return await _context.Environments
            .Where(e => e.CustomerId == customerId)
            .OrderBy(e => e.Name)
            .ToListAsync();
    }

    public async Task<List<AssetType>> GetAllAssetTypesAsync()
    {
        return await _context.AssetTypes
            .OrderBy(at => at.Name)
            .ToListAsync();
    }

    public async Task<AssetType?> GetAssetTypeWithAttributesAsync(int assetTypeId)
    {
        return await _context.AssetTypes
            .Include(at => at.AttributeDefinitions)
            .FirstOrDefaultAsync(at => at.Id == assetTypeId);
    }

    public async Task<Asset?> GetAssetByIdAsync(int assetId)
    {
        return await _context.Assets
            .Include(a => a.AssetType)
                .ThenInclude(at => at.AttributeDefinitions)
            .Include(a => a.Environment)
                .ThenInclude(e => e.Customer)
            .Include(a => a.AssetValues)
            .FirstOrDefaultAsync(a => a.Id == assetId);
    }

    public async Task<Asset> CreateAssetAsync(Asset asset)
    {
        _context.Assets.Add(asset);
        await _context.SaveChangesAsync();
        return asset;
    }

    public async Task<AssetValue> CreateAssetValueAsync(AssetValue assetValue)
    {
        _context.AssetValues.Add(assetValue);
        await _context.SaveChangesAsync();
        return assetValue;
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
