using Amazon;
using Amazon.Runtime;
using Amazon.Runtime.Endpoints;
using Amazon.Runtime.Internal;
using Amazon.Util;

namespace Asa.Amazon.FbaDemo.Amazon;

internal class AmazonFbaEndpointResolver : BaseEndpointResolver
{
    protected override void ServiceSpecificHandler(IExecutionContext executionContext, EndpointParameters parameters)
    {
        InjectHostPrefix(executionContext.RequestContext);
    }

    protected override EndpointParameters MapEndpointsParameters(IRequestContext requestContext)
    {
        var config = (AmazonFbaConfig)requestContext.ClientConfig;
        var result = new EndpointParameters
        {
            ["Region"] = requestContext.Request.AlternateEndpoint?.SystemName ?? config.RegionEndpoint?.SystemName,
            ["UseDualStack"] = config.UseDualstackEndpoint,
            ["UseFIPS"] = config.UseFIPSEndpoint,
            ["Endpoint"] = config.ServiceURL
        };


        // The region needs to be determined from the ServiceURL if not set.
        var regionEndpoint = config.RegionEndpoint;
        if (regionEndpoint == null && !string.IsNullOrEmpty(config.ServiceURL))
        {
            // Use the specified signing region if it was provided alongside a custom ServiceURL
            if (!string.IsNullOrEmpty(config.AuthenticationRegion))
            {
                result["Region"] = config.AuthenticationRegion;
            }
            else // try to extract a region from the custom ServiceURL
            {
                var regionName = AWSSDKUtils.DetermineRegion(config.ServiceURL);
                result["Region"] = RegionEndpoint.GetBySystemName(regionName).SystemName;
            }
        }

        // To support legacy endpoint overridding rules in the endpoints.json
        if ((string)result["Region"] == "us-east-1-regional")
        {
            result["Region"] = "us-east-1";
        }

        // Use AlternateEndpoint region override if set
        if (requestContext.Request.AlternateEndpoint != null)
        {
            result["Region"] = requestContext.Request.AlternateEndpoint.SystemName;
        }


        // Assign staticContextParams and contextParam per operation

        return result;
    }
}