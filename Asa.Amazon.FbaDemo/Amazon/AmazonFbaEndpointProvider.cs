using Amazon.Runtime;
using Amazon.Runtime.Endpoints;
using static Amazon.Runtime.Internal.Endpoints.StandardLibrary.Fn;

namespace Asa.Amazon.FbaDemo.Amazon;

internal class AmazonFbaEndpointProvider : IEndpointProvider
{
    public Endpoint ResolveEndpoint(EndpointParameters parameters)
    {
        if (parameters == null) 
            throw new ArgumentNullException(nameof(parameters));
        
        var refs = new Dictionary<string, object>
        {
            ["Region"] = parameters["Region"],
            ["UseDualStack"] = parameters["UseDualStack"],
            ["UseFIPS"] = parameters["UseFIPS"],
            ["Endpoint"] = parameters["Endpoint"],
        };

        if (IsSet(refs["Endpoint"]))
        {
            return new Endpoint((string)refs["Endpoint"], InterpolateJson(@"", refs), InterpolateJson(@"", refs));
        }
        throw new AmazonClientException("Invalid Configuration: Missing Region");
    }
}