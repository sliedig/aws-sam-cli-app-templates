using Amazon.Lambda.Core;

using {{ cookiecutter.AWS_Schema_root }};
using {{ cookiecutter.AWS_Schema_root }}.Marshaller;

// Assembly attribute to enable the Lambda function's JSON input to be converted into a .NET class.
[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace EventBridgeSchema;

public class Function
{
    public void FunctionHandler(AWSEvent<{{ cookiecutter.AWS_Schema_name }}> inputEvent, ILambdaContext context)
    {
        var detail = inputEvent.Detail;

        // Developers write your event-driven business logic code here!
    }
}
