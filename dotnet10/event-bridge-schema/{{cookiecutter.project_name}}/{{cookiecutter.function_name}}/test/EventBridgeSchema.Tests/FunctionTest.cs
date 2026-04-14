using Xunit;
using Amazon.Lambda.Core;
using Amazon.Lambda.TestUtilities;

using {{ cookiecutter.AWS_Schema_root }};
using {{ cookiecutter.AWS_Schema_root }}.Marshaller;

namespace EventBridgeSchema.Tests;

public class FunctionTest
{
    [Fact]
    public void TestEventBridgeSchemaFunctionHandler()
    {
        var detail = new {{ cookiecutter.AWS_Schema_name }}();

        var inputEvent = new AWSEvent<{{ cookiecutter.AWS_Schema_name }}>
        {
            Detail = detail
        };

        var context = new TestLambdaContext();
        var function = new Function();

        // EventBridge invokes Lambda asynchronously, so handler returns void.
        // This test verifies the function executes without throwing.
        function.FunctionHandler(inputEvent, context);
    }
}
