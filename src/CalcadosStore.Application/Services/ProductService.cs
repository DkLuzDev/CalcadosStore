using CalcadosStore.Application.Common;
using CalcadosStore.Application.DTOs;
using CalcadosStore.Application.Interfaces;
using CalcadosStore.Domain.Entities;
using CalcadosStore.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CalcadosStore.Application.Services;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _uow;

    public ProductService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<PagedResult<ProductListItemDto>> SearchAsync(ProductFilter filter)
    {
        var query = _uow.Products.Query()
            .Include(p => p.Brand)
            .Include(p => p.Images)
            .Include(p => p.Variants)
            .Where(p => p.IsActive);

        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
        {
            var term = filter.SearchTerm.Trim();
            query = query.Where(p => p.Name.Contains(term) || p.Description.Contains(term));
        }

        if (filter.CategoryId.HasValue)
            query = query.Where(p => p.CategoryId == filter.CategoryId.Value);

        if (filter.BrandId.HasValue)
            query = query.Where(p => p.BrandId == filter.BrandId.Value);

        if (!string.IsNullOrWhiteSpace(filter.Size))
            query = query.Where(p => p.Variants.Any(v => v.Size == filter.Size));

        if (filter.MinPrice.HasValue)
            query = query.Where(p => p.Price >= filter.MinPrice.Value);

        if (filter.MaxPrice.HasValue)
            query = query.Where(p => p.Price <= filter.MaxPrice.Value);

        query = filter.SortBy switch
        {
            "price_asc" => query.OrderBy(p => p.Price),
            "price_desc" => query.OrderByDescending(p => p.Price),
            "newest" => query.OrderByDescending(p => p.CreatedAt),
            _ => query.OrderByDescending(p => p.CreatedAt) // "relevance" fallback
        };

        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(p => new ProductListItemDto
            {
                Id = p.Id,
                Name = p.Name,
                Slug = p.Slug,
                BrandName = p.Brand.Name,
                Price = p.Price,
                MainImageUrl = p.Images.Where(i => i.IsMain).Select(i => i.Url).FirstOrDefault()
                               ?? p.Images.Select(i => i.Url).FirstOrDefault(),
                InStock = p.Variants.Any(v => v.StockQuantity > 0)
            })
            .ToListAsync();

        return new PagedResult<ProductListItemDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize
        };
    }

    public async Task<ProductDetailDto?> GetDetailBySlugAsync(string slug)
    {
        var product = await _uow.Products.Query()
            .Include(p => p.Brand)
            .Include(p => p.Category)
            .Include(p => p.Images)
            .Include(p => p.Variants)
            .FirstOrDefaultAsync(p => p.Slug == slug && p.IsActive);

        if (product is null) return null;

        return new ProductDetailDto
        {
            Id = product.Id,
            Name = product.Name,
            Slug = product.Slug,
            Description = product.Description,
            BrandName = product.Brand.Name,
            CategoryName = product.Category.Name,
            Price = product.Price,
            ImageUrls = product.Images.OrderBy(i => i.SortOrder).Select(i => i.Url).ToList(),
            Variants = product.Variants.Select(v => new ProductVariantDto
            {
                Id = v.Id,
                Size = v.Size,
                Color = v.Color,
                Model = v.Model,
                Price = v.EffectivePrice,
                StockQuantity = v.StockQuantity
            }).ToList()
        };
    }

    public async Task<Product?> GetForEditAsync(int id)
    {
        return await _uow.Products.Query()
            .Include(p => p.Variants)
            .Include(p => p.Images)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<IReadOnlyList<Product>> GetAllForAdminAsync()
    {
        return await _uow.Products.Query()
            .Include(p => p.Brand)
            .Include(p => p.Category)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<int> CreateAsync(ProductEditDto dto)
    {
        var product = new Product
        {
            Name = dto.Name,
            Slug = dto.Slug,
            Description = dto.Description,
            ShortDescription = dto.ShortDescription,
            Price = dto.Price,
            Sku = dto.Sku,
            BrandId = dto.BrandId,
            CategoryId = dto.CategoryId,
            IsActive = dto.IsActive
        };

        await _uow.Products.AddAsync(product);
        await _uow.SaveChangesAsync();
        return product.Id;
    }

    public async Task UpdateAsync(ProductEditDto dto)
    {
        var product = await _uow.Products.GetByIdAsync(dto.Id)
            ?? throw new InvalidOperationException("Produto não encontrado.");

        product.Name = dto.Name;
        product.Slug = dto.Slug;
        product.Description = dto.Description;
        product.ShortDescription = dto.ShortDescription;
        product.Price = dto.Price;
        product.Sku = dto.Sku;
        product.BrandId = dto.BrandId;
        product.CategoryId = dto.CategoryId;
        product.IsActive = dto.IsActive;
        product.UpdatedAt = DateTime.UtcNow;

        _uow.Products.Update(product);
        await _uow.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var product = await _uow.Products.GetByIdAsync(id);
        if (product is null) return;

        // Soft delete: keeps referential integrity with historical orders.
        product.IsActive = false;
        product.UpdatedAt = DateTime.UtcNow;
        _uow.Products.Update(product);
        await _uow.SaveChangesAsync();
    }
}
