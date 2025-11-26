using System.Collections.ObjectModel;
using Amazon.Runtime;

namespace Asa.Amazon.FbaDemo.Amazon;

partial class AmazonFbaConfig
{
    public static ReadOnlyCollection<IDefaultConfiguration> GetAllConfigurations()
    {
        return new ReadOnlyCollection<IDefaultConfiguration>([Standard]);
    }


    /// <summary>
    /// <p>The STANDARD mode provides the latest recommended default values that should be safe to run in most scenarios</p>
    /// <p>Note that the default values vended from this mode might change as best practices may evolve. As a result,
    ///  it is encouraged to perform tests when upgrading the SDK</p>
    /// </summary>
    private static IDefaultConfiguration Standard { get; } = new DefaultConfiguration
    {
        Name = DefaultConfigurationMode.Standard,
        RetryMode = RequestRetryMode.Standard,
        S3UsEast1RegionalEndpoint = S3UsEast1RegionalEndpointValue.Regional,
        // 0:00:03.1
        ConnectTimeout = TimeSpan.FromMilliseconds(3100L),
        // 0:00:03.1
        TlsNegotiationTimeout = TimeSpan.FromMilliseconds(3100L),
        TimeToFirstByteTimeout = null,
        HttpRequestTimeout = null
    };
}