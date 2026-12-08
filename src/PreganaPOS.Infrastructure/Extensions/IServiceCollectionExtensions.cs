using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PreganaPOS.Application.Abstractions;
using PreganaPOS.Application.Dashboard;
using PreganaPOS.Application.Inventory;
using PreganaPOS.Application.Products;
using PreganaPOS.Application.Sales;
using PreganaPOS.Domain.Entities;
using PreganaPOS.Infrastructure.Backups;
using PreganaPOS.Infrastructure.Persistence;


namespace PreganaPOS.Infrastructure.Extensions
{
    /// <summary>
    /// Provides extension methods for the IServiceCollection interface, 
    /// allowing for the registration of services and dependencies in the PreganaPOS application.
    /// </summary>
    public static class IServiceCollectionExtensions
    {
        public static void AddInfrastructureLayer(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext(configuration);
            services.AddServices(configuration);
            services.AddRepositories();
        }

        public static async Task InitializeDatabaseAsync(this IServiceProvider serviceProvider)
        {
            await using var scope = serviceProvider.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<PreganaPosDbContext>();

            await db.Database.MigrateAsync();

            if (await db.Categories.AnyAsync() is false)
            {
                // L'identifiant de Category est généré par SQL Server.
                db.Categories.Add(new Category(1, "Boissons", "Boissons chaudes et froides."));
                await db.SaveChangesAsync();
            }
        }

        /// <summary>
        /// Registers the PreganaPosDbContext with the dependency injection container,
        /// </summary>
        /// <param name="services"></param>
        /// <param name="configuration"></param>
        public static void AddDbContext(this IServiceCollection services, IConfiguration configuration)
        {
            // Register the PreganaPosDbContext with the dependency injection container
            services.AddDbContext<PreganaPosDbContext>(options =>
            {
                // Configure the database provider and connection string using the provided configuration
                options.UseSqlServer(configuration.GetConnectionString("PreganaPos"));
            });

        }

        /// <summary>
        /// Registers application services with the dependency injection container,
        /// </summary>
        /// <param name="services"></param>
        /// <param name="configuration"></param>
        private static void AddServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Register application services with the dependency injection container
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddScoped<ISaleRepository, SaleRepository>();
            services.AddScoped<IPurchaseRepository, PurchaseRepository>();
            services.AddScoped<IExpenseRepository, ExpenseRepository>();
            services.AddScoped<IStockMovementRepository, StockMovementRepository>();
            services.AddScoped<IUnitOfWork, EfUnitOfWork>();
            //services.Configure<FirebaseStorageOptions>(configuration.GetSection("FirebaseStorage"));
            services.AddSingleton<IBackupService, FirebaseStorageBackupService>();

        }

        /// <summary>
        /// Registers repository services with the dependency injection container,
        /// </summary>
        /// <param name="services"></param>
        private static void AddRepositories(this IServiceCollection services)
        {
            // Register repositories with the dependency injection container
            services.AddScoped<ProductService>();
            services.AddScoped<CreateSaleService>();
            services.AddScoped<SaleQueryService>();
            services.AddScoped<ReturnSaleService>();
            services.AddScoped<InventoryService>();
            services.AddScoped<DashboardService>();
        }
    }
}
