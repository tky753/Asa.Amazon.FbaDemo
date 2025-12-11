using Amazon;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.SecurityToken;
using Amazon.SecurityToken.Internal;
using Asa.Amazon.FbaDemo.Amazon.Model;

namespace Asa.Amazon.FbaDemo.Amazon;

public class AmazonFbaClient(AWSCredentials credentials, string serviceUrl, RegionEndpoint authRegion)
    : AmazonServiceClient(credentials, new AmazonFbaConfig
    {
        ServiceURL = serviceUrl,
        AuthenticationRegion = authRegion.SystemName
    })
{
    // public AmazonFbaClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken,
    //     AmazonFbaConfig? config = null)
    //     : base(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, config ?? new AmazonFbaConfig())
    // {
    // }
    //
    // public AmazonFbaClient(string awsAccessKeyId, string awsSecretAccessKey, AmazonFbaConfig? config = null)
    //     : base(awsAccessKeyId, awsSecretAccessKey, config ?? new AmazonFbaConfig())
    // {
    // }
    //
    // public AmazonFbaClient(AmazonFbaConfig? config = null) : base(config ?? new AmazonFbaConfig())
    // {
    // }

    protected override void CustomizeRuntimePipeline(RuntimePipeline pipeline)
    {
        if(this.Config.RetryMode == RequestRetryMode.Standard)
        {
            pipeline.ReplaceHandler<RetryHandler>(new RetryHandler(new SecurityTokenServiceStandardRetryPolicy(this.Config)));
        }
        if(this.Config.RetryMode == RequestRetryMode.Adaptive)
        {
            pipeline.ReplaceHandler<RetryHandler>(new RetryHandler(new SecurityTokenServiceAdaptiveRetryPolicy(this.Config)));
        }
        pipeline.RemoveHandler<EndpointResolver>();
        pipeline.AddHandlerAfter<Marshaller>(new AmazonFbaEndpointResolver());
        pipeline.AddHandlerAfter<Marshaller>(new AmazonSecurityTokenServiceAuthSchemeHandler());
    }

    public async Task PublishTrackingIdAsync(PublishTrackingIdRequest request, CancellationToken cancellationToken = default) =>
        await InvokeAsync<AmazonWebServiceResponse>(request, new InvokeOptions
        {
            RequestMarshaller = PublishTrackingIdMarshaller.Instance,
            ResponseUnmarshaller = PublishTrackingIdMarshaller.Instance
        }, cancellationToken);
}