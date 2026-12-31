using CraftBazar.Application.AppServices.Contracts;
using CraftBazar.Application.Common.Dispatchers;
using CraftBazar.Application.Services;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using CraftBazar.Application.Commands.Authentication.Register;
using CraftBazar.Application.Commands.Authentication.Login;
using CraftBazar.Application.Queries.User;
using CraftBazar.Application.Users.DTOs;
using CraftBazar.Application.Common.Models.Responses;
using CraftBazar.Application.Queries.Categories.GetCategories;
using CraftBazar.Application.Queries.Categories.GetCategoryById;
using CraftBazar.Application.Commands.Categories.AddCategory;
using CraftBazar.Application.Commands.Categories.UpdateCategory;
using CraftBazar.Application.Commands.Categories.DeleteCategory;
using CraftBazar.Application.Queries.Products.GetProducts;
using CraftBazar.Application.Commands.Products.AddProduct;
using CraftBazar.Application.Queries.Products.GetProductById;
using CraftBazar.Application.Commands.Products.UpdateProduct;
using CraftBazar.Application.Commands.Products.DeleteProduct;
using CraftBazar.Application.Commands.Products.UpdateProductApproval;
using CraftBazar.Application.Queries.Products.GetCustomerProducts;
using CraftBazar.Application.Queries.Products.GetCustomerProductById;

namespace CraftBazar.Application.Extensions;

public static class ApplicationExtensions
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<ICommandDispatcher, CommandDispatcher>();

        services.AddScoped<IQueryDispatcher, QueryDispatcher>();

        services.AddScoped(typeof(ValidationBehaviour<>));

        services.AddValidatorsFromAssembly(
            typeof(ApplicationExtensions).Assembly);

        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IPasswordService, PasswordService>();

        services.AddScoped<
            ICommandHandler<RegisterCommand, int>,
            RegisterCommandHandler>();

        services.AddScoped<
            ICommandHandler<LoginCommand, LoginResponseDto>,
            LoginCommandHandler>();

        services.AddScoped<IQueryHandler<GetUsersQuery, List<UserResponseDto>>, GetUsersQueryHandler>();
        services.AddScoped<IQueryHandler<GetUserByIdQuery, UserResponseDto>, GetUserByIdQueryHandler>();
        services.AddScoped<ICommandHandler<UpdateUserApprovalCommand, bool>, UpdateUserApprovalCommandHandler>();
        services.AddScoped<ICommandHandler<UpdateUserCommand, bool>, UpdateUserCommandHandler>();
        services.AddScoped<ICommandHandler<UpdateUserRoleCommand, bool>, UpdateUserRoleCommandHandler>();
        services.AddScoped<ICommandHandler<ChangePasswordCommand, bool>, ChangePasswordCommandHandler>();
        services.AddScoped<ICommandHandler<DeleteUserCommand, bool>, DeleteUserCommandHandler>();

        services.AddScoped<IQueryHandler<GetCategoriesQuery, PagedResponse<CategoryResponseDto>>, GetCategoriesQueryHandler>();
        services.AddScoped<IQueryHandler<GetCategoryByIdQuery, CategoryResponseDto>, GetCategoryByIdQueryHandler>();
        services.AddScoped<ICommandHandler<AddCategoryCommand, bool>, AddCategoryCommandHandler>();
        services.AddScoped<ICommandHandler<UpdateCategoryCommand, bool>, UpdateCategoryCommandHandler>();
        services.AddScoped<ICommandHandler<DeleteCategoryCommand, bool>, DeleteCategoryCommandHandler>();

        services.AddScoped<IQueryHandler<GetCustomerProductsQuery, PagedResponse<CustomerProductResponseDto>>, GetCustomerProductsQueryHandler>();
        services.AddScoped<IQueryHandler<GetCustomerProductByIdQuery, CustomerProductResponseDto>, GetCustomerProductByIdQueryHandler>();

        services.AddScoped<IQueryHandler<GetProductsQuery, PagedResponse<ProductResponseDto>>, GetProductsQueryHandler>();
        services.AddScoped<IQueryHandler<GetProductByIdQuery, ProductResponseDto>, GetProductByIdQueryHandler>();
        services.AddScoped<ICommandHandler<AddProductCommand, bool>, AddProductCommandHandler>();
        services.AddScoped<ICommandHandler<UpdateProductCommand, bool>, UpdateProductCommandHandler>();
        services.AddScoped<ICommandHandler<DeleteProductCommand, bool>, DeleteProductCommandHandler>();
        services.AddScoped<ICommandHandler<UpdateProductApprovalCommand, bool>, UpdateProductApprovalCommandHandler>();

        return services;
    }
}