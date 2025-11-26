using Amazon.Runtime;
using Amazon.Runtime.Endpoints;
using Amazon.Runtime.Internal;
using Amazon.Util.Internal;
using ExecutionContext = Amazon.Runtime.Internal.ExecutionContext;

namespace Asa.Amazon.FbaDemo.Amazon;

public partial class AmazonFbaConfig : ClientConfig
{
    public AmazonFbaConfig() : base(new DefaultConfigurationProvider(GetAllConfigurations()))
    {
        ServiceId = "execute-api";
        AuthenticationServiceName = "execute-api";
        EndpointProvider = new AmazonFbaEndpointProvider();
    }

    private static readonly string UserAgentString =
        InternalSDKUtils.BuildUserAgentString("execute-api", "0.0.0.1");
    private static readonly AmazonFbaEndpointResolver EndpointResolver = new();

    public override Endpoint DetermineServiceOperationEndpoint(ServiceOperationEndpointParameters parameters)
    {
        var requestContext = new RequestContext(false)
        {
            ClientConfig = this,
            OriginalRequest = parameters.Request,
            Request = new DefaultRequest(parameters.Request, ServiceId)
            {
                AlternateEndpoint = parameters.AlternateEndpoint
            }
        };

        var executionContext = new ExecutionContext(requestContext, null);
        return EndpointResolver.GetEndpoint(executionContext);
    }

    public override string RegionEndpointServiceName => "execute-api";
    public override string ServiceVersion => "2024-05-08";
    public override string UserAgent => UserAgentString;
}