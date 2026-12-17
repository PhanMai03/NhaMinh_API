using Microsoft.EntityFrameworkCore;
using NhaMinh.API.Data;
using NhaMinh.API.DTOs;
using NhaMinh.API.Entities;
using NhaMinh.API.Interfaces;
namespace NhaMinh.API.Services;
public sealed class MenuMasterService(AppDbContext db) : IMenuMasterService
{
 public async Task<IReadOnlyList<CategoryDto>> ListCategoriesAsync(bool active,CancellationToken ct)=>await db.Categories.AsNoTracking().Where(x=>!x.IsDeleted&&(!active||x.IsActive)).OrderBy(x=>x.Id).Select(x=>new CategoryDto{Id=x.Id,Name=x.Name,Description=x.Description,IsActive=x.IsActive}).ToListAsync(ct);
 public async Task SaveCategoryAsync(int? id,UpsertCategoryDto r,CancellationToken ct){var x=id.HasValue?await db.Categories.FirstOrDefaultAsync(x=>x.Id==id&&!x.IsDeleted,ct)??throw new AppException("Không tìm thấy danh mục.",404):new Category{CreatedDate=DateTime.UtcNow};x.Name=r.Name.Trim();x.Description=r.Description?.Trim();x.IsActive=r.IsActive;if(!id.HasValue)db.Categories.Add(x);await db.SaveChangesAsync(ct);}
 public async Task DeleteCategoryAsync(int id,CancellationToken ct){var x=await db.Categories.FirstOrDefaultAsync(x=>x.Id==id&&!x.IsDeleted,ct)??throw new AppException("Không tìm thấy danh mục để xóa.",404);x.IsDeleted=true;x.UpdatedDate=DateTime.UtcNow;await db.SaveChangesAsync(ct);}
 public async Task<IReadOnlyList<ToppingDto>> ListToppingsAsync(bool active,CancellationToken ct)=>await db.Toppings.AsNoTracking().Where(x=>!x.IsDeleted&&(!active||x.IsAvailable)).OrderBy(x=>x.Id).Select(x=>new ToppingDto{Id=x.Id,Name=x.Name,Price=x.Price,IsAvailable=x.IsAvailable}).ToListAsync(ct);
 public async Task SaveToppingAsync(int? id,UpsertToppingDto r,CancellationToken ct){var x=id.HasValue?await db.Toppings.FirstOrDefaultAsync(x=>x.Id==id&&!x.IsDeleted,ct)??throw new AppException("Không tìm thấy topping.",404):new Topping{CreatedDate=DateTime.UtcNow};x.Name=r.Name.Trim();x.Price=r.Price;x.IsAvailable=r.IsAvailable;if(!id.HasValue)db.Toppings.Add(x);await db.SaveChangesAsync(ct);}
 public async Task DeleteToppingAsync(int id,CancellationToken ct){var x=await db.Toppings.FirstOrDefaultAsync(x=>x.Id==id&&!x.IsDeleted,ct)??throw new AppException("Không tìm thấy topping để xóa.",404);x.IsDeleted=true;x.UpdatedDate=DateTime.UtcNow;await db.SaveChangesAsync(ct);}
}
