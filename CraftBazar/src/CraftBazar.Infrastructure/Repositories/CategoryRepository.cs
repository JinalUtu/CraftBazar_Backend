using CraftBazar.Infrastructure.Context;
using CraftBazar.Infrastructure.Entities.Scaffolded;
using CraftBazar.Infrastructure.Repositories;

public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
{
    public CategoryRepository(ApplicationDbContext context) : base(context)
    {

    }
}