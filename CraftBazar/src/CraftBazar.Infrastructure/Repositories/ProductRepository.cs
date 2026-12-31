using CraftBazar.Infrastructure.Context;
using CraftBazar.Infrastructure.Entities.Scaffolded;
using CraftBazar.Infrastructure.Repositories;

public class ProductRepository : GenericRepository<Product>, IProductRepository
{
    public ProductRepository(ApplicationDbContext context) : base(context)
    {
    }
}