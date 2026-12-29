using System.Text.Json;
using System.Text.Json.Serialization;

namespace BookRepo.Api;

public static class Configuration
{
    public static IMvcBuilder AddJsonConfiguration(this IMvcBuilder builder)
    {
        var jsonPolicy = new JsonStringEnumConverter(JsonNamingPolicy.CamelCase);

        builder.AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(jsonPolicy));
        builder.Services.ConfigureHttpJsonOptions(options => options.SerializerOptions.Converters.Add(jsonPolicy));

        return builder;
    }
}
