using System.Text.Json;

namespace EventBridgeSource.Model.Aws.Ec2;

public static class Marshaller
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static AWSEvent<T> UnmarshalEvent<T>(Stream input)
    {
        return JsonSerializer.Deserialize<AWSEvent<T>>(input, Options)
               ?? throw new JsonException("Failed to deserialize event");
    }

    public static T Unmarshal<T>(Stream input)
    {
        return JsonSerializer.Deserialize<T>(input, Options)
               ?? throw new JsonException("Failed to deserialize input");
    }

    public static void Marshal<T>(Stream output, T value)
    {
        JsonSerializer.Serialize(output, value, Options);
    }

    public static string Marshal<T>(T value)
    {
        return JsonSerializer.Serialize(value, Options);
    }
}
