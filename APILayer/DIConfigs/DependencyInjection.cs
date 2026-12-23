using APILayer.Errors;
using ApplicationLayer.Features.StockAlerts;
using ApplicationLayer.Interfaces.Features;
using ApplicationLayer.Interfaces.Services;
using ApplicationLayer.Services;
using Hangfire;
using InfrastructureLayer.Data;
using InfrastructureLayer.Repository;
using InfrastructureLayer.Repository.Interfaces;
using InfrastructureLayer.SignalR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace APILayer.DIConfigs
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDependencies(this IServiceCollection services,
            IConfiguration configuration,
            IHostBuilder host)
        {
            services.AddCors(options => options.AddDefaultPolicy(builder => builder
            .AllowAnyMethod().AllowAnyHeader().AllowAnyOrigin().AllowCredentials()));

            services.AddControllers();

            services.AddDbContext<AppDbContext>(o => o.UseSqlServer(configuration.GetConnectionString("MyConnection")));

            services.AddDataProtection();

            services.AddSingleton<TimeProvider>(TimeProvider.System);

            services.AddIdentityCore<IdentityUser>()
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<AppDbContext>()
                .AddApiEndpoints();

            services.AddAuthentication()
                .AddBearerToken(IdentityConstants.BearerScheme);

            services.AddAuthorization();

            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IAccountsService, AccountsService>();
            services.AddScoped<IBOMsService, BOMsService>();
            services.AddScoped<IBOMItemsService, BOMItemsService>();
            services.AddScoped<ICategoriesService, CategoriesService>();
            services.AddScoped<IProductsService, ProductsService>();
            services.AddScoped<IRawMaterialsService, RawMaterialsService>();
            services.AddScoped<IStocksService, StocksService>();
            services.AddScoped<ISuppliersService, SuppliersService>();
            services.AddScoped<IWarehousesService, WarehousesService>();
            services.AddScoped<IPurchaseOrdersService, PurchaseOrdersService>();
            services.AddScoped<IGoodsService, GoodsService>();
            services.AddScoped<IStockMovementsService, StockMovementsService>();
            services.AddScoped<IProductionOrdersService, ProductionOrdersService>();
            services.AddScoped<IMaterialsConsumptionService, MaterialsConsumptionService>();
            services.AddScoped<ISalesOrdersService, SalesOrdersService>();
            services.AddScoped<IRolesService, RolesService>();
            services.AddScoped<IUsersService, UsersService>();
            services.AddScoped<IDeliveriesService, DeliveriesService>();
            services.AddScoped<ISalesInvoicesService, SalesInvoicesService>();
            services.AddScoped<IPaymentsService, PaymentsService>();
            services.AddScoped<IJournalEntriesService, JournalEntriesService>();
            services.AddScoped<INotificationsService, NotificationsService>();
            services.AddScoped<CheckStockAlerts>();
            services.AddScoped<INotificationSender, SignalRNotificationSender>();

            host.UseSerilog((context, configuration) =>
            configuration.ReadFrom.Configuration(context.Configuration));

            services.AddHangfire(x => x.UseSqlServerStorage(configuration.GetConnectionString("MyConnection")));
            services.AddHangfireServer();

            services.AddExceptionHandler<GlobalExceptionHandler>();
            services.AddProblemDetails();

            services.AddOpenApi();

            services.AddHttpContextAccessor();

            services.AddSignalR();

            services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = 429;

                options.AddFixedWindowLimiter("fixed", opt =>
                {
                    opt.PermitLimit = 10;
                    opt.Window = TimeSpan.FromMinutes(1);
                });

                options.AddSlidingWindowLimiter("sliding", opt =>
                {
                    opt.PermitLimit = 10;
                    opt.Window = TimeSpan.FromMinutes(1);
                    opt.SegmentsPerWindow = 11;
                });

                options.AddTokenBucketLimiter("token", opt =>
                {
                    opt.TokenLimit = 10;
                    opt.TokensPerPeriod = 1;
                    opt.ReplenishmentPeriod = TimeSpan.FromSeconds(12);
                    opt.AutoReplenishment = true;
                });

                options.AddConcurrencyLimiter("concurrency", opt =>
                {
                    opt.PermitLimit = 5;
                    opt.QueueLimit = 0;
                });
            });

            return services;
        }
    }
}
