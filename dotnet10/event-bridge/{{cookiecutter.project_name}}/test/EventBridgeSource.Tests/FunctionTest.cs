using Xunit;
using Amazon.Lambda.Core;
using Amazon.Lambda.TestUtilities;

using EventBridgeSource.Model.Aws.Ec2;

namespace EventBridgeSource.Tests;

public class FunctionTest
{
    [Fact]
    public void TestEventBridgeFunctionHandler()
    {
        var inputEvent = new AWSEvent<EC2InstanceStateChangeNotification>
        {
            Detail = new EC2InstanceStateChangeNotification
            {
                InstanceId = "i-abcd1111",
                State = "pending"
            },
            DetailType = "EC2 Instance State-change Notification",
            Source = "aws.ec2",
            Account = "123456789012",
            Region = "us-east-1",
            Resources = new List<string> { "arn:aws:ec2:us-east-1:123456789012:instance/i-abcd1111" },
            Id = "7bf73129-1428-4cd3-a780-95db273d1602"
        };

        var context = new TestLambdaContext();
        var function = new Function();

        // EventBridge invokes Lambda asynchronously, so handler returns void.
        // This test verifies the function executes without throwing.
        function.FunctionHandler(inputEvent, context);
    }
}
