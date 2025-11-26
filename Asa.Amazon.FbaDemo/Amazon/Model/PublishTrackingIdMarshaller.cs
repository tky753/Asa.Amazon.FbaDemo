using System.Net;
using System.Text.Json;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Transform;

namespace Asa.Amazon.FbaDemo.Amazon.Model;

internal class PublishTrackingIdMarshaller :
    JsonResponseUnmarshaller,
    IMarshaller<IRequest, PublishTrackingIdRequest>,
    IMarshaller<IRequest, AmazonWebServiceRequest>
{
    internal static PublishTrackingIdMarshaller Instance { get; } = new();

    public IRequest Marshall(AmazonWebServiceRequest input) => Marshall((PublishTrackingIdRequest)input);
    public IRequest Marshall(PublishTrackingIdRequest input)
    {
        IRequest request = new DefaultRequest(input, "Amazon.SecurityToken");
        request.ResourcePath = "/v1/publish-tracking-id";
        request.Content = JsonSerializer.SerializeToUtf8Bytes(input);
        return request;
    }

    public override AmazonWebServiceResponse Unmarshall(JsonUnmarshallerContext input)
    {
        _ = new StreamReader(input.Stream).ReadToEnd();
        return new AmazonWebServiceResponse();
    }

    public override AmazonServiceException UnmarshallException(JsonUnmarshallerContext input, Exception innerException,
        HttpStatusCode statusCode)
    {
        var str = new StreamReader(input.Stream).ReadToEnd();
        return new AmazonServiceException(str);
    }
}