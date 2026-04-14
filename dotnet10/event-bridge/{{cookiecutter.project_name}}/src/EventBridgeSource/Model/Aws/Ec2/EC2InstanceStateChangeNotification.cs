using System.Text.Json.Serialization;

namespace EventBridgeSource.Model.Aws.Ec2;

public class EC2InstanceStateChangeNotification
{
    [JsonPropertyName("instance-id")]
    public string? InstanceId { get; set; }

    [JsonPropertyName("state")]
    public string? State { get; set; }
}
