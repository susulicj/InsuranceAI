using InsuranceAI.Application.Interfaces;
using InsuranceAI.Application.Services;
using InsuranceAI.Domain.Entities;
using InsuranceAI.Infrastructure.AI;
using InsuranceAI.Infrastructure.Data;
using InsuranceAI.Infrastructure.Identity;
using InsuranceAI.Infrastructure.Pdf;
using InsuranceAI.Infrastructure.Repositories;
using InsuranceAI.Infrastructure.Storage;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using OllamaSharp;

namespace InsuranceAI.Infrastructure.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services)
    {
        services.AddIdentity<User, IdentityRole<Guid>>(options =>
        {
            options.Password.RequiredLength = 8;
            options.Password.RequireDigit = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireNonAlphanumeric = false;

            options.User.RequireUniqueEmail = true;
        })
        .AddEntityFrameworkStores<AppDbContext>()
        .AddDefaultTokenProviders();

        services.ConfigureApplicationCookie(options =>
        {
            options.Cookie.Name = "InsuranceAI.Auth";
            options.Cookie.HttpOnly = true;
            options.Cookie.SecurePolicy =
                CookieSecurePolicy.Always;
            options.Cookie.SameSite = SameSiteMode.Lax;

            options.ExpireTimeSpan = TimeSpan.FromHours(2);
            options.SlidingExpiration = true;

            options.Events.OnRedirectToLogin = context =>
            {
                context.Response.StatusCode = 401;
                return Task.CompletedTask;
            };

            options.Events.OnRedirectToAccessDenied = context =>
            {
                context.Response.StatusCode = 403;
                return Task.CompletedTask;
            };
        });

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IPolicyRepository, PolicyRepository>();
        services.AddScoped<IPolicyService, PolicyService>();
        services.AddScoped<IFileStorageService, LocalFileStorageService>();
        services.AddScoped<IDocumentService, DocumentService>();
        services.AddScoped<IPdfTextExtractor, PdfTextExtractor>();
        services.AddScoped<IChunkingService, ChunkingService>();
        services.AddScoped<IDocumentChunkingService, DocumentChunkingService>();
        services.AddHttpClient<IEmbeddingService, OllamaEmbeddingService>();
        services.AddScoped<IDocumentEmbeddingService, DocumentEmbeddingService>();
        services.AddScoped<ISimilarityService, CosineSimilarityService>();
        services.AddScoped<IVectorSearchService, VectorSearchService>();

        services.AddSingleton<IChatClient>(_ =>
            new OllamaApiClient(
                new Uri("http://localhost:11434"),
                "llama3.2:3b"));

        services.AddScoped<IAIService, OllamaAIService>();
        services.AddScoped<IRagService, RagService>();
        
        return services;
    }
}