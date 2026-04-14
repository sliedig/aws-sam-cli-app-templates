using Amazon.Lambda.Core;

using EventBridgeSource.Model.Aws.Ec2;

// Assembly attribute to enable the Lambda function's JSON input to be converted into a .NET class.
[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace EventBridgeSource;

public class Function
{
    public void FunctionHandler(AWSEvent<EC2InstanceStateChangeNotification> inputEvent, ILambdaContext context)
    {
        var detail = inputEvent.Detail;

        // Developers write your event-driven business logic code here!
        context.Logger.LogLine($"Instance {detail?.InstanceId} transitioned to {detail?.State}");
    }
}
