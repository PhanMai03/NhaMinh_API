using Dapper;
using NhaMinh.API.Data;
using NhaMinh.API.DTOs;
using NhaMinh.API.Entities;
using NhaMinh.API.Interfaces;
namespace NhaMinh.API.Repositories;
public class DrinkRepository : IDrinkRepository
{
    private readonly DbConnectionFactory _factory;
    public DrinkRepository(DbConnectionFactory factory) { _factory = factory; }
    public async Task<IReadOnlyList<DrinkDto>> GetAllAsync(int? categoryId, string? keyword, bool onlyAvailable, CancellationToken ct)
    {
        var sql = "SELECT d.ID,d.CATEGORY_ID,c.NAME CategoryName,d.NAME,d.DESCRIPTION,d.BASE_PRICE,d.IMAGE_URL,d.IS_AVAILABLE FROM TBL_DRINKS d JOIN TBL_CATEGORIES c ON c.ID=d.CATEGORY_ID WHERE d.IS_DELETED=0 AND c.IS_DELETED=0" + (categoryId.HasValue ? " AND d.CATEGORY_ID=@CategoryId" : "") + (string.IsNullOrWhiteSpace(keyword) ? "" : " AND d.NAME LIKE @Keyword") + (onlyAvailable ? " AND d.IS_AVAILABLE=1" : "") + " ORDER BY d.ID DESC; SELECT ID,DRINK_ID,SIZE_NAME,EXTRA_PRICE FROM TBL_DRINK_SIZES WHERE IS_DELETED=0;";
        using var c = _factory.CreateConnection(); using var m = await c.QueryMultipleAsync(new CommandDefinition(sql, new { CategoryId = categoryId, Keyword = $"%{keyword?.Trim()}%" }, cancellationToken: ct));
        var rows = (await m.ReadAsync<DrinkRow>()).ToList(); var sizes = (await m.ReadAsync<DrinkSize>()).ToLookup(x => x.DrinkId); return rows.Select(x => Map(x, sizes[x.Id])).ToList();
    }
    public async Task<DrinkDto?> GetByIdAsync(int id, CancellationToken ct)
    { using var c = _factory.CreateConnection(); using var m = await c.QueryMultipleAsync(new CommandDefinition("SELECT TOP 1 d.ID,d.CATEGORY_ID,c.NAME CategoryName,d.NAME,d.DESCRIPTION,d.BASE_PRICE,d.IMAGE_URL,d.IS_AVAILABLE FROM TBL_DRINKS d JOIN TBL_CATEGORIES c ON c.ID=d.CATEGORY_ID WHERE d.ID=@Id AND d.IS_DELETED=0; SELECT ID,DRINK_ID,SIZE_NAME,EXTRA_PRICE FROM TBL_DRINK_SIZES WHERE DRINK_ID=@Id AND IS_DELETED=0", new { Id = id }, cancellationToken: ct)); var row = await m.ReadFirstOrDefaultAsync<DrinkRow>(); return row is null ? null : Map(row, await m.ReadAsync<DrinkSize>()); }
    public async Task<int> CreateWithSizesAsync(Drink entity, IReadOnlyList<DrinkSize> sizes, CancellationToken ct) { return await SaveAsync(entity, sizes, false, ct); }
    public async Task<bool> UpdateWithSizesAsync(Drink entity, IReadOnlyList<DrinkSize> sizes, CancellationToken ct) { return await SaveAsync(entity, sizes, true, ct) > 0; }
    public async Task<bool> SoftDeleteAsync(int id, CancellationToken ct) { using var c = _factory.CreateConnection(); return await c.ExecuteAsync(new CommandDefinition("UPDATE TBL_DRINKS SET IS_DELETED=1,UPDATED_DATE=GETDATE() WHERE ID=@Id AND IS_DELETED=0; UPDATE TBL_DRINK_SIZES SET IS_DELETED=1,UPDATED_DATE=GETDATE() WHERE DRINK_ID=@Id AND IS_DELETED=0", new { Id = id }, cancellationToken: ct)) > 0; }
    public async Task<bool> UpdateAvailabilityAsync(int id, bool isAvailable, CancellationToken ct) { using var c = _factory.CreateConnection(); return await c.ExecuteAsync(new CommandDefinition("UPDATE TBL_DRINKS SET IS_AVAILABLE=@IsAvailable,UPDATED_DATE=GETDATE() WHERE ID=@Id AND IS_DELETED=0", new { Id = id, IsAvailable = isAvailable }, cancellationToken: ct)) > 0; }
    private async Task<int> SaveAsync(Drink entity, IReadOnlyList<DrinkSize> sizes, bool update, CancellationToken ct)
    {
        using var c = _factory.CreateConnection(); c.Open(); using var tx = c.BeginTransaction(); try
        {
            var id = entity.Id; if (!update) id = await c.ExecuteScalarAsync<int>(new CommandDefinition("INSERT INTO TBL_DRINKS(CATEGORY_ID,NAME,DESCRIPTION,BASE_PRICE,IMAGE_URL,IS_AVAILABLE,CREATED_DATE,IS_DELETED) VALUES(@CategoryId,@Name,@Description,@BasePrice,@ImageUrl,@IsAvailable,GETDATE(),0); SELECT CAST(SCOPE_IDENTITY() AS INT);", entity, tx, cancellationToken: ct));
            if (update && await c.ExecuteAsync(new CommandDefinition("UPDATE TBL_DRINKS SET CATEGORY_ID=@CategoryId,NAME=@Name,DESCRIPTION=@Description,BASE_PRICE=@BasePrice,IMAGE_URL=@ImageUrl,IS_AVAILABLE=@IsAvailable,UPDATED_DATE=GETDATE() WHERE ID=@Id AND IS_DELETED=0", entity, tx, cancellationToken: ct)) == 0) { tx.Rollback(); return 0; }
            await c.ExecuteAsync(new CommandDefinition("UPDATE TBL_DRINK_SIZES SET IS_DELETED=1,UPDATED_DATE=GETDATE() WHERE DRINK_ID=@Id AND IS_DELETED=0", new { Id = id }, tx, cancellationToken: ct));
            foreach (var s in sizes) await c.ExecuteAsync(new CommandDefinition("INSERT INTO TBL_DRINK_SIZES(DRINK_ID,SIZE_NAME,EXTRA_PRICE,CREATED_DATE,IS_DELETED) VALUES(@Id,@SizeName,@ExtraPrice,GETDATE(),0)", new { Id = id, s.SizeName, s.ExtraPrice }, tx, cancellationToken: ct)); tx.Commit(); return id;
        }
        catch { tx.Rollback(); throw; }
    }
    private static DrinkDto Map(DrinkRow x, IEnumerable<DrinkSize> sizes) { return new DrinkDto { Id = x.Id, CategoryId = x.CategoryId, CategoryName = x.CategoryName, Name = x.Name, Description = x.Description, BasePrice = x.BasePrice, ImageUrl = x.ImageUrl, IsAvailable = x.IsAvailable, Sizes = sizes.Select(s => new DrinkSizeDto { Id = s.Id, SizeName = s.SizeName, ExtraPrice = s.ExtraPrice }).ToList() }; }
    private class DrinkRow { public int Id { get; set; } public int CategoryId { get; set; } public string CategoryName { get; set; } = string.Empty; public string Name { get; set; } = string.Empty; public string? Description { get; set; } public decimal BasePrice { get; set; } public string? ImageUrl { get; set; } public bool IsAvailable { get; set; } }
}
