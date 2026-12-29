using System.Text.Json;
using System.Text.Json.Serialization;

namespace BookRepo.Api;

public static class Configuration
{
    public static IMvcBuilder AddJsonConfiguration(this IMvcBuilder builder) =>
        builder.AddJsonOptions(options =>
            options.JsonSerializerOptions.Converters.Add(
                new JsonStringEnumConverter(JsonNamingPolicy.CamelCase)));
}
