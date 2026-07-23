using CalcadosStore.Application.Interfaces;
using CalcadosStore.Domain.Entities;
using CalcadosStore.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CalcadosStore.Application.Services;

public class CategoryService : ICategoryService
{
    private readonly IUnitOfWork _uow;
    public CategoryService(IUnitOfWork uow) => _uow = uow;

    public async Task<IReadOnlyList<Category>> GetAllAsync() =>
        await _uow.Categories.Query().Include(c => c.ParentCategory).OrderBy(c => c.Name).ToListAsync();

    public Task<Category?> GetByIdAsync(int id) => _uow.Categories.GetByIdAsync(id);

    public async Task<int> CreateAsync(Category category)
    {
        await _uow.Categories.AddAsync(category);
        await _uow.SaveChangesAsync();
        return category.Id;
    }

    public async Task UpdateAsync(Category category)
    {
        _uow.Categories.Update(category);
        await _uow.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var category = await _uow.Categories.GetByIdAsync(id);
        if (category is null) return;
        category.IsActive = false;
        _uow.Categories.Update(category);
        await _uow.SaveChangesAsync();
    }
}

public class BrandService : IBrandService
{
    private readonly IUnitOfWork _uow;
    public BrandService(IUnitOfWork uow) => _uow = uow;

    public async Task<IReadOnlyList<Brand>> GetAllAsync() =>
        await _uow.Brands.Query().OrderBy(b => b.Name).ToListAsync();

    public Task<Brand?> GetByIdAsync(int id) => _uow.Brands.GetByIdAsync(id);

    public async Task<int> CreateAsync(Brand brand)
    {
        await _uow.Brands.AddAsync(brand);
        await _uow.SaveChangesAsync();
        return brand.Id;
    }

    public async Task UpdateAsync(Brand brand)
    {
        _uow.Brands.Update(brand);
        await _uow.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var brand = await _uow.Brands.GetByIdAsync(id);
        if (brand is null) return;
        brand.IsActive = false;
        _uow.Brands.Update(brand);
        await _uow.SaveChangesAsync();
    }
}
