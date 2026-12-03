using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.OpenApi;

namespace Taskify.WebApi.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddTaskifyWebApiOpenApi(this IServiceCollection services)
    {
        services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer((document, context, concellationToken) =>
            {
                document.Info.Version = "v1";
                document.Info.Title = "Taskify API";
                document.Info.Description = "A Taskify API";
                document.Info.Contact = new OpenApiContact()
                {
                    Name = "Taskify API",
                    Url = new Uri("https://github.com/Massioui")
                };

                document.Info.License = new OpenApiLicense()
                {
                    Name = "MIT License",
                    Url = new Uri("https://opensource.org/licenses/MIT")
                };

                document.Info.TermsOfService = new Uri("https://opensource.org/licenses/MIT");

                return Task.CompletedTask;
            });
        });

        return services;
    }

    public static IServiceCollection AddTaskifyWebApiHttpJsonOptions(this IServiceCollection services)
    {
        services.ConfigureHttpJsonOptions(options =>
        {
            // Configure StringEnumConverter to use kebab-case for enum values
            // Example: MyEnumValue -> my-enum-value
            options.SerializerOptions.Converters.Add(
                new JsonStringEnumConverter(JsonNamingPolicy.KebabCaseLower));

            // Configure the serializer to use camelCase for property names
            // Example: MyPropertyName -> myPropertyName
            options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        });
        return services;
    }


    public static IServiceCollection AddTaskifyWebApiServices(this IServiceCollection services)
    {
        // Register other services here as needed

        return services;
    }
}
