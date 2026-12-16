using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PreganaPOS.Application.Abstractions;
using PreganaPOS.Application.Features.Categories;
using PreganaPOS.Application.Features.Dashboard;
using PreganaPOS.Application.Features.Goods.Services;
using PreganaPOS.Domain.Entities.Categories;
using PreganaPOS.Infrastructure.Backups;
using PreganaPOS.Infrastructure.InMemory;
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

            await db.SeedCategoriesAsync();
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
            services.AddScoped<IGoodsRepository, GoodsRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<ISaleRepository, InMemorySaleRepository>();
            services.AddScoped<IPurchaseRepository, InMemoryPurchaseRepository>();
            services.AddScoped<IExpenseRepository, InMemoryExpenseRepository>();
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
            services.AddScoped<CategoryService>();
            services.AddScoped<GoodsService>();
            services.AddScoped<DashboardService>();
        }
        /*
           Pour l'instant je vais juste faire un seed pour les categories
         */


        #region Seed Data Catégories


        // seeding data for categories
        public static async Task SeedCategoriesAsync(
                this PreganaPosDbContext dbContext)
        {
            if (await dbContext.Categories.AnyAsync())
            {
                return;
            }

            var categories = new[]
            {
                Category.Create(
                    "Boissons",
                    "Boissons chaudes et froides."),

                Category.Create(
                    "Snacks",
                    "Petits encas et amuse-gueules."),

                Category.Create(
                    "Produits laitiers",
                    "Lait, fromage et yaourt."),

                Category.Create(
                    "Produits de boulangerie",
                    "Pain et viennoiseries."),

                Category.Create(
                    "Fruits et légumes",
                    "Produits frais.")
            };

            await dbContext.Categories.AddRangeAsync(categories);
            await dbContext.SaveChangesAsync();
        }
        #endregion
    }
}
