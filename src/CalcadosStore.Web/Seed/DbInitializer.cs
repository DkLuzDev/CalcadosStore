using CalcadosStore.Domain.Entities;
using CalcadosStore.Infrastructure.Data;
using CalcadosStore.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CalcadosStore.Web.Seed;

public static class DbInitializer
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var context = services.GetRequiredService<AppDbContext>();
        await context.Database.MigrateAsync();

        await SeedRolesAndAdminAsync(services);
        await SeedCatalogAsync(context);
    }

    private static async Task SeedRolesAndAdminAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        foreach (var role in new[] { "Admin", "Customer" })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        const string adminEmail = "admin@calcadosstore.com.br";
        if (await userManager.FindByEmailAsync(adminEmail) is null)
        {
            var admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = "Administrador",
                EmailConfirmed = true
            };

            // IMPORTANT: change this password immediately after the first deploy.
            var result = await userManager.CreateAsync(admin, "Admin@123");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(admin, "Admin");
        }
    }

    private static async Task SeedCatalogAsync(AppDbContext context)
    {
        if (await context.Brands.AnyAsync()) return; // already seeded

        var nike = new Brand { Name = "Nike", Slug = "nike" };
        var adidas = new Brand { Name = "Adidas", Slug = "adidas" };
        context.Brands.AddRange(nike, adidas);

        var tenis = new Category { Name = "Tênis", Slug = "tenis" };
        var sandalias = new Category { Name = "Sandálias", Slug = "sandalias" };
        context.Categories.AddRange(tenis, sandalias);

        await context.SaveChangesAsync();

        var product = new Product
        {
            Name = "Tênis Runner Pro",
            Slug = "tenis-runner-pro",
            Description = "Tênis de corrida com amortecimento em EVA e cabedal em mesh respirável.",
            ShortDescription = "Leve, confortável e ideal para o dia a dia.",
            Price = 299.90m,
            Sku = "TRP-001",
            BrandId = nike.Id,
            CategoryId = tenis.Id
        };
        context.Products.Add(product);
        await context.SaveChangesAsync();

        context.ProductVariants.AddRange(
            new ProductVariant { ProductId = product.Id, Size = "40", Color = "Preto", Sku = "TRP-001-40-PRETO", StockQuantity = 10 },
            new ProductVariant { ProductId = product.Id, Size = "41", Color = "Preto", Sku = "TRP-001-41-PRETO", StockQuantity = 8 },
            new ProductVariant { ProductId = product.Id, Size = "42", Color = "Branco", Sku = "TRP-001-42-BRANCO", StockQuantity = 5 }
        );

        context.ProductImages.Add(new ProductImage
        {
            ProductId = product.Id,
            Url = "/images/placeholder-product.svg",
            AltText = "Tênis Runner Pro",
            IsMain = true
        });

        await context.SaveChangesAsync();
    }
}
