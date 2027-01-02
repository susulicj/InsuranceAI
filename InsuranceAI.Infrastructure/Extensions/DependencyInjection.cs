using InsuranceAI.Application.Interfaces;
using InsuranceAI.Application.Services;
using InsuranceAI.Domain.Entities;
using InsuranceAI.Infrastructure.AI;
using InsuranceAI.Infrastructure.Data;
using InsuranceAI.Infrastructure.Repositories;
using InsuranceAI.Infrastructure.Storage;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using InsuranceAI.Infrastructure.Identity;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using InsuranceAI.Infrastructure.Docling;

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
        services.AddHttpClient<IEmbeddingService, OllamaEmbeddingService>();
        services.AddScoped<IDocumentEmbeddingService, DocumentEmbeddingService>();
        services.AddScoped<ISimilarityService, CosineSimilarityService>();
        services.AddScoped<IVectorSearchService, VectorSearchService>();
        services.AddHttpClient<IDocumentProcessor, DoclingDocumentProcessor>(client =>
        {
            client.BaseAddress = new Uri("http://127.0.0.1:8000");
        });
        services.AddHttpClient<IAIService, GeminiAIService>();
        services.AddScoped<IRagService, RagService>();
        services.AddScoped<IConversationRepository, ConversationRepository>();
        services.AddScoped<IConversationService, ConversationService>();

        return services;
    }
}