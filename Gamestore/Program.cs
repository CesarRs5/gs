using System.Diagnostics.CodeAnalysis;
using Gamestore.Data;
using Gamestore.Exceptions;
using Gamestore.Helpers;
using Gamestore.Interfaces;
using Gamestore.Middlewares;
using Gamestore.Models;
using Gamestore.Repositories;
using Gamestore.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace Gamestore;

[ExcludeFromCodeCoverage]
public static class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddProblemDetails(configure =>
        configure.CustomizeProblemDetails = context =>
        {
            context.ProblemDetails.Extensions.TryAdd("requestedId", context.HttpContext.TraceIdentifier);
        });
        builder.Services.AddExceptionHandler<ValidationExceptionHandler>();
        builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

        builder.Services.Configure<MongoDbSettings>(
        builder.Configuration.GetSection("MongoDbSettings"));

        // Registrar el cliente de MongoDB como singleton
        builder.Services.AddSingleton<IMongoClient>(sp =>
        {
            var settings = sp.GetRequiredService<IOptions<MongoDbSettings>>().Value;
            return new MongoClient(settings.ConnectionString);
        });
        builder.Services.AddDbContext<DataContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
        builder.Services.AddIdentity<IdentityUser, IdentityRole>()
            .AddEntityFrameworkStores<DataContext>()
            .AddDefaultTokenProviders();

        builder.Services.AddScoped<IGamesRepository, GamesRepository>();
        builder.Services.AddScoped<IGameService, GameService>();
        builder.Services.AddScoped<IGameGenresRepository, GameGenresRepository>();
        builder.Services.AddScoped<IGameGenresService, GameGenresService>();
        builder.Services.AddScoped<IGamePlatformsRepository, GamePlatformsRepository>();
        builder.Services.AddScoped<IGamePlatformsService, GamePlatformsService>();
        builder.Services.AddScoped<IGenresRepository, GenresRepository>();
        builder.Services.AddScoped<IPlatformsRepository, PlatformsRepository>();
        builder.Services.AddScoped<IPublishersRepository, PublishersRepository>();
        builder.Services.AddScoped<IPublishersService, PublishersService>();
        builder.Services.AddScoped<IGenreService, GenreService>();
        builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
        builder.Services.AddScoped<IOrdersRepository, OrdersRepository>();
        builder.Services.AddScoped<IOrderGamesService, OrderGamesService>();
        builder.Services.AddScoped<IOrderGamesRepository, OrderGamesRepository>();
        builder.Services.AddScoped<IOrdersUnitOfWork, OrdersUnitOfWork>();
        builder.Services.AddScoped<IGameCommentsService, GameCommentsService>();
        builder.Services.AddScoped<ICommentsRepository, CommentsRepository>();
        builder.Services.AddScoped<IMongoProductRepository, MongoProductRepository>();
        builder.Services.AddScoped<IMongoUnitOfWork, MongoUnitOfWork>();
        builder.Services.AddScoped<IMongoSuppliersRepository, MongoSuppliersRepository>();
        builder.Services.AddScoped<IMongoOrdersRepository, MongoOrdersRepository>();
        builder.Services.AddScoped<IMongoCategoriesRepository, MongoCategoriesRepository>();
        builder.Services.AddScoped<IRolesRepository, RolesRepository>();
        builder.Services.AddScoped<IRolesService, RolesService>();
        builder.Services.AddScoped<IUsersRepository, UsersRepository>();
        builder.Services.AddScoped<IUsersService, UsersService>();
        builder.Services.AddResponseCaching();

        // madding memorycache
        builder.Services.AddMemoryCache();

        // automapper
        builder.Services.AddAutoMapper(typeof(AutoMapperProfiles));

        builder.Services.AddControllers();

        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        var myAllowSpecificOrigins = "_myAllowSpecificOrigins";

        builder.Services.AddCors(options =>
        {
            options.AddPolicy(
                name: myAllowSpecificOrigins,
                policy =>
                {
                    policy.AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader();
                });
        });

        var app = builder.Build();

        var mc = new MongoClient();
        var mg = new MongoGenres(mc);
        var genres = await mg.GetNorthwindGenresAsync();

        using (var scope = app.Services.CreateScope())
        {
            var services = scope.ServiceProvider;
            var seed = new Seed(genres);

            try
            {
                var context = services.GetRequiredService<DataContext>();
                await context.Database.MigrateAsync();
                await seed.SeedGenresAsync(context);
                await seed.SeedPlatformsAsync(context);
                await seed.SeedPublishersAsync(context);
                await IdentityDataSeed.SeedRolesAsync(services);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseExceptionHandler();

        app.UseHttpsRedirection();

        app.UseCors(myAllowSpecificOrigins);

        app.UseAuthorization();

        app.UseResponseCaching();

        app.UseMiddleware<AddGamesHeaderMiddleware>();

        app.UseMiddleware<RequestLoggingMiddleware>();

        app.MapControllers();

        await app.RunAsync();
    }
}
